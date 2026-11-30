
using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers
{
	public class GalleryController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly IWebHostEnvironment _environment;

		public GalleryController(
			ApplicationDbContext context,
			IWebHostEnvironment environment)
		{
			_context = context;
			_environment = environment;
		}

		// عرض الصور للزوار
		[AllowAnonymous]
		public async Task<IActionResult> Index()
		{
			var images = await _context.GalleryImages
				.OrderByDescending(x => x.CreatedAt)
				.ToListAsync();

			return View(images);
		}

        // صفحة إضافة صورة
        
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpGet]
		public IActionResult Create()
		{
			return View();
		}

        // حفظ صورة جديدة
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(
			GalleryImage model,
			IFormFile? imageFile)
		{
			ModelState.Remove(nameof(model.ImagePath));

			if (!ModelState.IsValid)
				return View(model);

			if (imageFile == null || imageFile.Length == 0)
			{
				ModelState.AddModelError(
					"imageFile",
					"يرجى اختيار صورة للرفع");

				return View(model);
			}

			var imagePath = await SaveImageAsync(imageFile);

			if (imagePath == null)
				return View(model);

			model.ImagePath = imagePath;
			model.CreatedAt = DateTime.Now;

			_context.GalleryImages.Add(model);
			await _context.SaveChangesAsync();

			TempData["Success"] = "تمت إضافة الصورة بنجاح";

			return RedirectToAction(nameof(Index));
		}

        // صفحة تعديل الصورة
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpGet]
		public async Task<IActionResult> Edit(int id)
		{
			var image = await _context.GalleryImages
				.FindAsync(id);

			if (image == null)
				return NotFound();

			return View(image);
		}

        // حفظ التعديلات
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(
			int id,
			GalleryImage model,
			IFormFile? imageFile)
		{
			var existingImage = await _context.GalleryImages
				.FindAsync(id);

			if (existingImage == null)
				return NotFound();

			ModelState.Remove(nameof(model.ImagePath));

			if (!ModelState.IsValid)
				return View(model);

			string? newImagePath = null;

			if (imageFile != null && imageFile.Length > 0)
			{
				newImagePath = await SaveImageAsync(imageFile);

				if (newImagePath == null)
					return View(model);
			}

			existingImage.ImageTitle = model.ImageTitle;
			existingImage.Description = model.Description;
			existingImage.IsActive = model.IsActive;

			if (newImagePath != null)
			{
				var oldImagePath = existingImage.ImagePath;

				existingImage.ImagePath = newImagePath;

				await _context.SaveChangesAsync();

				DeleteImage(oldImagePath);
			}
			else
			{
				await _context.SaveChangesAsync();
			}

			TempData["Success"] = "تم تعديل الصورة بنجاح";

			return RedirectToAction(nameof(Index));
		}

        // حذف الصورة
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var image = await _context.GalleryImages
				.FindAsync(id);

			if (image == null)
				return NotFound();

			var imagePath = image.ImagePath;

			_context.GalleryImages.Remove(image);

			await _context.SaveChangesAsync();

			DeleteImage(imagePath);

			TempData["Success"] = "تم حذف الصورة بنجاح";

			return RedirectToAction(nameof(Index));
		}

		// حفظ الصور داخل مجلد المعرض
		private async Task<string?> SaveImageAsync(IFormFile imageFile)
		{
			var allowedExtensions = new[]
			{
				".jpg", ".jpeg", ".png", ".webp"
			};

			var extension = Path.GetExtension(
				imageFile.FileName).ToLowerInvariant();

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
				"gallery");

			Directory.CreateDirectory(folder);

			var fileName = Guid.NewGuid().ToString()
				+ extension;

			var filePath = Path.Combine(folder, fileName);

			using (var stream = new FileStream(
				filePath, FileMode.Create))
			{
				await imageFile.CopyToAsync(stream);
			}

			return "/uploads/gallery/" + fileName;
		}

		// حذف الصورة من المجلد
		private void DeleteImage(string? imagePath)
		{
			if (string.IsNullOrWhiteSpace(imagePath))
				return;

			var fileName = Path.GetFileName(imagePath);

			var filePath = Path.Combine(
				_environment.WebRootPath,
				"uploads",
				"gallery",
				fileName);

			if (System.IO.File.Exists(filePath))
			{
				System.IO.File.Delete(filePath);
			}
		}
	}
}
