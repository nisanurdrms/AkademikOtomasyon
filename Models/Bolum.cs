using System.ComponentModel.DataAnnotations;

namespace AkademikOtomasyon.Models
{
    public class Bolum
    {
        [Key]
        public int id { get; set; }

        public string BolumAdi { get; set; } = "";

        public int Durum { get; set; } = 1;
    }
}