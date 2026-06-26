using Microsoft.AspNetCore.Mvc;
using bookstore.Models;
using bookstore.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace bookstore.Controllers
{
    public class HomeController : Controller
    {
        private readonly myContext _context;
        private readonly IWebHostEnvironment _env;

        public HomeController(myContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ================= INDEX / HOME =================
        public IActionResult Index()
        {
            ViewData["category"] = _context.tbl_category?.ToList() ?? new List<Category>();
            ViewData["product"] = _context.tbl_product?.ToList() ?? new List<Product>();
            return View();
        }

        // ================= SHOP =================
        public IActionResult Shop(string search)
        {
            ViewData["category"] = _context.tbl_category?.ToList() ?? new List<Category>();
            var products = _context.tbl_product?.ToList() ?? new List<Product>();

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p =>
                    (p.product_name != null && p.product_name.ToLower().Contains(search.ToLower())) ||
                    (p.product_description != null && p.product_description.ToLower().Contains(search.ToLower()))
                ).ToList();
                ViewBag.SearchTerm = search;
            }

            return View(products);
        }

        // ================= PRODUCT DETAIL =================
        public IActionResult ProductDetail(int id)
        {
            var product = _context.tbl_product?.Include(p => p.Category).FirstOrDefault(p => p.product_id == id);
            if (product == null)
            {
                return RedirectToAction("Shop");
            }
            return View(product);
        }

        // ================= READ BOOK ONLINE =================
        public IActionResult ReadBook(int id)
        {
            var product = _context.tbl_product.Find(id);
            if (product == null || string.IsNullOrEmpty(product.product_pdf))
            {
                return NotFound();
            }

            string pdfPath = Path.Combine(_env.WebRootPath, "book_pdfs", product.product_pdf);
            if (!System.IO.File.Exists(pdfPath))
            {
                return NotFound();
            }

            return PhysicalFile(pdfPath, "application/pdf");
        }

        // ================= ADD TO CART =================
        public IActionResult AddToCart(int id)
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Customer");
            }

            int cid = int.Parse(customerId);
            var existing = _context.tbl_cart?.FirstOrDefault(c => c.customer_id == cid && c.product_id == id);

            if (existing != null)
            {
                existing.quantity = existing.quantity + 1;
                _context.tbl_cart.Update(existing);
            }
            else
            {
                Cart cart = new Cart
                {
                    customer_id = cid,
                    product_id = id,
                    quantity = 1,
                    added_date = DateTime.Now
                };
                _context.tbl_cart.Add(cart);
            }

            _context.SaveChanges();
            TempData["Success"] = "Book added to cart!";
            return RedirectToAction("Cart");
        }

        // ================= VIEW CART =================
        public IActionResult Cart()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Customer");
            }

            int id = int.Parse(customerId);
            var cartItems = _context.tbl_cart?
                .Include(c => c.Product)
                .Where(c => c.customer_id == id)
                .ToList() ?? new List<Cart>();

            return View(cartItems);
        }

        // ================= REMOVE FROM CART =================
        public IActionResult RemoveFromCart(int id)
        {
            var cartItem = _context.tbl_cart?.Find(id);
            if (cartItem != null)
            {
                _context.tbl_cart.Remove(cartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Cart");
        }

        // ================= UPDATE CART QUANTITY =================
        [HttpPost]
        public IActionResult UpdateCart(int id, int quantity)
        {
            var cartItem = _context.tbl_cart?.Find(id);
            if (cartItem != null && quantity > 0)
            {
                cartItem.quantity = quantity;
                _context.tbl_cart.Update(cartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Cart");
        }

        // ================= CHECKOUT =================
        public IActionResult Checkout()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Customer");
            }

            int id = int.Parse(customerId);
            var cartItems = _context.tbl_cart?
                .Include(c => c.Product)
                .Where(c => c.customer_id == id)
                .ToList() ?? new List<Cart>();

            if (!cartItems.Any())
            {
                return RedirectToAction("Cart");
            }

            return View(cartItems);
        }

        // ================= PLACE ORDER =================
        [HttpPost]
        public IActionResult PlaceOrder(string shipping_address, string payment_method)
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Login", "Customer");
            }

            int cid = int.Parse(customerId);
            var cartItems = _context.tbl_cart?
                .Include(c => c.Product)
                .Where(c => c.customer_id == cid)
                .ToList() ?? new List<Cart>();

            if (!cartItems.Any())
            {
                return RedirectToAction("Cart");
            }

            decimal totalAmount = 0;
            foreach (var item in cartItems)
            {
                if (item.Product != null)
                {
                    totalAmount = totalAmount + (item.quantity * item.Product.product_price);
                }
            }

            Order order = new Order
            {
                customer_id = cid,
                order_date = DateTime.Now,
                total_amount = totalAmount,
                order_status = "Pending",
                payment_method = payment_method,
                shipping_address = shipping_address
            };
            _context.tbl_orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cartItems)
            {
                if (item.Product != null)
                {
                    OrderDetail detail = new OrderDetail
                    {
                        order_id = order.order_id,
                        product_id = item.product_id,
                        quantity = item.quantity,
                        price = item.Product.product_price
                    };
                    _context.tbl_order_details.Add(detail);
                }
            }

            _context.tbl_cart.RemoveRange(cartItems);
            _context.SaveChanges();

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("OrderConfirmation", new { id = order.order_id });
        }

        // ================= ORDER CONFIRMATION =================
        public IActionResult OrderConfirmation(int id)
        {
            var order = _context.tbl_orders?.Find(id);
            ViewBag.Order = order;
            return View();
        }

        // ================= SHOP BY CATEGORY =================
        public IActionResult ShopByCategory(int id)
        {
            ViewData["category"] = _context.tbl_category?.ToList() ?? new List<Category>();
            var products = _context.tbl_product?.Where(p => p.cat_id == id).ToList() ?? new List<Product>();
            ViewBag.CategoryName = _context.tbl_category?.Find(id)?.category_name ?? "Unknown";
            return View("Shop", products);
        }

        // ================= AI BOOK ASSISTANT PAGE =================
        public IActionResult AIAssistant()
        {
            return View();
        }

        // ================= AI BOOK ASSISTANT API =================
        [HttpPost]
        public IActionResult AIBookAssistant([FromBody] AIRequest request)
        {
            string query = request?.Query?.ToLower() ?? "";
            string response = "";

            if (string.IsNullOrEmpty(query))
            {
                response = "👋 Hi! I'm your AI Book Assistant. Ask me for book recommendations!";
            }
            else if (query.Contains("mystery") || query.Contains("detective"))
            {
                response = "🔍 Mystery Books: 'The Hound of the Baskervilles', 'Gone Girl', 'The Girl with the Dragon Tattoo'";
            }
            else if (query.Contains("programming") || query.Contains("coding"))
            {
                response = "💻 Programming Books: 'Clean Code', 'Python Crash Course', 'The Pragmatic Programmer'";
            }
            else if (query.Contains("romance") || query.Contains("love"))
            {
                response = "❤️ Romance Books: 'Pride and Prejudice', 'The Notebook', 'Outlander'";
            }
            else if (query.Contains("fantasy") || query.Contains("magic"))
            {
                response = "✨ Fantasy Books: 'Harry Potter', 'The Hobbit', 'Mistborn'";
            }
            else
            {
                response = "📚 Try asking for: Mystery, Programming, Romance, or Fantasy books!";
            }

            return Json(new { response = response });
        }

        // ================= RANDOM BOOK GENERATOR =================
        [HttpGet]
        public IActionResult GetRandomBook()
        {
            var books = _context.tbl_product?.Include(p => p.Category).ToList() ?? new List<Product>();

            if (books.Any())
            {
                Random rnd = new Random();
                var book = books[rnd.Next(books.Count)];

                return Json(new
                {
                    id = book.product_id,
                    title = book.product_name ?? "Unknown",
                    price = book.product_price.ToString("0.00"),
                    description = book.product_description ?? "No description available.",
                    image = !string.IsNullOrEmpty(book.product_image) ? "/product_images/" + book.product_image : "/images/no-image.jpg",
                    category = book.Category?.category_name ?? "General"
                });
            }

            return Json(new { error = "No books found in our store!" });
        }

        // ================= QR SCANNER PAGE =================
        public IActionResult QRScanner()
        {
            return View();
        }
    }

    // ================= AI REQUEST MODEL =================
    public class AIRequest
    {
        public string? Query { get; set; }
    }
}