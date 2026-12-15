using System.ComponentModel.DataAnnotations;

namespace AkademikOtomasyon.Models
{
    public class Ogretmen
    {
        [Key]
        public int id { get; set; }

        public string Ad { get; set; } = "";

        public string Soyad { get; set; } = "";

        public int Bolumid { get; set; }

        public string Unvan { get; set; } = "";

        public string Resim { get; set; } = "";

        public int Durum { get; set; } = 1;
    }
}