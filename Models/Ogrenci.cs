using System.ComponentModel.DataAnnotations;

namespace AkademikOtomasyon.Models
{
    public class Ogrenci
    {
        [Key]
        public int id { get; set; }

        public int OgrNo { get; set; }

        public string Ad { get; set; } = "";

        public string Soyad { get; set; } = "";

        public string? ePosta { get; set; }

        public int Bolumid { get; set; }

        public int Sinif { get; set; } = 1;

        public string? Resim { get; set; }

        public int Durum { get; set; } = 1;
    }
}