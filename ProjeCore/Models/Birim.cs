using System.ComponentModel.DataAnnotations;

namespace ProjeCore.Models;

public class Birim
{
    [Key] public int BirimID { get; set; }
    [Required] public string BirimAd { get; set; } = "";
    public ICollection<Personel> Personels { get; set; } = new List<Personel>();
}
