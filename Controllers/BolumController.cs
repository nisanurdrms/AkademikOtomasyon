
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BolumController : Controller
    {
        OtomasyContext _context = new OtomasyContext();

        // Bölüm listesini görüntüleme
        public IActionResult Index()
        {
            var bolumList = _context.Bolumler
                .Where(b => b.Durum == 1)
                .ToList();

            return View(bolumList);
        }

        // Bölüm silme (pasifleştirme)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BolumSil(int id)
        {
            var blm = _context.Bolumler
                .FirstOrDefault(b => b.id == id && b.Durum == 1);

            if (blm != null)
            {
                blm.Durum = 0;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Bölüm kayıt sayfası
        public IActionResult BolumKayit()
        {
            return View();
        }

        // Bölüm kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BolumKayit(Bolum bolum)
        {
            if (bolum != null)
            {
                bolum.Durum = 1;

                _context.Bolumler.Add(bolum);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Bölüm bilgilerini getirme
        public IActionResult BolumGetir(int id)
        {
            var blm = _context.Bolumler
                .FirstOrDefault(b => b.id == id && b.Durum == 1);

            if (blm == null)
                return NotFound();

            return View(blm);
        }

        // Bölüm düzenleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BolumDuzenle(Bolum blm)
        {
            var bolum = _context.Bolumler
                .FirstOrDefault(b => b.id == blm.id && b.Durum == 1);

            if (bolum != null)
            {
                bolum.BolumAdi = blm.BolumAdi;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
