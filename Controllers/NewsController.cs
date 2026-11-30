using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers
{
    public class NewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public NewsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // =========================================
        // عرض الأخبار والإعلانات للزوار
        // =========================================
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var query = _context.NewsAndAnnouncements.AsQueryable();

            // الزوار يشاهدون المنشورات المنشورة فقط
            // المسؤول يستطيع مشاهدة المنشورات والمسودات
            if (!User.IsInRole("Admin"))
            {
                query = query.Where(x => x.IsPublished);
            }

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(items);
        }
        // =========================================
        // عرض تفاصيل الخبر والصور الإضافية
        // =========================================

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var query = _context.NewsAndAnnouncements.AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(x => x.IsPublished);
            }

            var news = await query.FirstOrDefaultAsync(
                x => x.NewsID == id);

            if (news == null)
            {
                return NotFound();
            }

            ViewBag.AdditionalImages = await _context.NewsImages
                .Where(x => x.NewsID == id)
                .OrderBy(x => x.ImageID)
                .ToListAsync();

            return View(news);
        }

        // =========================================
        // فتح صفحة إضافة خبر أو إعلان
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // =========================================
        // حفظ خبر أو إعلان مع عدة صور
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            NewsAndAnnouncement model,
            IFormFile? imageFile,
            List<IFormFile>? additionalImages)
        {
            ModelState.Remove(nameof(model.ImagePath));

            // التحقق من الصور الإضافية
            if (!ValidateAdditionalImages(additionalImages))
            {
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? imagePath = null;

            // حفظ صورة الغلاف الأساسية
            if (imageFile != null && imageFile.Length > 0)
            {
                imagePath = await SaveImageAsync(imageFile);

                if (imagePath == null)
                {
                    return View(model);
                }
            }

            model.ImagePath = imagePath;
            model.CreatedAt = DateTime.Now;

            model.PublishedAt = model.IsPublished
                ? DateTime.Now
                : null;

            _context.NewsAndAnnouncements.Add(model);

            await _context.SaveChangesAsync();

            // حفظ الصور الإضافية وربطها بالخبر
            if (additionalImages != null)
            {
                foreach (var file in additionalImages.Where(f => f.Length > 0))
                {
                    var savedPath = await SaveImageAsync(file);
                    if (savedPath != null)
                    {
                        _context.NewsImages.Add(new NewsImage
                        {
                            NewsID = model.NewsID,
                            ImagePath = savedPath,
                            CreatedAt = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();
            }

            TempData["Success"] =
                "تمت إضافة الخبر أو الإعلان والصور بنجاح";

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // فتح صفحة تعديل الخبر
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.NewsAndAnnouncements
                .FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            await LoadAdditionalImagesAsync(id);

            return View(item);
        }

        // =========================================
        // حفظ تعديلات الخبر وإضافة صور جديدة
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            NewsAndAnnouncement model,
            IFormFile? imageFile,
            List<IFormFile>? additionalImages)
        {
            var existingItem = await _context.NewsAndAnnouncements
                .FindAsync(id);

            if (existingItem == null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(model.ImagePath));

            if (!ValidateAdditionalImages(additionalImages))
            {
                await LoadAdditionalImagesAsync(id);
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                await LoadAdditionalImagesAsync(id);
                return View(model);
            }

            string? newImagePath = null;

            // استبدال صورة الغلاف إذا تم اختيار صورة جديدة
            if (imageFile != null && imageFile.Length > 0)
            {
                newImagePath = await SaveImageAsync(imageFile);

                if (newImagePath == null)
                {
                    await LoadAdditionalImagesAsync(id);
                    return View(model);
                }
            }

            existingItem.Title = model.Title;
            existingItem.Content = model.Content;
            existingItem.NewsType = model.NewsType;

            if (existingItem.IsPublished != model.IsPublished)
            {
                existingItem.PublishedAt = model.IsPublished
                    ? DateTime.Now
                    : null;
            }

            existingItem.IsPublished = model.IsPublished;

            // تحديث صورة الغلاف
            if (newImagePath != null)
            {
                var oldImagePath = existingItem.ImagePath;
                existingItem.ImagePath = newImagePath;

                await _context.SaveChangesAsync();

                DeleteImage(oldImagePath);
            }
            else
            {
                await _context.SaveChangesAsync();
            }

            // إضافة الصور الإضافية الجديدة
            if (additionalImages != null)
            {
                foreach (var file in additionalImages.Where(f => f.Length > 0))
                {
                    var savedPath = await SaveImageAsync(file);

                    if (savedPath != null)
                    {
                        _context.NewsImages.Add(new NewsImage
                        {
                            NewsID = id,
                            ImagePath = savedPath,
                            CreatedAt = DateTime.Now
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "تم تعديل الخبر والصور بنجاح";

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // حذف صورة إضافية بصورة مستقلة
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAdditionalImage(int imageId)
        {
            var image = await _context.NewsImages
                .FirstOrDefaultAsync(x => x.ImageID == imageId);

            if (image == null)
            {
                return NotFound();
            }

            int newsId = image.NewsID;
            string imagePath = image.ImagePath;

            _context.NewsImages.Remove(image);

            await _context.SaveChangesAsync();

            DeleteImage(imagePath);

            TempData["Success"] = "تم حذف الصورة بنجاح";

            return RedirectToAction(nameof(Edit), new { id = newsId });
        }

        // =========================================
        // حذف خبر أو إعلان وجميع صوره
        // =========================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.NewsAndAnnouncements
                .FirstOrDefaultAsync(x => x.NewsID == id);

            if (item == null)
            {
                return NotFound();
            }

            // جلب الصور الإضافية قبل حذف الخبر
            var additionalImages = await _context.NewsImages
                .Where(x => x.NewsID == id)
                .ToListAsync();

            string? coverImagePath = item.ImagePath;

            _context.NewsAndAnnouncements.Remove(item);

            // حذف الخبر سيحذف سجلات صوره الإضافية
            // تلقائياً بسبب علاقة Cascade في قاعدة البيانات
            await _context.SaveChangesAsync();

            // حذف الملفات الفعلية من مجلد الصور
            DeleteImage(coverImagePath);

            foreach (var image in additionalImages)
            {
                DeleteImage(image.ImagePath);
            }

            TempData["Success"] =
                "تم حذف الخبر وجميع صوره بنجاح";

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // التحقق من الصور الإضافية
        // =========================================

        private bool ValidateAdditionalImages(
            List<IFormFile>? additionalImages)
        {
            if (additionalImages == null)
            {
                return true;
            }

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            foreach (var file in additionalImages.Where(f => f.Length > 0))
            {
                var extension = Path.GetExtension(file.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "additionalImages",
                        "الصيغ المسموحة للصور هي JPG و PNG و WEBP");

                    return false;
                }

                if (file.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "additionalImages",
                        "يجب ألا يتجاوز حجم كل صورة 5 ميجابايت");

                    return false;
                }
            }

            return true;
        }

        // =========================================
        // حفظ الصورة داخل مجلد الأخبار
        // =========================================

        private async Task<string?> SaveImageAsync(IFormFile imageFile)
        {
            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };
            var extension = Path.GetExtension(imageFile.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "imageFile",
                    "الصيغ المسموحة هي JPG و PNG و WEBP");

                return null;
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    "imageFile",
                    "حجم الصورة يجب ألا يتجاوز 5 ميجابايت");

                return null;
            }

            var folder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "news");

            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString()
                + extension;

            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return "/uploads/news/" + fileName;
        }

        // =========================================
        // حذف ملف الصورة من المجلد
        // =========================================

        private void DeleteImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            var fileName = Path.GetFileName(imagePath);

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "news",
                fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }

        // =========================================
        // تحميل الصور الإضافية في صفحة التعديل
        // =========================================

        private async Task LoadAdditionalImagesAsync(int newsId)
        {
            ViewBag.AdditionalImages = await _context.NewsImages
                .Where(x => x.NewsID == newsId)
                .OrderBy(x => x.ImageID)
                .ToListAsync();
        }
    }
}