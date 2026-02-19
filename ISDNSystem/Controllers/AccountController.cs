using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ISDNSystem.Data;
using ISDNSystem.Models;

namespace ISDNSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET: Account/Login
        // =========================
        public IActionResult Login()
        {
            return View();
        }

        // =========================
        // POST: Account/Login
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter email and password";
                return View();
            }

            // Check user in database (matches your User.cs properties)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == username && u.PasswordHash == password);

            if (user != null)
            {
                // ✅ Login successful → set session
                HttpContext.Session.SetString("UserID", user.UserID.ToString());
                HttpContext.Session.SetString("UserName", user.Name ?? "");
                HttpContext.Session.SetString("UserRole", user.Role ?? "");

                return RedirectToAction("Index", "Home");
            }

            // Login failed
            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // =========================
        // GET: Account/Logout
        // =========================
        public IActionResult Logout()
        {
            // Clear all session data
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // =========================
        // GET: Account/Register
        // =========================
        public IActionResult Register()
        {
            return View();
        }
        // =========================
        // POST: Account/Register
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string name, string email, string password, string role = "Customer")
        {
            // Check if fields are empty
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please fill in all required fields";
                return View();
            }

            // Check if email already exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (existingUser != null)
            {
                ViewBag.Error = "Email is already registered";
                return View();
            }

            // Create new user
            var user = new User
            {
                Name = name,
                Email = email,
                PasswordHash = password, // ⚠️ plain text for now, hash in production
                Role = role,
                Status = "Active",
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Redirect to login after registration
            return RedirectToAction("Login");
        }


    }
}
