using System.ComponentModel.DataAnnotations;

namespace ProjeCore.Models
{
	public class Personel
	{
		[Key]
		public  int PersonelID { get; set; }
		public  string Ad { get; set; }
		public  string Soyad { get; set; }
		public  string City { get; set; }

		public int BirimID { get; set; }
		public Birim Birim { get; set; }
	}
}
