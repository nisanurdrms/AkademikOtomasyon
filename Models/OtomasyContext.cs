using Microsoft.EntityFrameworkCore;

namespace AkademikOtomasyon.Models
{
    public class OtomasyContext : DbContext
    {
        public DbSet<Ogrenci> Ogrenciler { get; set; }
        public DbSet<Ders> Dersler { get; set; }
        public DbSet<Bolum> Bolumler { get; set; }
        public DbSet<Ogretmen> Ogretmenler { get; set; }
        public DbSet<Notlar> Notlar { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string conStr = "Data Source=OtomasyonDB.db";
            optionsBuilder.UseSqlite(conStr);
        }
    }
}