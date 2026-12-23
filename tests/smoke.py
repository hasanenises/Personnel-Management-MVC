#!/usr/bin/env python3
"""End-to-end checks against a real Kestrel process and temporary SQLite DB."""
import html
import http.cookiejar
import os
from pathlib import Path
import re
import secrets
import socket
import sqlite3
import subprocess
import tempfile
import time
import urllib.error
import urllib.parse
import urllib.request

ROOT = Path(__file__).resolve().parents[1]
TOKEN_PATTERN = r'name="__RequestVerificationToken"[^>]*value="([^"]+)"'


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None


def opener():
    return urllib.request.build_opener(
        urllib.request.HTTPCookieProcessor(http.cookiejar.CookieJar()), NoRedirect()
    )


def request(client, base, path, data=None):
    body = None if data is None else urllib.parse.urlencode(data).encode()
    try:
        with client.open(base + path, body, timeout=10) as response:
            return response.status, response.read().decode(), response.headers
    except urllib.error.HTTPError as e:
        return e.code, e.read().decode(), e.headers


def token(page):
    match = re.search(TOKEN_PATTERN, page)
    assert match, "Anti-forgery token missing from form"
    return html.unescape(match.group(1))


def verify(status, actual, message):
    assert actual == status, f"{message}: expected HTTP {status}, got {actual}"


