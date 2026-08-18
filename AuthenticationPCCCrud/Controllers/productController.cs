
using AuthenticationPCCCrud.Data;
using AuthenticationPCCCrud.Filters;
using AuthenticationPCCCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationPCCCrud.Controllers
{
    [SessionAuthorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
         string? search,
          int? categoryId,
          bool? status)
        {

            var products = await _context.Products
             .FromSqlInterpolated(
            $"EXEC sp_Product_Search @Search={search}, @CategoryId={categoryId}, @Status={status}"
            )
              .AsNoTracking()
               .ToListAsync();

            // Load categories
            var categories = await _context.Categories
          .AsNoTracking()
               .ToListAsync();

            foreach (var product in products)
            {
                product.Category = categories
                    .FirstOrDefault(c => c.CategoryId == product.CategoryId);
            }

            // Category dropdown
            ViewBag.Categories = new SelectList(
                categories,
                "CategoryId",
                "CategoryName",
                categoryId);

            ViewBag.Search = search;
            ViewBag.Status = status;

            return View(products);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
       

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }
        [HttpGet]
        [SessionRoleAuthorize("Admin", "ProductManager")]
        public IActionResult Create()
        {
            
            LoadCategories();

            return View();
        }

        [HttpPost]
        [SessionRoleAuthorize("Admin", "ProductManager")]

        public async Task<IActionResult> Create(Product product)
        {
            

            if (!ModelState.IsValid)
            {
                LoadCategories(product.CategoryId);
                return View(product);
            }

            bool exists = await _context.Products
                .AnyAsync(x => x.ProductCode == product.ProductCode);

            if (exists)
            {
                ModelState.AddModelError(
                    "ProductCode",
                    "Product code already exists.");

                LoadCategories(product.CategoryId);

                return View(product);
            }

            product.CreatedDate = DateTime.Now;

            _context.Products.Add(product);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return Content(ex.InnerException?.Message ?? ex.Message);
            }

            AddAudit(
                "Create",
                "Product",
                $"Product {product.ProductName} created");
            TempData["Success"] = "Product added successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SessionRoleAuthorize("Admin", "ProductManager")]
        public async Task<IActionResult> Edit(int id)
        {
          
            var product =
                await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            LoadCategories();

            return View(product);
        }

        [HttpPost]
        [SessionRoleAuthorize("Admin", "ProductManager")]
        public async Task<IActionResult> Edit(
            int id,
            Product product)
        {
           

            if (id != product.ProductId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(product);
            }

            var existing =
                await _context.Products.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.ProductCode =
                product.ProductCode;

            existing.ProductName =
                product.ProductName;

            existing.Description =
                product.Description;

            existing.CategoryId =
                product.CategoryId;

            existing.Status =
                product.Status;

            await _context.SaveChangesAsync();

            AddAudit(
                "Update",
                "Product",
                $"Product {product.ProductName} updated");

            TempData["Success"] = "Product updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [SessionRoleAuthorize("Admin", "ProductManager")]
        public async Task<IActionResult> Delete(int id)
        {
            var product =
                await _context.Products
                    .Include(x => x.Category)
                    .FirstOrDefaultAsync(x =>
                        x.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [SessionRoleAuthorize("Admin", "ProductManager")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            
            var product =
                await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();
            TempData["Success"] = "Product deleted successfully.";

            AddAudit(
                "Delete",
                "Product",
                $"Product {product.ProductName} deleted");
            TempData["Success"] = "Product deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        private void LoadCategories(int? selectedCategoryId = null)
        {
            ViewBag.Categories = new SelectList(
                _context.Categories.ToList(),
                "CategoryId",
                "CategoryName",
                selectedCategoryId
            );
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