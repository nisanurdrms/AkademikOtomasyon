
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KullaniciController : Controller
    {
        OtomasyContext _context = new OtomasyContext();
        PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public IActionResult Index()
        {
            var kullanicilar = _context.Users
                .Where(u => u.Durum == 1)
                .ToList();

            return View(kullanicilar);
        }

        public IActionResult KullaniciKayit()
        {
            ViewBag.Ogrenciler = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .ToList();

            ViewBag.Ogretmenler = _context.Ogretmenler
                .Where(o => o.Durum == 1)
                .ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult KullaniciKayit(
            string userName,
            string email,
            string password,
            string role,
            int? OgrenciID,
            int? OgretmenID)
        {
            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
            {
                ViewBag.Hata = "Tüm alanları doldurun. Şifre en az 8 karakter olmalıdır.";
                return KullaniciKayitHata();
            }

            if (!_context.Users.Any(u => u.userName == userName) &&
                (role == "Admin" || role == "Memur" ||
                 role == "Ogrenci" || role == "Ogretmen"))
            {
                if (role == "Ogrenci" &&
                    (OgrenciID == null ||
                     !_context.Ogrenciler.Any(o => o.id == OgrenciID && o.Durum == 1) ||
                     _context.Users.Any(u => u.OgrenciID == OgrenciID)))
                {
                    ViewBag.Hata = "Geçerli ve henüz hesabı olmayan bir öğrenci seçiniz.";
                    return KullaniciKayitHata();
                }

                if (role == "Ogretmen" &&
                    (OgretmenID == null ||
                     !_context.Ogretmenler.Any(o => o.id == OgretmenID && o.Durum == 1) ||
                     _context.Users.Any(u => u.OgretmenID == OgretmenID)))
                {
                    ViewBag.Hata = "Geçerli ve henüz hesabı olmayan bir öğretmen seçiniz.";
                    return KullaniciKayitHata();
                }

                User yeniKullanici = new User
                {
                    userName = userName,
                    Email = email,
                    Role = role,
                    OgrenciID = role == "Ogrenci" ? OgrenciID : null,
                    OgretmenID = role == "Ogretmen" ? OgretmenID : null,
                    Durum = 1
                };

                yeniKullanici.PasswordHash = _passwordHasher.HashPassword(
                    yeniKullanici, password
                );

                _context.Users.Add(yeniKullanici);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Hata = "Bu kullanıcı adı zaten kullanılıyor veya kullanıcı türü geçersiz.";
            return KullaniciKayitHata();
        }

        private IActionResult KullaniciKayitHata()
        {
            ViewBag.Ogrenciler = _context.Ogrenciler
                .Where(o => o.Durum == 1)
                .ToList();

            ViewBag.Ogretmenler = _context.Ogretmenler
                .Where(o => o.Durum == 1)
                .ToList();

            return View("KullaniciKayit");
        }

        public IActionResult KullaniciPasif(int id)
{
    var kullanici = _context.Users.Find(id);

    if (kullanici != null && kullanici.userID != 1)
    {
        kullanici.Durum = 0;
        _context.SaveChanges();
    }

    return RedirectToAction("Index");
}
    }
}
