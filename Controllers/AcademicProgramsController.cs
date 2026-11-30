using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlBattanaUniversity.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AcademicProgramsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcademicProgramsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض جميع البرامج
        public async Task<IActionResult> Index()
        {
            var programs = await _context.AcademicPrograms
                .OrderBy(p => p.ProgramID)
                .ToListAsync();

            return View(programs);
        }

        // صفحة إضافة برنامج
        public IActionResult Create()
        {
            return View();
        }

        // حفظ البرنامج الجديد
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AcademicProgram program)
        {
            if (!ModelState.IsValid)
                return View(program);

            program.CreatedAt = DateTime.Now;

            _context.AcademicPrograms.Add(program);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // صفحة تعديل البرنامج
        public async Task<IActionResult> Edit(int id)
        {
            var program = await _context.AcademicPrograms
                .FindAsync(id);

            if (program == null)
                return NotFound();

            return View(program);
        }

        // حفظ التعديلات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, AcademicProgram program)
        {
            if (id != program.ProgramID)
                return NotFound();

            if (!ModelState.IsValid)
                return View(program);

            _context.AcademicPrograms.Update(program);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // حذف البرنامج
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var program = await _context.AcademicPrograms
                .FindAsync(id);

            if (program == null)
                return NotFound();

            _context.AcademicPrograms.Remove(program);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}