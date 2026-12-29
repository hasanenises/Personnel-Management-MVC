using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

internal static class EntryPoint
{
    [STAThread]
    static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var root = AppDomain.CurrentDomain.BaseDirectory;
        string source = Path.Combine(root, "Kaynak Kod", "ProjeCore");
        string package = Path.Combine(root, "app");
        string work = File.Exists(Path.Combine(package, "ProjeCore.exe")) ? package : source;
        string exe = work == package ? Path.Combine(package, "ProjeCore.exe") :
            Path.Combine(source, "bin", "Release", "net10.0", "ProjeCore.exe");
        if (args.Length == 2 && args[0] == "--self-test")
        {
            string scratch = Path.GetFullPath(args[1]);
            if (!Directory.Exists(scratch) || Directory.GetFileSystemEntries(scratch).Length != 0)
                return 2;
            try
            {
                var server = new PersonnelServer(exe, work);
                try
                {
                    var result = server.Start(Guid.NewGuid().ToString("N"), Path.Combine(scratch, "personnel.db"), true);
                    return result == LaunchResult.Ready && File.Exists(Path.Combine(scratch, "personnel.db")) ? 0 : 3;
                }
                finally { server.Stop(); }
            }
            catch { return 4; }
        }

        bool first;
        string mutexName = @"Local\PersonnelWorkspace_" + root.ToUpperInvariant().GetHashCode().ToString("X8");
        using (var mutex = new Mutex(true, mutexName, out first))
        {
            if (!first) { MessageBox.Show("Personnel Management zaten acik. Gorev cubugundaki mevcut pencereyi kullanin.", "Personnel Management", MessageBoxButtons.OK, MessageBoxIcon.Information); return 0; }
            Application.Run(new LauncherWindow(exe, work));
        }
        return 0;
    }
}

internal enum LaunchResult { Ready, NeedsPassword, Error }

