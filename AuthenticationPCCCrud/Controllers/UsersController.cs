using AuthenticationPCCCrud.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationPCCCrud.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // User List
        public async Task<IActionResult> Index()
        {
            // Only Admin can see users
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return RedirectToAction("Index", "Dashboard");
            }

            var users = await _context.Users
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            return View(users);
        }
    }
}