using System.ComponentModel.DataAnnotations;

namespace AkademikOtomasyon.Models
{
    public class Notlar
    {
        [Key]
        public int id { get; set; }

        public int OgrenciID { get; set; }

        public int DersID { get; set; }

        public double Vize { get; set; }

        public double Final { get; set; }

        public double Sonuc { get; set; }

        public int Durum { get; set; }
    }
}