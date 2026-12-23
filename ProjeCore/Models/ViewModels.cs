using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjeCore.Models;

public class LoginInput
{
    [Required, StringLength(30), Display(Name = "Username")]
    public string Username { get; set; } = "";
    [Required, StringLength(256), DataType(DataType.Password)]
    public string Password { get; set; } = "";
    [Display(Name = "Keep me signed in")] public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class DepartmentInput
{
    public int BirimID { get; set; }
    [Required, StringLength(100), Display(Name = "Department name")]
    public string BirimAd { get; set; } = "";
}

public class PersonnelInput
{
    public int PersonelID { get; set; }
    [Required, StringLength(80), Display(Name = "First name")]
    public string Ad { get; set; } = "";
    [Required, StringLength(80), Display(Name = "Last name")]
    public string Soyad { get; set; } = "";
    [Required, StringLength(80)] public string City { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "Choose a department."), Display(Name = "Department")]
    public int BirimID { get; set; }
}

public record DepartmentSummary(int Id, string Name, int Count);
public record DashboardMetrics(int Personnel, int Departments, int Cities, IReadOnlyList<DepartmentSummary> Distribution);
public record PersonnelPage(IReadOnlyList<Personel> Items, string Search, int? DepartmentId, int Page, int PageCount, int Total, SelectList Departments);
