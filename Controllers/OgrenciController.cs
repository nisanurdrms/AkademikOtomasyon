
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    public class OgrenciController : Controller
    {
        OtomasyContext _context = new OtomasyContext();

        [Authorize(Roles = "Admin,Memur,Ogretmen")]
        public IActionResult Index()
        {
            var ogrList = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .ToList();

            return View(ogrList);
        }

        [Authorize(Roles = "Admin,Memur")]
        public IActionResult OgrenciKayit()
        {
            var blmList = _context.Bolumler
                .Where(b => b.Durum == 1)
                .ToList();

            return View(blmList);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Memur")]
        public IActionResult OgrenciKayit(Ogrenci ogr)
        {
            if (ogr != null)
            {
                ogr.Durum = 1;

                _context.Ogrenciler.Add(ogr);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return RedirectToAction("OgrenciKayit");
        }

        [Authorize(Roles = "Admin,Memur,Ogretmen")]
        public IActionResult OgrenciListele(string ogrenciNo, string adi, string soyadi)
        {
            var ogrenciler = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .AsQueryable();

            if (!string.IsNullOrEmpty(ogrenciNo))
            {
                ogrenciler = ogrenciler.Where(o => o.OgrNo.ToString().Contains(ogrenciNo));
            }

            if (!string.IsNullOrEmpty(adi))
            {
                ogrenciler = ogrenciler.Where(o => o.Ad.Contains(adi));
            }

            if (!string.IsNullOrEmpty(soyadi))
            {
                ogrenciler = ogrenciler.Where(o => o.Soyad.Contains(soyadi));
            }

            ViewData["ogrenciNo"] = ogrenciNo;
            ViewData["adi"] = adi;
            ViewData["soyadi"] = soyadi;

            return View("Index", ogrenciler.ToList());
        }

        [Authorize(Roles = "Admin,Memur,Ogretmen")]
        public IActionResult OgrenciGetir(int id)
        {
            var ogr = _context.Ogrenciler.Find(id);

            if (ogr == null || ogr.Durum != 1)
                return NotFound();

            return View(ogr);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Memur")]
        public IActionResult OgrenciDuzenle(Ogrenci ogr)
        {
            var ogrenci = _context.Ogrenciler.Find(ogr.id);

            if (ogrenci != null && ogrenci.Durum == 1)
            {
                ogrenci.OgrNo = ogr.OgrNo;
                ogrenci.Ad = ogr.Ad;
                ogrenci.Soyad = ogr.Soyad;
                ogrenci.ePosta = ogr.ePosta;
                ogrenci.Bolumid = ogr.Bolumid;
                ogrenci.Sinif = ogr.Sinif;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Memur")]
        public IActionResult OgrenciSil(int id)
        {
            var ogrenci = _context.Ogrenciler.Find(id);

            if (ogrenci != null && ogrenci.Durum == 1)
            {
                ogrenci.Durum = 0;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Ogrenci")]
        public IActionResult Profilim()
        {
            var ogrenciID = User.FindFirst("OgrenciID")?.Value;

            if (string.IsNullOrEmpty(ogrenciID))
                return Forbid();

            var ogrenci = _context.Ogrenciler.FirstOrDefault(o =>
                o.id.ToString() == ogrenciID && o.Durum == 1);

            if (ogrenci == null)
                return NotFound();

            return View("OgrenciGetir", ogrenci);
        }
    }
}
