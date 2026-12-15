
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AkademikOtomasyon.Models;

namespace AkademikOtomasyon.Controllers;

[Authorize]
public class HomeController : Controller
{
    OtomasyContext _context = new OtomasyContext();

    public IActionResult Index()
    {
        ViewBag.OgrenciSayisi = _context.Ogrenciler
            .Count(o => o.Durum == 1);

        ViewBag.DersSayisi = _context.Dersler
            .Count(d => d.Durum == 1);

        ViewBag.BolumSayisi = _context.Bolumler
            .Count(b => b.Durum == 1);

        ViewBag.OgretmenSayisi = _context.Ogretmenler
            .Count(o => o.Durum == 1);

        ViewBag.NotSayisi = _context.Notlar
            .Count(n => n.Durum == 1);

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
