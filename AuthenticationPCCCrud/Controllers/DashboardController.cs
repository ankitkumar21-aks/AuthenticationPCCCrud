
using AuthenticationPCCCrud.Data;
using AuthenticationPCCCrud.Filters;
using AuthenticationPCCCrud.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationPCCCrud.Controllers
{
    [SessionAuthorize]  
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var dashboard = new DashboardView
            {
                CourseCount = _context.Courses.Count(),

                CategoryCount = _context.Categories.Count(),

                ProductCount = _context.Products.Count(),

                UserCount = _context.Users.Count()
            };

            return View(dashboard);
        }
    }
}