internal sealed class PersonnelServer
{
    internal readonly string ExePath, WorkDir;
    private Process child;
    private volatile bool needsPassword;
    private readonly object sync = new object();
    internal string Url { get; private set; }
    internal string Error { get; private set; }
    internal PersonnelServer(string exe, string work) { ExePath = exe; WorkDir = work; }
    static bool IsFree(int port)
    {
        TcpListener listener = null;
        try { listener = new TcpListener(IPAddress.Loopback, port); listener.Start(); return true; }
        catch (SocketException) { return false; }
        finally { if (listener != null) listener.Stop(); }
    }
    static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
    static bool IsPersonnel(string url)
    {
        try
        {
            var request = (HttpWebRequest)WebRequest.Create(url + "/Login/Login");
            request.Proxy = null;
            request.Timeout = 1000;
            request.ReadWriteTimeout = 1000;
            request.AllowAutoRedirect = false;
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                string html = reader.ReadToEnd();
                return response.StatusCode == HttpStatusCode.OK &&
                    html.Contains("PERSONNEL WORKSPACE") && html.Contains("People, organized.");
            }
        }
        catch (WebException) { return false; }
        catch (IOException) { return false; }
    }
    internal LaunchResult Start(string password, string isolatedDb, bool test)
    {
        Error = null;
        if (!File.Exists(ExePath)) { Error = "Hazir uygulama dosyalari bulunamadi. Proje klasorunu eksiksiz cikartin."; return LaunchResult.Error; }
        if (!test)
        {
            foreach (var p in Process.GetProcessesByName("ProjeCore"))
            {
                try
                {
                    if (!String.Equals(p.MainModule.FileName, ExePath, StringComparison.OrdinalIgnoreCase)) continue;
                    if (IsPersonnel("http://127.0.0.1:5116")) { Url = "http://127.0.0.1:5116"; return LaunchResult.Ready; }
                    Error = "Bu projenin sunucusu zaten calisiyor. Cift veri baglantisi acilmadi.";
                    return LaunchResult.Error;
                }
                catch (Exception) { }
                finally { p.Dispose(); }
            }
        }
        int port = test || !IsFree(5116) ? GetFreePort() : 5116;
        Url = "http://127.0.0.1:" + port;
        needsPassword = false;
        var info = new ProcessStartInfo(ExePath);
        info.WorkingDirectory = WorkDir;
        info.Arguments = "--urls " + Url;
        // Keep the portable release independent of secrets or database overrides belonging to a source checkout.
        bool portable = String.Equals(WorkDir, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app"), StringComparison.OrdinalIgnoreCase);
        if (portable && !test)
        {
            info.Arguments += " --Database:Provider=Sqlite \"--ConnectionStrings:PersonnelSqlite=Data Source=personnel.db\" --Personnel:AdminUsername=admin";
            if (String.IsNullOrEmpty(password)) info.Arguments += " --Personnel:AdminPassword=";
        }
        info.UseShellExecute = false;
        info.CreateNoWindow = true;
        info.WindowStyle = ProcessWindowStyle.Hidden;
        info.RedirectStandardOutput = true;
        info.RedirectStandardError = true;
        info.RedirectStandardInput = true;
        info.EnvironmentVariables["ASPNETCORE_ENVIRONMENT"] = "Development";
        info.EnvironmentVariables["DOTNET_ENVIRONMENT"] = "Development";
        info.EnvironmentVariables["Personnel__InteractiveSetup"] = "false";
        if (!String.IsNullOrEmpty(password)) info.EnvironmentVariables["Personnel__AdminPassword"] = password;
        if (test)
        {
            info.EnvironmentVariables["Database__Provider"] = "Sqlite";
            info.EnvironmentVariables["ConnectionStrings__PersonnelSqlite"] = "Data Source=" + isolatedDb;
            info.EnvironmentVariables["Personnel__AdminUsername"] = "admin";
        }
        var proc = new Process {StartInfo = info};
        DataReceivedEventHandler onLine = delegate(object sender, DataReceivedEventArgs e) {
            if (e.Data != null && e.Data.Contains("Set Personnel__AdminPassword")) needsPassword = true;
        };
        proc.OutputDataReceived += onLine;
        proc.ErrorDataReceived += onLine;
        try
        {
            lock (sync)
            {
                if (!proc.Start()) throw new InvalidOperationException();
                child = proc;
                proc.BeginOutputReadLine(); proc.BeginErrorReadLine();
                proc.StandardInput.Close();
            }
            var until = DateTime.UtcNow.AddSeconds(60);
            while (DateTime.UtcNow < until)
            {
                if (proc.HasExited) { proc.WaitForExit(); Stop(); if (needsPassword) return LaunchResult.NeedsPassword; Error = "Sunucu baslatilamadi. ASP.NET Core 10 Runtime ve proje dosyalarini kontrol edin."; return LaunchResult.Error; }
                if (IsPersonnel(Url) && !proc.HasExited) return LaunchResult.Ready;
                Thread.Sleep(350);
            }
            Stop();
            Error = "Yerel sunucu zamaninda cevap veremedi. Biraz sonra tekrar deneyin.";
            return LaunchResult.Error;
        }
        catch (Exception)
        {
            Stop();
            Error = "Yerel sunucu acilamadi. ASP.NET Core 10 Runtime ve proje dosyalarini kontrol edin.";
            return LaunchResult.Error;
        }
    }
    internal void Stop()
    {
        lock (sync)
        {
            if (child == null) return;
            try { if (!child.HasExited) { child.Kill(); child.WaitForExit(5000); } }
            catch (Exception) { }
            finally { child.Dispose(); child = null; }
        }
    }
}

