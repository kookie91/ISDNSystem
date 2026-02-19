using Microsoft.AspNetCore.Mvc;
using ISDNSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace ISDNSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> TestDatabase()
        {
            try
            {
                // Try to count users
                var userCount = await _context.Users.CountAsync();
                var productCount = await _context.Products.CountAsync();

                ViewBag.Message = $"Database connected successfully! Users: {userCount}, Products: {productCount}";
                ViewBag.Success = true;
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Database connection failed: {ex.Message}";
                ViewBag.Success = false;
            }

            return Content(ViewBag.Message);
        }
    }
}