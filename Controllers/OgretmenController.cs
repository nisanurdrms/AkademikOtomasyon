
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    public class OgretmenController : Controller
    {
        OtomasyContext _context = new OtomasyContext();

        // Öğretmen listesini görüntüleme
        [Authorize(Roles = "Admin,Memur,Ogretmen,Ogrenci")]
        public IActionResult Index()
        {
            var ogretmenler = _context.Ogretmenler
                .Where(o => o.Durum == 1)
                .AsQueryable();

            // Öğretmen yalnızca kendi kaydını görebilir
            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (string.IsNullOrEmpty(ogretmenID))
                    return Forbid();

                int id = int.Parse(ogretmenID);

                ogretmenler = ogretmenler.Where(o => o.id == id);
            }

            return View(ogretmenler.ToList());
        }

        // Öğretmenin kendi profilini görüntüleme
        [Authorize(Roles = "Ogretmen")]
        public IActionResult Profilim()
        {
            var ogretmenID = User.FindFirst("OgretmenID")?.Value;

            if (string.IsNullOrEmpty(ogretmenID))
                return Forbid();

            int id = int.Parse(ogretmenID);

            var ogretmen = _context.Ogretmenler
                .FirstOrDefault(o => o.id == id && o.Durum == 1);

            if (ogretmen == null)
                return NotFound();

            return View("OgretmenGetir", ogretmen);
        }

        // Öğretmen kayıt sayfası
        [Authorize(Roles = "Admin")]
        public IActionResult OgretmenKayit()
        {
            var blmList = _context.Bolumler
                .Where(b => b.Durum == 1)
                .ToList();

            return View(blmList);
        }

        // Öğretmen kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult OgretmenKayit(Ogretmen ogretmen)
        {
            if (ogretmen != null)
            {
                ogretmen.Durum = 1;

                _context.Ogretmenler.Add(ogretmen);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return RedirectToAction("OgretmenKayit");
        }

        // Öğretmen bilgilerini getirme
        [Authorize(Roles = "Admin")]
        public IActionResult OgretmenGetir(int id)
        {
            var ogretmen = _context.Ogretmenler
                .FirstOrDefault(o => o.id == id && o.Durum == 1);

            if (ogretmen == null)
                return NotFound();

            return View(ogretmen);
        }

        // Öğretmen bilgilerini güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult OgretmenDuzenle(Ogretmen ogretmen)
        {
            var mevcutOgretmen = _context.Ogretmenler
                .FirstOrDefault(o => o.id == ogretmen.id && o.Durum == 1);

            if (mevcutOgretmen != null)
            {
                mevcutOgretmen.Ad = ogretmen.Ad;
                mevcutOgretmen.Soyad = ogretmen.Soyad;
                mevcutOgretmen.Bolumid = ogretmen.Bolumid;
                mevcutOgretmen.Unvan = ogretmen.Unvan;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Öğretmen kaydını pasifleştirme
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult OgretmenSil(int id)
        {
            var ogretmen = _context.Ogretmenler
                .FirstOrDefault(o => o.id == id && o.Durum == 1);

            if (ogretmen != null)
            {
                ogretmen.Durum = 0;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
