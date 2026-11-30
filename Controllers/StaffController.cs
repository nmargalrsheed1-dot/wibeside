using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using AlBattanaUniversity.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private const long MaxImageSize = 5 * 1024 * 1024;
        private const long MaxPdfSize = 10 * 1024 * 1024;

        public StaffController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // عرض فئات الكادر للزوار
        public async Task<IActionResult> Index()
        {
            var categories = await _context.StaffCategories
                .Include(c => c.StaffMembers)
                .ToListAsync();

            return View(categories);
        }

        // عرض أعضاء الفئة للزوار
        public async Task<IActionResult> Members(int id)
        {
            var category = await _context.StaffCategories
                .Include(c => c.StaffMembers.Where(m => m.IsActive))
                .FirstOrDefaultAsync(c => c.CategoryID == id);

            if (category == null)
                return NotFound();

            ViewBag.CategoryName = category.CategoryName;

            return View("~/Views/Staff/Members.cshtml",
                category.StaffMembers);
        }

        // تجهيز قائمة الفئات
        private async Task LoadCategoriesAsync(int? selectedId = null)
        {
            ViewBag.Categories = new SelectList(
                await _context.StaffCategories.ToListAsync(),
                "CategoryID",
                "CategoryName",
                selectedId
            );
        }

        // التحقق من توقيع الصورة الحقيقي
        private async Task<bool> IsValidImageAsync(IFormFile file)
        {
            if (file == null|| file.Length == 0||
                file.Length > MaxImageSize)
                return false;

            byte[] header = new byte[12];

            using var stream = file.OpenReadStream();
            int count = await stream.ReadAsync(header, 0, header.Length);

            bool jpeg = count >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF;

            bool png = count >= 8 &&
                header[0] == 0x89 &&
                header[1] == 0x50 &&
                header[2] == 0x4E &&
                header[3] == 0x47;

            bool webp = count >= 12 &&
                header[0] == 0x52 &&
                header[1] == 0x49 &&
                header[2] == 0x46 &&
                header[3] == 0x46 &&
                header[8] == 0x57 &&
                header[9] == 0x45 &&
                header[10] == 0x42 &&
                header[11] == 0x50;

            return jpeg || png|| webp;
        }

        // التحقق من ملف PDF
        private async Task<bool> IsValidPdfAsync(IFormFile file)
        {
            if (file == null || file.Length == 0||
                file.Length > MaxPdfSize)
                return false;

            byte[] header = new byte[5];

            using var stream = file.OpenReadStream();
            int count = await stream.ReadAsync(header, 0, 5);

            return count == 5 &&
                header[0] == 0x25 &&
                header[1] == 0x50 &&
                header[2] == 0x44 &&
                header[3] == 0x46 &&
                header[4] == 0x2D;
        }

        // حفظ ملف داخل مجلد الرفع
        private async Task<string> SaveFileAsync(
            IFormFile file,
            string folder,
            string extension)
        {
            string directory = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "staff",
                folder
            );
            Directory.CreateDirectory(directory);

            string fileName = Guid.NewGuid().ToString("N")
                + extension;

            string fullPath = Path.Combine(directory, fileName);

            using var stream = new FileStream(
                fullPath,
                FileMode.CreateNew
            );

            await file.CopyToAsync(stream);

            return $"/uploads/staff/{folder}/{fileName}";
        }

        // حذف ملف محفوظ داخل مجلد الرفع
        private void DeleteUploadedFile(string? relativePath, string folder)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            string fileName = Path.GetFileName(relativePath);

            if (string.IsNullOrWhiteSpace(fileName))
                return;

            string fullPath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "staff",
                folder,
                fileName
            );

            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        // فتح صفحة إضافة عضو
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View(new StaffMemberFormViewModel());
        }

        // حفظ عضو جديد
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(16 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            StaffMemberFormViewModel model)
        {
            if (!await _context.StaffCategories.AnyAsync(
                c => c.CategoryID == model.CategoryID))
            {
                ModelState.AddModelError(
                    "CategoryID",
                    "يرجى اختيار فئة صحيحة"
                );
            }

            if (model.ImageFile != null)
            {
                string extension = Path.GetExtension(
                    model.ImageFile.FileName).ToLowerInvariant();

                if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }
                    .Contains(extension) ||
                    !await IsValidImageAsync(model.ImageFile))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "الصورة غير صالحة أو حجمها أكبر من 5 ميجابايت"
                    );
                }
            }

            if (model.CVFile != null)
            {
                if (Path.GetExtension(model.CVFile.FileName)
                        .ToLowerInvariant() != ".pdf" ||
                    !await IsValidPdfAsync(model.CVFile))
                {
                    ModelState.AddModelError(
                        "CVFile",
                        "يرجى اختيار ملف PDF صالح لا يتجاوز 10 ميجابايت"
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model.CategoryID);
                return View(model);
            }

            var member = new StaffMember
            {
                FullName = model.FullName,
                EnglishName = model.EnglishName,
                JobTitle = model.JobTitle,
                Department = model.Department,
                Specialty = model.Specialty,
                Bio = model.Bio,
                Email = model.Email,
                CategoryID = model.CategoryID,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            if (model.ImageFile != null)
            {
                string extension = Path.GetExtension(
                    model.ImageFile.FileName).ToLowerInvariant();

                member.ImagePath = await SaveFileAsync(
                    model.ImageFile, "images", extension);
            }

            if (model.CVFile != null)
            {
                member.CVPath = await SaveFileAsync(
                    model.CVFile, "cvs", ".pdf");
            }
            _context.StaffMembers.Add(member);
            await _context.SaveChangesAsync();

            return RedirectToAction("Members",
                new { id = member.CategoryID });
        }

        // فتح صفحة تعديل عضو
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var member = await _context.StaffMembers
                .FirstOrDefaultAsync(m => m.MemberID == id);

            if (member == null)
                return NotFound();

            var model = new StaffMemberFormViewModel
            {
                MemberID = member.MemberID,
                FullName = member.FullName,
                EnglishName = member.EnglishName,
                JobTitle = member.JobTitle,
                Department = member.Department,
                Specialty = member.Specialty,
                Bio = member.Bio,
                Email = member.Email,
                CategoryID = member.CategoryID,
                ExistingImagePath = member.ImagePath,
                ExistingCVPath = member.CVPath
            };

            await LoadCategoriesAsync(member.CategoryID);
            return View(model);
        }

        // حفظ تعديلات العضو
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(16 * 1024 * 1024)]
        public async Task<IActionResult> Edit(
            int id,
            StaffMemberFormViewModel model)
        {
            if (id != model.MemberID)
                return BadRequest();

            var member = await _context.StaffMembers
                .FirstOrDefaultAsync(m => m.MemberID == id);

            if (member == null)
                return NotFound();

            if (!await _context.StaffCategories.AnyAsync(
                c => c.CategoryID == model.CategoryID))
            {
                ModelState.AddModelError(
                    "CategoryID",
                    "يرجى اختيار فئة صحيحة"
                );
            }

            if (model.ImageFile != null)
            {
                string extension = Path.GetExtension(
                    model.ImageFile.FileName).ToLowerInvariant();

                if (!new[] { ".jpg", ".jpeg", ".png", ".webp" }
                    .Contains(extension) ||
                    !await IsValidImageAsync(model.ImageFile))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "الصورة غير صالحة أو حجمها أكبر من 5 ميجابايت"
                    );
                }
            }

            if (model.CVFile != null)
            {
                if (Path.GetExtension(model.CVFile.FileName)
                        .ToLowerInvariant() != ".pdf" ||
                    !await IsValidPdfAsync(model.CVFile))
                {
                    ModelState.AddModelError(
                        "CVFile",
                        "يرجى اختيار ملف PDF صالح لا يتجاوز 10 ميجابايت"
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                model.ExistingImagePath = member.ImagePath;
                model.ExistingCVPath = member.CVPath;

                await LoadCategoriesAsync(model.CategoryID);
                return View(model);
            }

            string? oldImage = member.ImagePath;
            string? oldCV = member.CVPath;

            member.FullName = model.FullName;
            member.EnglishName = model.EnglishName;
            member.JobTitle = model.JobTitle;
            member.Department = model.Department;
            member.Specialty = model.Specialty;
            member.Bio = model.Bio;
            member.Email = model.Email;
            member.CategoryID = model.CategoryID;

            if (model.ImageFile != null)
            {
                string extension = Path.GetExtension(
                    model.ImageFile.FileName).ToLowerInvariant();
                member.ImagePath = await SaveFileAsync(
                    model.ImageFile, "images", extension);
            }

            if (model.CVFile != null)
            {
                member.CVPath = await SaveFileAsync(
                    model.CVFile, "cvs", ".pdf");
            }

            await _context.SaveChangesAsync();

            if (model.ImageFile != null)
                DeleteUploadedFile(oldImage, "images");

            if (model.CVFile != null)
                DeleteUploadedFile(oldCV, "cvs");

            return RedirectToAction("Members",
                new { id = member.CategoryID });
        }

        // حذف عضو وملفاته
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.StaffMembers
                .FirstOrDefaultAsync(m => m.MemberID == id);

            if (member == null)
                return NotFound();

            int categoryId = member.CategoryID;

            string? imagePath = member.ImagePath;
            string? cvPath = member.CVPath;

            _context.StaffMembers.Remove(member);
            await _context.SaveChangesAsync();

            DeleteUploadedFile(imagePath, "images");
            DeleteUploadedFile(cvPath, "cvs");

            return RedirectToAction("Members",
                new { id = categoryId });
        }
    }
}