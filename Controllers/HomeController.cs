
using System.Diagnostics;
using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // جلب آخر ثلاثة أخبار منشورة
        var news = await _context.NewsAndAnnouncements
            .Where(x => x.IsPublished)
            .OrderByDescending(x => x.PublishedAt ?? x.CreatedAt)
            .Take(3)
            .ToListAsync();

        // جلب معلومات القبول والتسجيل المنشورة فقط
        var admissionContents = await _context.AdmissionContents
            .Where(x => x.IsPublished)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.AdmissionID)
            .ToListAsync();

        // إرسال معلومات القبول إلى الصفحة الرئيسية
        ViewBag.AdmissionContents = admissionContents;

        return View(news);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}
