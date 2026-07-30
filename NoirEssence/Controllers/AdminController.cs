using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoirEssence.Data;
using NoirEssence.Filters;

namespace NoirEssence.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            var role = HttpContext
                .Session
                .GetString("Role");

            if (role != "Admin")
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            ViewBag.TotalProducts =
                _context.Products.Count();

            ViewBag.TotalOrders =
                _context.Orders.Count();

            ViewBag.TotalCustomers =
                _context.Users.Count();

            ViewBag.TotalRevenue =
                _context.Orders.Sum(o => o.TotalAmount);

            return View();
        }
        public IActionResult Analytics()
        {
            return View();
        }
        public IActionResult Customers()
        {
            var customers = _context.Users.ToList();

            return View(customers);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Index",
                "Home"
            );
        }

    }
}