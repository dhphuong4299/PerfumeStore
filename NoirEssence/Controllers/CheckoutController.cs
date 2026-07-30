using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoirEssence.Data;
using NoirEssence.Models;

namespace NoirEssence.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly AppDbContext _context;

        public CheckoutController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cartItems = _context.CartItems
                .Include(c => c.Product)
                .ToList();

            ViewBag.CartItems = cartItems;

            ViewBag.Total = cartItems
                .Sum(x => x.Price * x.Quantity);

            ViewBag.Count = cartItems
                .Sum(x => x.Quantity);

            return View(new Order());
        }

        [HttpPost]
        public IActionResult PlaceOrder(
            string customerName,
            string phone,
            string address)
        {
            var cart = _context.CartItems
                .Include(c => c.Product)
                .ToList();

            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            var total = cart.Sum(x => x.Price * x.Quantity);

            var order = new Order
            {
                CustomerName = customerName,
                Phone = phone,
                Address = address,
                TotalAmount = total,
                Status = "Chờ xác nhận",
                CreatedAt = DateTime.Now,
                UserId = HttpContext.Session.GetInt32("UserId") ?? 0
            };

            _context.Orders.Add(order);

            _context.SaveChanges();

            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };

                _context.OrderDetails.Add(detail);
            }

            _context.CartItems.RemoveRange(cart);

            _context.SaveChanges();

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}