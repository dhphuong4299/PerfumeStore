using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoirEssence.Data;
using NoirEssence.Models;

namespace NoirEssence.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // HIỂN THỊ GIỎ HÀNG
        public IActionResult Index()
        {
            var cartItems = _context.CartItems
                .Include(c => c.Product)
                .ToList();

            return View(cartItems);
        }

        // THÊM VÀO GIỎ
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return NotFound();
            }

            var cartItem = _context.CartItems
                .FirstOrDefault(c => c.ProductId == id);

            if (cartItem == null)
            {
                // lấy cart đầu tiên
                var cart = _context.Carts.FirstOrDefault();

                if (cart == null)
                {
                    cart = new Carts();

                    _context.Carts.Add(cart);

                    _context.SaveChanges();
                }
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = 1,
                    Price = product.Price
                };

                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity++;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public JsonResult AddToCartAjax(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                return Json(new { success = false });
            }

            var cartItem = _context.CartItems
                .FirstOrDefault(c => c.ProductId == id);

            if (cartItem == null)
            {
                var cart = _context.Carts.FirstOrDefault();

                if (cart == null)
                {
                    cart = new Carts();

                    _context.Carts.Add(cart);

                    _context.SaveChanges();
                }

                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = 1,
                    Price = product.Price
                };

                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity++;
            }

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Đã thêm vào giỏ hàng"
            });
        }
        public IActionResult GetCartCount()
        {
            var count = _context.CartItems
                .Sum(c => c.Quantity);

            return Content(count.ToString());
        }
        // TĂNG SỐ LƯỢNG

        public IActionResult Increase(int id)
        {
            var item = _context.CartItems
                .FirstOrDefault(c => c.Id == id);

            if (item != null)
            {
                item.Quantity++;

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // GIẢM SỐ LƯỢNG

        public IActionResult Decrease(int id)
        {
            var item = _context.CartItems
                .FirstOrDefault(c => c.Id == id);

            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // XOÁ KHỎI GIỎ
        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.Find(id);

            if (item != null)
            {
                _context.CartItems.Remove(item);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        
    }
}