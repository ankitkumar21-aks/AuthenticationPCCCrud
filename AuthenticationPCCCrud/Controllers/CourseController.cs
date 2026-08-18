
using AuthenticationPCCCrud.Data;
using AuthenticationPCCCrud.Filters;
using AuthenticationPCCCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationPCCCrud.Controllers
{
    [SessionAuthorize]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("RoleName") == "Admin";
        }

        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
              bool? status)
        {
           

          
            // Get courses from stored procedure
            var courses = await _context.Courses
                .FromSqlInterpolated(
                    $"EXEC sp_Course_Search @Search={search}, @CategoryId={categoryId}, @Status={status}")
                .AsNoTracking()
                .ToListAsync();

            // Get categories
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            // Attach Category object to every Course
            foreach (var course in courses)
            {
                course.Category = categories
                    .FirstOrDefault(c => c.CategoryId == course.CategoryId);
            }

            // Category dropdown
            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "CategoryName",
                categoryId
            );

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(courses);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            

            var course = await _context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CourseId == id);

            if (course == null)
                return NotFound();

            return View(course);
        }
        [HttpGet]
        [SessionRoleAuthorize("Admin", "CourseManager")]
        public IActionResult Create()
        {
            
            LoadCategories();

            return View();
        }

        [HttpPost]
        [SessionRoleAuthorize("Admin", "CourseManager")]

        public async Task<IActionResult> Create(Course course)
        {
           

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(course);
            }

            if (_context.Courses.Any(x =>
                x.CourseCode == course.CourseCode))
            {
                ModelState.AddModelError(
                    "CourseCode",
                    "Course code already exists.");

                LoadCategories();

                return View(course);
            }

            course.CreatedDate = DateTime.Now;

            _context.Courses.Add(course);

            await _context.SaveChangesAsync();

            AddAudit(
                "Create",
                "Course",
                $"Course {course.CourseName} created");

            TempData["Success"] = "Course added successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SessionRoleAuthorize("Admin", "CourseManager")]
        public async Task<IActionResult> Edit(int id)
        {

            

            var course =
                await _context.Courses.FindAsync(id);
           

            if (course == null)
                return NotFound();

            LoadCategories();

            return View(course);
        }

        [HttpPost]
        [SessionRoleAuthorize("Admin", "CourseManager")]

        public async Task<IActionResult> Edit(
            int id,
            Course course)
        {
           

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(course);
            }

            var existing =
                await _context.Courses.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.CourseCode =
                course.CourseCode;

            existing.CourseName =
                course.CourseName;

            existing.Description =
                course.Description;

            existing.CategoryId =
                course.CategoryId;

            existing.Status =
                course.Status;

            await _context.SaveChangesAsync();

            AddAudit(
                "Update",
                "Course",
                $"Course {course.CourseName} updated");

            TempData["Success"] = "Course updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SessionRoleAuthorize("Admin", "CourseManager")]
        public async Task<IActionResult> Delete(int id)
        {
        

            var course =
                await _context.Courses
                    .Include(x => x.Category)
                    .FirstOrDefaultAsync(x =>
                        x.CourseId == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [SessionRoleAuthorize("Admin", "CourseManager")]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
           

            var course =
                await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course deleted successfully.";

            AddAudit(
                "Delete",
                "Course",
                $"Course {course.CourseName} deleted");

            TempData["Success"] = "Course deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        private void LoadCategories()
        {
            ViewBag.CategoryId =
                new SelectList(
                    _context.Categories
                        .Where(x => x.Status)
                        .ToList(),
                    "CategoryId",
                    "CategoryName");
        }

        private void AddAudit(
            string action,
            string module,
            string description)
        {
            var userName =
                HttpContext.Session.GetString("UserName");

            _context.AuditLogs.Add(new AuditLog
            {
                UserName = userName,
                Action = action,
                Module = module,
                Description = description,
                CreatedDate = DateTime.Now
            });

            _context.SaveChanges();
        }
        
    }
}