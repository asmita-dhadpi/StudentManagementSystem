using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AcademicYearController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcademicYearController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var years = _context.AcademicYears.ToList();
            return View(years);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AcademicYear model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.AcademicYears.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
