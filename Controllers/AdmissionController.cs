
using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers
{
    public class AdmissionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdmissionController(ApplicationDbContext context)
        {
            _context = context;
        }

        private readonly string[] _sectionTypes =
        {
            "شروط القبول",
            "الأوراق المطلوبة",
            "إجراءات التسجيل",
            "اللوائح الأكاديمية",
            "مواعيد القبول والتسجيل"
        };

        // عرض معلومات القبول والتسجيل
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var query = _context.AdmissionContents.AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(x => x.IsPublished);
            }

            var contents = await query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.AdmissionID)
                .ToListAsync();

            return View(contents);
        }

        // فتح استمارة الإضافة للقسم المحدد
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create(string sectionType)
        {
            if (!_sectionTypes.Contains(sectionType))
            {
                TempData["Error"] = "القسم المحدد غير صحيح";
                return RedirectToAction(nameof(Index));
            }

            var model = new AdmissionContent
            {
                SectionType = sectionType,
                IsPublished = true
            };

            return View(model);
        }

        // حفظ بند جديد
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdmissionContent model)
        {
            if (!_sectionTypes.Contains(model.SectionType))
            {
                ModelState.AddModelError(
                    "SectionType",
                    "القسم المحدد غير صحيح"
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.CreatedAt = DateTime.Now;

            _context.AdmissionContents.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "تمت إضافة البند بنجاح";

            return RedirectToAction(nameof(Index));
        }

        // فتح صفحة التعديل
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.AdmissionContents
                .FirstOrDefaultAsync(x => x.AdmissionID == id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        // حفظ التعديلات
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            AdmissionContent model)
        {
            if (id != model.AdmissionID)
                return BadRequest();

            var item = await _context.AdmissionContents
                .FirstOrDefaultAsync(x => x.AdmissionID == id);

            if (item == null)
                return NotFound();

            if (!_sectionTypes.Contains(model.SectionType))
            {
                ModelState.AddModelError(
                    "SectionType",
                    "القسم المحدد غير صحيح"
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            item.SectionType = model.SectionType;
            item.Title = model.Title;
            item.Content = model.Content;
            item.DisplayOrder = model.DisplayOrder;
            item.IsPublished = model.IsPublished;
            item.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم تعديل البند بنجاح";

            return RedirectToAction(nameof(Index));
        }

        // نشر البند أو إخفاؤه
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(int id)
        {
            var item = await _context.AdmissionContents
                .FirstOrDefaultAsync(x => x.AdmissionID == id);

            if (item == null)
                return NotFound();

            item.IsPublished = !item.IsPublished;
            item.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] = item.IsPublished
                ? "تم نشر البند بنجاح"
                : "تم إخفاء البند بنجاح";

            return RedirectToAction(nameof(Index));
        }

        // حذف بند
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.AdmissionContents
                .FirstOrDefaultAsync(x => x.AdmissionID == id);

            if (item == null)
                return NotFound();

            _context.AdmissionContents.Remove(item);

            await _context.SaveChangesAsync();

            TempData["Success"] = "تم حذف البند بنجاح";

            return RedirectToAction(nameof(Index));
        }
    }
}
