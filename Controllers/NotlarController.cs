
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    public class NotlarController : Controller
    {
        OtomasyContext _context = new OtomasyContext();

        // Not listesini görüntüleme
        [Authorize(Roles = "Admin,Memur,Ogretmen,Ogrenci")]
        public IActionResult Index()
        {
            var notlar = _context.Notlar
                .Where(n => n.Durum == 1)
                .AsQueryable();

            // Öğretmen yalnızca kendi derslerinin notlarını görür
            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (!int.TryParse(ogretmenID, out int id))
                    return Forbid();

                var ogretmenDersleri = _context.Dersler
                    .Where(d => d.OgretmenID == id && d.Durum == 1)
                    .Select(d => d.id)
                    .ToList();

                notlar = notlar.Where(n => ogretmenDersleri.Contains(n.DersID));
            }
            // Öğrenci yalnızca kendi notlarını görür
            else if (User.IsInRole("Ogrenci"))
            {
                var ogrenciID = User.FindFirst("OgrenciID")?.Value;

                if (!int.TryParse(ogrenciID, out int id))
                    return Forbid();

                notlar = notlar.Where(n => n.OgrenciID == id);
            }

            var notList = notlar.ToList();

            ViewBag.Ogrenciler = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .ToList();

            ViewBag.Dersler = _context.Dersler
                .Where(d => d.Durum == 1)
                .ToList();

            return View(notList);
        }

        // Not bilgilerini getirme
        [Authorize(Roles = "Admin,Ogretmen")]
        public IActionResult NotGetir(int id)
        {
            var not = _context.Notlar
                .FirstOrDefault(n => n.id == id && n.Durum == 1);

            if (not == null)
                return NotFound();

            // Öğretmen yalnızca kendi dersinin notunu açabilir
            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (!int.TryParse(ogretmenID, out int idOgretmen))
                    return Forbid();

                var ders = _context.Dersler
                    .FirstOrDefault(d => d.id == not.DersID && d.Durum == 1);

                if (ders == null || ders.OgretmenID != idOgretmen)
                    return Forbid();
            }

            ViewBag.Ogrenciler = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .ToList();

            var dersList = _context.Dersler
                .Where(d => d.Durum == 1)
                .ToList();

            // Öğretmen yalnızca kendi derslerini seçebilir
            if (User.IsInRole("Ogretmen"))
            {
                var idOgretmen = int.Parse(User.FindFirst("OgretmenID")!.Value);

                dersList = dersList
                    .Where(d => d.OgretmenID == idOgretmen)
                    .ToList();
            }

            ViewBag.Dersler = dersList;

            return View(not);
        }

        // Not düzenleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Ogretmen")]
        public IActionResult NotDuzenle(Notlar not)
        {
            var mevcutNot = _context.Notlar
                .FirstOrDefault(n => n.id == not.id && n.Durum == 1);

            if (mevcutNot == null)
                return NotFound();

            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (!int.TryParse(ogretmenID, out int idOgretmen))
                    return Forbid();

                var mevcutDers = _context.Dersler
                    .FirstOrDefault(d => d.id == mevcutNot.DersID && d.Durum == 1);

                var yeniDers = _context.Dersler
                    .FirstOrDefault(d => d.id == not.DersID && d.Durum == 1);

                if (mevcutDers == null || yeniDers == null ||
                    mevcutDers.OgretmenID != idOgretmen ||
                    yeniDers.OgretmenID != idOgretmen)
                    return Forbid();
            }

            var ogrenci = _context.Ogrenciler
                .FirstOrDefault(o => o.id == not.OgrenciID && o.Durum == 1);

            if (ogrenci == null)
                return BadRequest();

            mevcutNot.OgrenciID = not.OgrenciID;
            mevcutNot.DersID = not.DersID;
            mevcutNot.Vize = not.Vize;
            mevcutNot.Final = not.Final;
            mevcutNot.Sonuc = (not.Vize * 0.40) + (not.Final * 0.60);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Not silme - yalnızca Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult NotSil(int id)
        {
            var not = _context.Notlar
                .FirstOrDefault(n => n.id == id && n.Durum == 1);

            if (not != null)
            {
                not.Durum = 0;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Not kayıt sayfası
        [Authorize(Roles = "Admin,Ogretmen")]
        public IActionResult NotKayit()
        {
            var ogrList = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .ToList();

            var dersList = _context.Dersler
                .Where(d => d.Durum == 1)
                .ToList();

            // Öğretmen yalnızca kendi derslerini seçebilir
            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (!int.TryParse(ogretmenID, out int id))
                    return Forbid();

                dersList = dersList
                    .Where(d => d.OgretmenID == id)
                    .ToList();
            }

            ViewBag.Ogrenciler = ogrList;
            ViewBag.Dersler = dersList;

            return View();
        }

        // Not kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Ogretmen")]
        public IActionResult NotKayit(Notlar not)
        {
            var ders = _context.Dersler
                .FirstOrDefault(d => d.id == not.DersID && d.Durum == 1);

            var ogrenci = _context.Ogrenciler
                .FirstOrDefault(o => o.id == not.OgrenciID && o.Durum == 1);

            if (ders == null || ogrenci == null)
                return BadRequest();

            // Öğretmen yalnızca kendi dersine not ekleyebilir
            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (!int.TryParse(ogretmenID, out int id))
                    return Forbid();

                if (ders.OgretmenID != id)
                    return Forbid();
            }

            not.Sonuc = (not.Vize * 0.40) + (not.Final * 0.60);
            not.Durum = 1;

            _context.Notlar.Add(not);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
