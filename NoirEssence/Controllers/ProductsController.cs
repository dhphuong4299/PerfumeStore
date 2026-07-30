using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NoirEssence.Data;
using NoirEssence.Models;
using System.Linq;
using NoirEssence.Filters;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace NoirEssence.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }


        // 1. Danh sách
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
                search = search.Trim();

                products = products.Where(p =>
                    p.Name.Contains(search) ||
                    p.Brand.Contains(search));
            }

            // FILTER BRAND

            if (!string.IsNullOrEmpty(brand))
            {
                products = products.Where(p => p.Brand == brand);
            }

            // SORT

            switch (sort)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
            }
            // PAGINATION
            int pageSize = 8;

            int totalProducts = products.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            ViewBag.CurrentPage = page;

            products = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            // LOAD BRAND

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

        //2. Tạo (GET)
        [AdminAuthorize]
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // 3. Tạo (POST)
        [HttpPost]
        [AdminAuthorize]
        public IActionResult Create(Product product, IFormFile ImageFile)
        {
            if (ImageFile != null)
            {
                string fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads",
                    fileName
                );

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                product.ImageUrl =
                    "/uploads/" + fileName;
            }

            _context.Products.Add(product);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // 4. Sửa (GET)
        [AdminAuthorize]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);

            return View(product);
        }

        // 5. Sửa (POST)
        [HttpPost]
        [AdminAuthorize]
        public IActionResult Edit(Product product, IFormFile ImageFile)
        {
            var existingProduct =
                _context.Products.Find(product.Id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            existingProduct.Name = product.Name;
            existingProduct.Brand = product.Brand;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.Description = product.Description;
            existingProduct.CategoryId = product.CategoryId;

            if (ImageFile != null)
            {
                string fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads",
                    fileName
                );

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                existingProduct.ImageUrl =
                    "/uploads/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // 6. Xoá
        [HttpPost]
        [AdminAuthorize]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        // 7. Chi tiết sản phẩm
        public IActionResult Detail(int id)
        {
            var product = _context.Products
        .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.RelatedProducts = _context.Products
                .Where(p => p.Brand == product.Brand
                && p.Id != product.Id)
                .Take(4)
                .ToList();
            ViewBag.Reviews = _context.Reviews
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

            return View(product);
        }
        [HttpPost]
        public IActionResult AddReview(
            int productId,
            string comment,
            int rating)
        {
            var username = HttpContext
                .Session
                .GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var review = new Review
            {
                ProductId = productId,

                Username = username,

                Comment = comment,

                Rating = rating
            };

            _context.Reviews.Add(review);

            _context.SaveChanges();

            return RedirectToAction(
                "Detail",
                new { id = productId });
        }
    }
}