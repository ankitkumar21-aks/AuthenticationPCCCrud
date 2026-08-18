using AuthenticationPCCCrud.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationPCCCrud.Controllers
{
    public class AuditController : Controller 
    {
        private readonly ApplicationDbContext _context;

        public AuditController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Audit Logs List
        public async Task<IActionResult> Index()
        {
            // Only Admin can access Audit Logs
            if (HttpContext.Session.GetString("RoleName") != "Admin")
            {
                return RedirectToAction("Index", "Dashboard");
            }

            var auditLogs = await _context.AuditLogs
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            return View(auditLogs);
        }
    }
}