def main():
    with tempfile.TemporaryDirectory(prefix="personnel-smoke-") as tmp:
        with socket.socket() as probe:
            probe.bind(("127.0.0.1", 0))
            port = probe.getsockname()[1]
        base = f"http://127.0.0.1:{port}"
        db = Path(tmp) / "smoke.db"
        password = secrets.token_urlsafe(22)
        env = dict(os.environ, ASPNETCORE_ENVIRONMENT="Development",
                   ASPNETCORE_URLS=base, Database__Provider="Sqlite",
                   ConnectionStrings__PersonnelSqlite=f"Data Source={db}",
                   Personnel__AdminUsername="testadmin", Personnel__AdminPassword=password)
        logfile = Path(tmp) / "app.log"
        dll = ROOT / "ProjeCore/bin/Release/net10.0/ProjeCore.dll"

        def start():
            log = logfile.open("ab")
            process = subprocess.Popen(["dotnet", str(dll)], cwd=ROOT / "ProjeCore",
                                       env=env, stdout=log, stderr=subprocess.STDOUT)
            log.close()
            for _ in range(100):
                if process.poll() is not None:
                    raise RuntimeError("Application exited during startup")
                try:
                    code, page, _ = request(opener(), base, "/Login/Login")
                    if code == 200:
                        return process
                except (OSError, urllib.error.URLError):
                    pass
                time.sleep(.2)
            process.terminate()
            process.wait(timeout=15)
            raise RuntimeError("Timed out starting app")

        def stop(process):
            process.terminate()
            try:
                process.wait(timeout=15)
            except subprocess.TimeoutExpired:
                process.kill()
                process.wait()

        process = None
        try:
            process = start()
            c = opener()
            code, _, headers = request(c, base, "/")
            verify(302, code, "Unauthenticated dashboard")
            assert "/Login/Login" in headers["Location"]
            code, page, _ = request(c, base, "/Login/Login")
            verify(200, code, "Login page")
            assert "Personnel" in page
            code, _, _ = request(c, base, "/Login/Login", {"Username": "testadmin", "Password": password})
            verify(400, code, "Login rejects missing anti-forgery token")
            code, page, _ = request(c, base, "/Login/Login", {"Username": "testadmin", "Password": "invalid",
                "__RequestVerificationToken": token(page)})
            verify(200, code, "Incorrect password")
            assert "Invalid username or password" in page
            code, _, headers = request(c, base, "/Login/Login", {"Username": "testadmin", "Password": password,
                "ReturnUrl":"https://example.invalid/", "__RequestVerificationToken": token(page)})
            verify(302, code, "Successful login")
            assert headers["Location"] == "/", "External return URL was incorrectly accepted"
            code, page, _ = request(c, base, "/")
            verify(200, code, "Authenticated dashboard")
            assert "Workforce overview" in page

            with sqlite3.connect(db) as connection:
                stored = connection.execute("SELECT Password FROM Admins WHERE Username = 'testadmin'").fetchone()[0]
                assert stored.startswith("identity:") and stored != password and password not in stored
                assert connection.execute("PRAGMA integrity_check").fetchone()[0] == "ok"

            code, page, _ = request(c, base, "/Birim/AddBirim")
            verify(200, code, "Department form")
            t = token(page)
            code, page, _ = request(c, base, "/Birim/AddBirim", {"BirimAd": "", "__RequestVerificationToken": t})
            verify(200, code, "Validation of blank department")
            assert "field-validation-error" in page
            code, _, _ = request(c, base, "/Birim/AddBirim", {"BirimAd": "Engineering", "__RequestVerificationToken": t})
            verify(302, code, "Create department")
            code, page, _ = request(c, base, "/Birim/AddBirim", {"BirimAd": "engineering", "__RequestVerificationToken": t})
            verify(200, code, "Reject duplicate department")
            assert "already exists" in page
            code, page, _ = request(c, base, "/Birim/Index")
            assert "Engineering" in page
            with sqlite3.connect(db) as connection:
                department_id = connection.execute("SELECT BirimID FROM Birims WHERE BirimAd = 'Engineering'").fetchone()[0]
            verify(405, request(c, base, f"/Birim/DeleteBirim/{department_id}")[0], "GET department delete rejected")
            verify(400, request(c, base, f"/Birim/DeleteBirim/{department_id}", {})[0], "Missing anti-forgery token on delete rejected")

            code, page, _ = request(c, base, "/Personelim/AddPersonel")
            verify(200, code, "Personnel creation page")
            t = token(page)
            data = {"Ad":"Ada","Soyad":"Lovelace","City":"London","BirimID":"99999","__RequestVerificationToken":t}
            code, page, _ = request(c, base, "/Personelim/AddPersonel", data)
            verify(200, code, "Reject nonexistent department")
            assert "Choose an existing department" in page
            data["BirimID"] = str(department_id)
            code, _, _ = request(c, base, "/Personelim/AddPersonel", data)
            verify(302, code, "Create personnel")
            code, page, _ = request(c, base, "/Personelim/Index?search=ada")
            assert "Ada Lovelace" in page
            code, page, _ = request(c, base, "/Personelim/Index?search=notfound")
            assert "No personnel match" in page and "Ada Lovelace" not in page
            code, page, _ = request(c, base, f"/Personelim/Index?departmentId={department_id}")
            assert "Ada Lovelace" in page
            with sqlite3.connect(db) as connection:
                pid = connection.execute("SELECT PersonelID FROM Personels WHERE Ad = 'Ada'").fetchone()[0]
            code, page, _ = request(c, base, f"/Personelim/PersonelGetir/{pid}")
            verify(200, code, "Edit personnel form")
            assert "Lovelace" in page
            data.update({"PersonelID":str(pid), "City":"Oxford","__RequestVerificationToken":token(page)})
            verify(302, request(c, base, "/Personelim/UpdatePersonel", data)[0], "Update personnel")
            code, page, _ = request(c, base, f"/Birim/BirimDetay/{department_id}")
            assert "Ada Lovelace" in page and "Oxford" in page

            code, page, _ = request(c, base, "/Birim/Index")
            verify(302, request(c, base, f"/Birim/DeleteBirim/{department_id}", {"__RequestVerificationToken":token(page)})[0], "Safely block populated department deletion")
            code, page, _ = request(c, base, "/Birim/Index")
            assert "Move or remove" in page and "Engineering" in page
            verify(405, request(c, base, f"/Personelim/DeletePersonel/{pid}")[0], "GET personnel delete rejected")
            verify(404, request(c, base, "/Personelim/PersonelGetir/999999")[0], "Unknown record handled")

            # Persistence across a real application restart; bootstrap password is never needed again.
            stop(process)
            process = None
            del env["Personnel__AdminPassword"]
            process = start()
            c = opener()
            code, page, _ = request(c, base, "/Login/Login")
            verify(302, request(c, base, "/Login/Login", {"Username":"testadmin","Password":password,
                "__RequestVerificationToken":token(page)})[0], "Existing hashed account authenticates after restart")
            code, page, _ = request(c, base, "/Personelim/Index")
            assert "Ada Lovelace" in page and "Oxford" in page
            verify(302, request(c, base, f"/Personelim/DeletePersonel/{pid}", {"__RequestVerificationToken":token(page)})[0], "Delete personnel by POST")
            code, page, _ = request(c, base, "/Birim/Index")
            verify(302, request(c, base, f"/Birim/DeleteBirim/{department_id}", {"__RequestVerificationToken":token(page)})[0], "Delete now-empty department")
            code, page, _ = request(c, base, "/Birim/Index")
            assert "No departments found" in page
            verify(302, request(c, base, "/Login/LogOut", {"__RequestVerificationToken":token(page)})[0], "Logout by POST")
            verify(302, request(c, base, "/")[0], "Logout revokes session")
            print("PASS: live SQLite smoke test (authentication, CSRF, password storage, CRUD, filters, validation, restrictive deletes, persistence, logout).")
        except Exception:
            print(logfile.read_text())
            raise
        finally:
            if process is not None:
                stop(process)


if __name__ == "__main__":
    main()
