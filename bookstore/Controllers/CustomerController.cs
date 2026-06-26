using Microsoft.AspNetCore.Mvc;
using bookstore.Models;
using bookstore.Data;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace bookstore.Controllers
{
    public class CustomerController : Controller
    {
        private readonly myContext _context;

        public CustomerController(myContext context)
        {
            _context = context;
        }

        // ================= INDEX / HOME =================
        public IActionResult Index()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (!string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Dashboard");
            }
            return RedirectToAction("Login");
        }

        // ================= LOGIN =================
        public IActionResult Login()
        {
            // Agar already logged in hai to dashboard pe bhejo
            var customerId = HttpContext.Session.GetString("customer_session");
            if (!string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string customer_email, string customer_password)
        {
            var customer = _context.tbl_customer.FirstOrDefault(c =>
                c.customer_email == customer_email && c.customer_password == customer_password);

            if (customer != null)
            {
                HttpContext.Session.SetString("customer_session", customer.customer_id.ToString() ?? "");
                HttpContext.Session.SetString("customer_name", customer.customer_name ?? "");
                HttpContext.Session.SetString("customer_email", customer.customer_email ?? "");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Message = "Invalid Email or Password!";
            return View();
        }

        // ================= SIGNUP =================
        public IActionResult SignUp()
        {
            // Agar already logged in hai to dashboard pe bhejo
            var customerId = HttpContext.Session.GetString("customer_session");
            if (!string.IsNullOrEmpty(customerId))
            {
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(Customer customer)
        {
            var existing = _context.tbl_customer.FirstOrDefault(c => c.customer_email == customer.customer_email);
            if (existing != null)
            {
                ViewBag.Error = "Email already registered! Please login.";
                return View();
            }

            // Add new customer
            _context.tbl_customer.Add(customer);
            _context.SaveChanges();

            // Auto login after signup
            HttpContext.Session.SetString("customer_session", customer.customer_id.ToString() ?? "");
            HttpContext.Session.SetString("customer_name", customer.customer_name ?? "");
            HttpContext.Session.SetString("customer_email", customer.customer_email ?? "");

            return RedirectToAction("Index", "Home");
        }

        // ================= LOGOUT =================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ================= DASHBOARD =================
        public IActionResult Dashboard()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login");

            int id = int.Parse(customerId);

            ViewBag.Orders = _context.tbl_orders.Where(o => o.customer_id == id).Count();
            ViewBag.TotalSpent = _context.tbl_orders.Where(o => o.customer_id == id).Sum(o => (decimal?)o.total_amount) ?? 0;
            ViewBag.CartItems = _context.tbl_cart.Where(c => c.customer_id == id).Count();
            ViewBag.CustomerName = HttpContext.Session.GetString("customer_name") ?? "User";

            return View();
        }

        // ================= PROFILE =================
        public IActionResult Profile()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login");

            int id = int.Parse(customerId);
            var customer = _context.tbl_customer.Find(id);
            return View(customer);
        }

        [HttpPost]
        public IActionResult Profile(Customer customer)
        {
            _context.tbl_customer.Update(customer);
            _context.SaveChanges();

            // Update session name if changed
            HttpContext.Session.SetString("customer_name", customer.customer_name ?? "");
            ViewBag.Message = "Profile updated successfully!";
            return View(customer);
        }

        // ================= ORDERS =================
        public IActionResult Orders()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login");

            int id = int.Parse(customerId);
            var orders = _context.tbl_orders
                .Where(o => o.customer_id == id)
                .OrderByDescending(o => o.order_date)
                .ToList();
            return View(orders);
        }

        // ================= ORDER DETAILS =================
        public IActionResult OrderDetails(int id)
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login");

            var orderDetails = _context.tbl_order_details
                .Include(od => od.Product)
                .Where(od => od.order_id == id)
                .ToList();
            ViewBag.Order = _context.tbl_orders.Find(id);
            return View(orderDetails);
        }

        // ================= CART =================
        public IActionResult Cart()
        {
            var customerId = HttpContext.Session.GetString("customer_session");
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login");

            int id = int.Parse(customerId);
            var cartItems = _context.tbl_cart
                .Include(c => c.Product)
                .Where(c => c.customer_id == id)
                .ToList();
            return View(cartItems);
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
            var existing = _context.tbl_cart.FirstOrDefault(c => c.customer_id == cid && c.product_id == id);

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
            return RedirectToAction("Cart");
        }

        // ================= REMOVE FROM CART =================
        public IActionResult RemoveFromCart(int id)
        {
            var cartItem = _context.tbl_cart.Find(id);
            if (cartItem != null)
            {
                _context.tbl_cart.Remove(cartItem);
                _context.SaveChanges();
            }
            return RedirectToAction("Cart");
        }
    }
}