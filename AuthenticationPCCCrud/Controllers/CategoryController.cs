using AuthenticationPCCCrud.Data;
using AuthenticationPCCCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuthenticationPCCCrud.Filters;

namespace AuthenticationPCCCrud.Controllers
{
    [SessionAuthorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search)
        {
           

            var searchParameter =
                string.IsNullOrWhiteSpace(search)
                    ? null
                    : search;

            var categories = await _context.Categories
                .FromSqlInterpolated(
                    $"EXEC sp_Category_Search @Search={searchParameter}")
                .AsNoTracking()
                .ToListAsync();

            ViewBag.Search = search;

            return View(categories);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            

            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CategoryId == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpGet]
        [SessionRoleAuthorize("Admin", "CategoryManager")]
        public IActionResult Create()
        {
            

            return View();
        }

        [HttpPost]
        [SessionRoleAuthorize("Admin", "CategoryManager")]

        public async Task<IActionResult> Create(Category category)
        {
            

            // Check validation
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors)
                    .Select(x => x.ErrorMessage)
                    .ToList();

                ViewBag.Errors = errors;

                return View(category);
            }

            // Check duplicate category
            bool exists = await _context.Categories
                .AnyAsync(x => x.CategoryName == category.CategoryName);

            if (exists)
            {
                ModelState.AddModelError(
                    "CategoryName",
                    "Category already exists.");

                return View(category);
            }

            // Set date
            category.CreatedDate = DateTime.Now;

            // Insert
            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            // Audit
            AddAudit(
                "Create",
                "Category",
                $"Category {category.CategoryName} created");

            TempData["Success"] = "Category added successfully!";

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        [SessionRoleAuthorize("Admin", "CategoryManager")]
        public async Task<IActionResult> Edit(int id)
        {
           
            var category =
                await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [SessionRoleAuthorize("Admin")]

        public async Task<IActionResult> Edit(
            int id,
            Category category)
        {
            if (id != category.CategoryId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(category);

            var existing =
                await _context.Categories.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.CategoryName =
                category.CategoryName;

            existing.Description =
                category.Description;

            existing.Status =
                category.Status;

            await _context.SaveChangesAsync();

            AddAudit(
                "Update",
                "Category",
                $"Category {category.CategoryName} updated");

            TempData["Success"] = "Category updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SessionRoleAuthorize("Admin", "CategoryManager")]
        public async Task<IActionResult> Delete(int id)
        {
            

            var category =
                await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [SessionRoleAuthorize("Admin", "CategoryManager")]

        public async Task<IActionResult> DeleteConfirmed(int id)
        {
           

            var category =
                await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            if (_context.Courses.Any(x =>
                x.CategoryId == id) ||
                _context.Products.Any(x =>
                x.CategoryId == id))
            {
                TempData["Error"] =
                    "Category cannot be deleted because it is mapped to Course/Product.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            AddAudit(
                "Delete",
                "Category",
                $"Category {category.CategoryName} deleted");
            TempData["Success"] = "Category deleted successfully!";

            return RedirectToAction(nameof(Index));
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