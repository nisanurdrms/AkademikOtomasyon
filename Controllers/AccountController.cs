
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    public class AccountController : Controller
    {
        OtomasyContext _context = new OtomasyContext();
        PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult OgrenciLogin()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult OgretmenLogin()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult MemurLogin()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgrenciLogin(string userName, string password)
        {
            return await GirisYap(userName, password, "Ogrenci");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OgretmenLogin(string userName, string password)
        {
            return await GirisYap(userName, password, "Ogretmen");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MemurLogin(string userName, string password)
        {
            return await GirisYap(userName, password, "Memur");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(string userName, string password)
        {
            return await GirisYap(userName, password, "Admin");
        }

        private async Task<IActionResult> GirisYap(
            string userName,
            string password,
            string beklenenRol)
        {
            var kullanici = _context.Users.FirstOrDefault(u =>
                u.userName == userName &&
                u.Role == beklenenRol &&
                u.Durum == 1);

            if (kullanici == null)
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                return View(beklenenRol + "Login");
            }

            var sonuc = _passwordHasher.VerifyHashedPassword(
                kullanici,
                kullanici.PasswordHash,
                password
            );

            if (sonuc == PasswordVerificationResult.Failed)
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                return View(beklenenRol + "Login");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, kullanici.userID.ToString()),
                new Claim(ClaimTypes.Name, kullanici.userName),
                new Claim(ClaimTypes.Role, kullanici.Role)
            };

            if (kullanici.OgrenciID.HasValue)
            {
                claims.Add(new Claim(
                    "OgrenciID",
                    kullanici.OgrenciID.Value.ToString()
                ));
            }

            if (kullanici.OgretmenID.HasValue)
            {
                claims.Add(new Claim(
                    "OgretmenID",
                    kullanici.OgretmenID.Value.ToString()
                ));
            }

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CookieAuth", principal);

            switch (kullanici.Role)
            {
                case "Admin":
                    return RedirectToAction("Index", "Home");

                case "Memur":
                    return RedirectToAction("Index", "Home");

                case "Ogretmen":
                    return RedirectToAction("Index", "Home");

                case "Ogrenci":
                    return RedirectToAction("Index", "Home");

                default:
                    await HttpContext.SignOutAsync("CookieAuth");
                    return RedirectToAction("Index", "Account");
            }
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");

            return RedirectToAction("Index", "Account");
        }
    }
}
