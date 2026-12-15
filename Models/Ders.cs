
using System.ComponentModel.DataAnnotations;

namespace AkademikOtomasyon.Models
{
    public class Ders
    {
        [Key]
        public int id { get; set; }

        public string DersAdi { get; set; } = "";

        public int Bolumid { get; set; }
        
        public int OgretmenID { get; set; }

        public int ACTS { get; set; }

        public int Sinif { get; set; }

        public int Durum { get; set; } = 1;
    }
}
