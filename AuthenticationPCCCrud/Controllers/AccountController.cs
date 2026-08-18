using AuthenticationPCCCrud.Data;
using AuthenticationPCCCrud.Models;
using AuthenticationPCCCrud.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationPCCCrud.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }


        [HttpGet]
        public IActionResult Login()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }


        [HttpPost]

        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // Check username and password
            var user = _context.Users.FirstOrDefault(x =>
        x.UserName == model.UserName &&
        x.IsActive);


            // Invalid login
            if (user == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid username or password."
                );

                return View(model);
            }


            // Store session
            HttpContext.Session.SetInt32(
                "UserId",
                user.UserId
            );

            HttpContext.Session.SetString(
                "UserName",
                user.UserName
            );

            HttpContext.Session.SetString(
             "RoleName",
            user.RoleName
              );


            // Audit Login
            _context.AuditLogs.Add(new AuditLog
            {
                UserName = user.UserName,
                Action = "Login",
                Module = "Account",
                Description = "User logged in",
                CreatedDate = DateTime.Now
            });

            _context.SaveChanges();


            // Dashboard
            return RedirectToAction(
                "Index",
                "Dashboard"
            );
        }



        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]

        public IActionResult Register(User user)
        {
            // Automatically assign values
            user.RoleName = "User";
            user.IsActive = true;
            user.CreatedDate = DateTime.Now;




            if (!ModelState.IsValid)
            {
                return View(user);
            }


            // Check username already exists
            var existingUser = _context.Users
                .FirstOrDefault(x =>
                    x.UserName == user.UserName);


            if (existingUser != null)
            {
                ModelState.AddModelError(
                    "UserName",
                    "Username already exists."
                );

                return View(user);
            }
            // Hash password BEFORE saving to database
            user.Password = _passwordHasher.HashPassword(
                user,
                user.Password
            );


            // Add user
            _context.Users.Add(user);

            _context.SaveChanges();


            // Audit Registration
            _context.AuditLogs.Add(new AuditLog
            {
                UserName = user.UserName,
                Action = "Create",
                Module = "User",
                Description = "New user registered",
                CreatedDate = DateTime.Now
            });

            _context.SaveChanges();


            // Success message
            TempData["Success"] =
                "Registration successful. Please login.";


            // Go to Login
            return RedirectToAction(
                "Login",
                "Account"
            );
        }


        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [HttpPost]

        public IActionResult Logout()
        {
            var userName = HttpContext.Session.GetString("UserName");

            // Add logout audit log
            if (!string.IsNullOrEmpty(userName))
            {
                _context.AuditLogs.Add(new AuditLog
                {
                    UserName = userName,
                    Action = "Logout",
                    Module = "Account",
                    Description = "User logged out",
                    CreatedDate = DateTime.Now
                });

                _context.SaveChanges();
            }

            // Clear all session data
            HttpContext.Session.Clear();

            // Go to Login page
            return RedirectToAction("Login", "Account");
        }


    }
}