using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers
{
	public class StudentProjectsController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly IWebHostEnvironment _environment;

		public StudentProjectsController(
			ApplicationDbContext context,
			IWebHostEnvironment environment)
		{
			_context = context;
			_environment = environment;
		}

		// عرض المشاريع للزوار والمدير
		public async Task<IActionResult> Index()
		{
			var projectsQuery = _context.StudentProjects.AsQueryable();

			// الزوار يشاهدون المشاريع المنشورة فقط
			if (!User.IsInRole("Admin"))
			{
				projectsQuery = projectsQuery.Where(p => p.IsActive);
			}

			var projects = await projectsQuery
				.OrderByDescending(p => p.CreatedAt)
				.ToListAsync();

			return View(projects);
		}

        // صفحة إضافة مشروع
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        public IActionResult Create()
		{
			return View();
		}

		// حفظ مشروع جديد
		[HttpPost]
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(
			StudentProject project,
			IFormFile? imageFile)
		{
			if (!ModelState.IsValid)
			{
				return View(project);
			}

			if (imageFile != null && imageFile.Length > 0)
			{
				var imagePath = await SaveImage(imageFile);

				if (imagePath == null)
				{
					ModelState.AddModelError(
						"ImagePath",
						"نوع الصورة غير مدعوم أو حجمها أكبر من 5 ميجابايت.");

					return View(project);
				}

				project.ImagePath = imagePath;
			}

			project.CreatedAt = DateTime.Now;

			_context.StudentProjects.Add(project);

			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

        // صفحة تعديل مشروع
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
		{
			var project = await _context.StudentProjects
				.FindAsync(id);

			if (project == null)
			{
				return NotFound();
			}

			return View(project);
		}

		// حفظ التعديلات
		[HttpPost]
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(
			int id,
			StudentProject input,
			IFormFile? imageFile)
		{
			var project = await _context.StudentProjects
				.FindAsync(id);

			if (project == null)
			{
				return NotFound();
			}

			if (!ModelState.IsValid)
			{
				input.ProjectID = id;
				input.ImagePath = project.ImagePath;
				return View(input);
			}

			project.ProjectName = input.ProjectName;
			project.Description = input.Description;
			project.StudentNames = input.StudentNames;
			project.ProjectUrl = input.ProjectUrl;
			project.IsActive = input.IsActive;

			if (imageFile != null && imageFile.Length > 0)
			{
				var newImagePath = await SaveImage(imageFile);

				if (newImagePath == null)
				{
					ModelState.AddModelError(
						"ImagePath",
						"نوع الصورة غير مدعوم أو حجمها أكبر من 5 ميجابايت.");

					input.ProjectID = id;
					input.ImagePath = project.ImagePath;
					return View(input);
				}

				DeleteImage(project.ImagePath);
				project.ImagePath = newImagePath;
			}

			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

		// حذف مشروع
		[HttpPost]
        [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Admin")]
        [ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(int id)
		{
			var project = await _context.StudentProjects
				.FindAsync(id);

			if (project == null)
			{
				return NotFound();
			}

			DeleteImage(project.ImagePath);

			_context.StudentProjects.Remove(project);

			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

		// حفظ صورة المشروع
		private async Task<string?> SaveImage(IFormFile imageFile)
		{
			string[] allowedExtensions =
			{
				".jpg", ".jpeg", ".png", ".webp"
			};

			var extension = Path.GetExtension(imageFile.FileName)
				.ToLowerInvariant();

			if (!allowedExtensions.Contains(extension) ||
				imageFile.Length > 5 * 1024 * 1024)
			{
				return null;
			}

			var uploadsFolder = Path.Combine(
				_environment.WebRootPath,
				"uploads",
				"projects"
			);

			Directory.CreateDirectory(uploadsFolder);

			var fileName = Guid.NewGuid().ToString()
				+ extension;

			var filePath = Path.Combine(
				uploadsFolder,
				fileName
			);

			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await imageFile.CopyToAsync(stream);
			}

			return "/uploads/projects/" + fileName;
		}

		// حذف صورة المشروع من مجلد الصور
		private void DeleteImage(string? imagePath)
		{
			if (string.IsNullOrWhiteSpace(imagePath))
			{
				return;
			}

			var fileName = Path.GetFileName(imagePath);

			if (string.IsNullOrWhiteSpace(fileName))
			{
				return;
			}

			var uploadsFolder = Path.Combine(
				_environment.WebRootPath,
				"uploads",
				"projects"
			);

			var filePath = Path.Combine(
				uploadsFolder,
				fileName
			);

			if (System.IO.File.Exists(filePath))
			{
				System.IO.File.Delete(filePath);
			}
		}
	}
}