internal sealed class LauncherWindow : Form
{
    readonly PersonnelServer server;
    readonly Label status;
    readonly Button open;
    readonly Button close;
    bool starting;
    bool finished;
    internal LauncherWindow(string exe, string work)
    {
        server = new PersonnelServer(exe, work);
        Text = "Personnel Management";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false; MinimizeBox = true;
        ClientSize = new Size(420, 185);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.White;
        var title = new Label { Text = "Personnel Management", Font = new Font("Segoe UI", 15, FontStyle.Bold), AutoSize = true, Location = new Point(22,20) };
        status = new Label { Text = "Yerel sunucu hazirlaniyor...", Size = new Size(376,62), Location = new Point(22,62) };
        open = new Button { Text = "Tarayicida Ac", Location = new Point(22,136), Width = 153, Height = 32, Enabled = false };
        close = new Button { Text = "Kapat", Location = new Point(260,136), Width = 136, Height = 32 };
        Controls.AddRange(new Control[]{title,status,open,close});
        open.Click += delegate { if (finished) OpenBrowser(); else Launch(null); };
        close.Click += delegate { Close(); };
        Shown += delegate { Launch(null); };
        FormClosing += delegate(object sender, FormClosingEventArgs e) {
            if (starting) { e.Cancel = true; MessageBox.Show("Baslatma tamamlanana kadar bekleyin.", Text); return; }
            server.Stop();
        };
    }
    async void Launch(string password)
    {
        if (starting) return;
        starting = true; finished = false; open.Enabled = false; close.Enabled = false;
        status.Text = "Yerel sunucu hazirlaniyor...";
        LaunchResult result = await Task.Run(() => server.Start(password, null, false));
        starting = false; close.Enabled = true;
        if (result == LaunchResult.NeedsPassword)
        {
            string chosen = ChoosePassword(this);
            if (chosen == null) { status.Text = "Ilk kullanim icin yonetici parolasi gerekiyor."; open.Text = "Tekrar Dene"; open.Enabled = true; return; }
            Launch(chosen);
            return;
        }
        if (result != LaunchResult.Ready)
        {
            status.Text = server.Error ?? "Uygulama baslatilamadi.";
            open.Text = "Tekrar Dene"; open.Enabled = true;
            return;
        }
        finished = true; status.Text = "Hazir: " + server.Url + "\nBu pencereyi kapatmak kendi yerel sunucunuzu durdurur.";
        open.Text = "Tarayicida Ac"; open.Enabled = true;
        OpenBrowser();
    }
    void OpenBrowser()
    {
        try { Process.Start(new ProcessStartInfo(server.Url) { UseShellExecute=true }); }
        catch { MessageBox.Show("Tarayici otomatik acilamadi. Adres:\n" + server.Url, Text); }
    }
    static string ChoosePassword(IWin32Window owner)
    {
        using (var f = new Form {Text="Ilk Kullanim - Yonetici", ClientSize=new Size(410,200), StartPosition=FormStartPosition.CenterParent, FormBorderStyle=FormBorderStyle.FixedDialog, MaximizeBox=false, MinimizeBox=false})
        {
            var label = new Label {Text="Kullanici adi: admin\n12-256 karakterlik kendi parolanizi belirleyin.", AutoSize=false, Size=new Size(370,48), Location=new Point(18,12)};
            var one = new TextBox {UseSystemPasswordChar=true, MaxLength=256, Width=370, Location=new Point(18,69)};
            var two = new TextBox {UseSystemPasswordChar=true, MaxLength=256, Width=370, Location=new Point(18,111)};
            var ok = new Button {Text="Olustur", Width=100, Location=new Point(190,157)};
            var cancel = new Button {Text="Vazgec", Width=92, Location=new Point(298,157), DialogResult=DialogResult.Cancel};
            f.Controls.AddRange(new Control[]{label, one, two, ok, cancel});
            f.AcceptButton=ok; f.CancelButton=cancel;
            ok.Click += delegate {
                if (one.Text.Length < 12 || one.Text != two.Text) { MessageBox.Show("Parola en az 12 karakter olmali ve iki kutuda ayni olmali.", f.Text); return; }
                f.DialogResult=DialogResult.OK;
            };
            return f.ShowDialog(owner)==DialogResult.OK ? one.Text : null;
        }
    }
}