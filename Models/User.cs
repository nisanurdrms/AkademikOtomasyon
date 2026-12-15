
using System.ComponentModel.DataAnnotations;

namespace AkademikOtomasyon.Models
{
    public class User
    {
        [Key]
        public int userID { get; set; }

        [Required]
        [StringLength(50)]
        public string userName { get; set; } = "";

        [Required]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [Required]
        public string Role { get; set; } = "";

        public int? OgrenciID { get; set; }

        public int? OgretmenID { get; set; }

        public int Durum { get; set; } = 1;
    }
}
