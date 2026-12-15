
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Net;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers
{
    public class SetupController : Controller
    {
        OtomasyContext _context = new OtomasyContext();
        PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        [AllowAnonymous]
        public IActionResult AdminOlustur()
        {
            if (HttpContext.Connection.RemoteIpAddress == null ||
                !IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress) ||
                _context.Users.Any())
            {
                return NotFound();
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult AdminOlustur(string userName, string email, string password)
        {
            if (HttpContext.Connection.RemoteIpAddress == null ||
                !IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress) ||
                _context.Users.Any())
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
            {
                ViewBag.Hata = "Tüm alanları doldurun. Şifre en az 8 karakter olmalıdır.";
                return View();
            }

            User yeniAdmin = new User
            {
                userName = userName,
                Email = email,
                Role = "Admin",
                Durum = 1
            };

            yeniAdmin.PasswordHash = _passwordHasher.HashPassword(
                yeniAdmin, password
            );

            _context.Users.Add(yeniAdmin);
            _context.SaveChanges();

            return RedirectToAction("AdminLogin", "Account");
        }
    }
}
