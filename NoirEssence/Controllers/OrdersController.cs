using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoirEssence.Data;
using NoirEssence.Filters;

namespace NoirEssence.Controllers
{
    [AdminAuthorize]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var orders = _context.Orders
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }
        public IActionResult Confirm(int id)
        {
            var order = _context.Orders
                .FirstOrDefault(o => o.Id == id);

            if (order != null)
            {
                order.Status = "Đã xác nhận";

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Detail(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(d => d.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}