
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    public class DersController : Controller
    {
        OtomasyContext _context = new OtomasyContext();

        [Authorize(Roles = "Admin,Memur,Ogretmen,Ogrenci")]
        public IActionResult Index()
        {
            var dersler = _context.Dersler
                .Where(d => d.Durum == 1)
                .AsQueryable();

            if (User.IsInRole("Ogretmen"))
            {
                var ogretmenID = User.FindFirst("OgretmenID")?.Value;

                if (string.IsNullOrEmpty(ogretmenID))
                    return Forbid();

                dersler = dersler.Where(d => d.OgretmenID.ToString() == ogretmenID);
            }

            var dersList = dersler.ToList();

            ViewBag.Ogretmenler = _context.Ogretmenler
                .Where(o => o.Durum == 1)
                .ToList();

            return View(dersList);
        }

        [Authorize(Roles = "Admin,Memur")]
        public IActionResult DersKayit()
        {
            var blmList = _context.Bolumler
                .Where(b => b.Durum == 1)
                .ToList();

            var ogretmenList = _context.Ogretmenler
                .Where(o => o.Durum == 1)
                .ToList();

            ViewBag.Ogretmenler = ogretmenList;

            return View(blmList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Memur")]
        public IActionResult DersKayit(Ders ders)
        {
            if (ders != null)
            {
                ders.Durum = 1;

                _context.Dersler.Add(ders);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return RedirectToAction("DersKayit");
        }

        [Authorize(Roles = "Admin,Memur")]
        public IActionResult DersGetir(int id)
        {
            var ders = _context.Dersler.Find(id);

            if (ders == null || ders.Durum != 1)
                return NotFound();

            var blmList = _context.Bolumler
                .Where(b => b.Durum == 1)
                .ToList();

            var ogretmenList = _context.Ogretmenler
                .Where(o => o.Durum == 1)
                .ToList();

            ViewBag.Bolumler = blmList;
            ViewBag.Ogretmenler = ogretmenList;

            return View(ders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Memur")]
        public IActionResult DersSil(int id)
        {
            var ders = _context.Dersler.Find(id);

            if (ders != null && ders.Durum == 1)
            {
                ders.Durum = 0;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Memur")]
        public IActionResult DersDuzenle(Ders ders)
        {
            var mevcutDers = _context.Dersler.Find(ders.id);

            if (mevcutDers != null && mevcutDers.Durum == 1)
            {
                mevcutDers.DersAdi = ders.DersAdi;
                mevcutDers.Bolumid = ders.Bolumid;
                mevcutDers.OgretmenID = ders.OgretmenID;
                mevcutDers.ACTS = ders.ACTS;
                mevcutDers.Sinif = ders.Sinif;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
