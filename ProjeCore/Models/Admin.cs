using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjeCore.Models;

public class Admin
{
    [Key] public int AdminID { get; set; }
    [Required, MaxLength(30)] public string Username { get; set; } = "";
    // Preserve the legacy column name while storing only password hashes.
    [Required, MaxLength(512), Column("Password")]
    public string PasswordHash { get; set; } = "";
}
