using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoirEssence.Data;
using NoirEssence.Models;
using System.Diagnostics;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace NoirEssence.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(
            string search,
            string brand,
            string sort,
            int page = 1)
        {
            var products = _context.Products.AsQueryable();

            // SEARCH

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p =>
                    p.Name.Contains(search) ||
                    p.Brand.Contains(search));
            }

            // BRAND

            if (!string.IsNullOrWhiteSpace(brand))
            {
                products = products.Where(p =>
                    p.Brand == brand);
            }

            // SORT

            if (sort == "price_asc")
            {
                products = products.OrderBy(p => p.Price);
            }
            else if (sort == "price_desc")
            {
                products = products.OrderByDescending(p => p.Price);
            }
            // PAGINATION

            int pageSize = 8;

            int totalProducts = products.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            ViewBag.CurrentPage = page;

            products = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            // BRANDS

            ViewBag.Brands = _context.Products
                .Select(p => p.Brand)
                .Distinct()
                .ToList();

            // CART
            ViewBag.CartCount = _context.CartItems
                .Sum(c => c.Quantity);
            ViewBag.MiniCart = _context.CartItems
                .Include(c => c.Product)
                .ToList();
            ViewBag.CartTotal = _context.CartItems
                .Sum(x => x.Price * x.Quantity);

            return View(products.ToList());
        }
    }
}
