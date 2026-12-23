using System.ComponentModel.DataAnnotations;

namespace ProjeCore.Models;

public class Personel
{
    [Key] public int PersonelID { get; set; }
    [Required] public string Ad { get; set; } = "";
    [Required] public string Soyad { get; set; } = "";
    [Required] public string City { get; set; } = "";
    public int BirimID { get; set; }
    public Birim? Birim { get; set; }
}
