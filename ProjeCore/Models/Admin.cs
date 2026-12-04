using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjeCore.Models
{
	public class Admin
	{
		[Key]
		public int AdminID { get; set; }

		[Column(TypeName = "Nvarchar(30)")]
		public string Username { get; set; }
		[Column(TypeName = "Nvarchar(10)")]
		public string Password { get; set; }
	}
}
