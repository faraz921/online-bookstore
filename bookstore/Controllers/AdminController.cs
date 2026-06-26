using Microsoft.AspNetCore.Mvc;
using bookstore.Models;
using bookstore.Data;
using Microsoft.EntityFrameworkCore;

namespace bookstore.Controllers
{
    public class AdminController : Controller
    {
        private myContext _context;
        private IWebHostEnvironment _env;

        public AdminController(myContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ================= LOGIN =================
        public IActionResult Index()
        {
            string admin_session = HttpContext.Session.GetString("admin_session");

            if (admin_session != null)
            {
                ViewBag.TotalCustomers = _context.tbl_customer.Count();
                ViewBag.TotalProducts = _context.tbl_product.Count();
                ViewBag.PendingOrders = _context.tbl_orders.Count(o => o.order_status == "Pending");
                ViewBag.TotalRevenue = _context.tbl_orders.Sum(o => (decimal?)o.total_amount) ?? 0;

                ViewBag.RecentOrders = _context.tbl_orders
                    .Include(o => o.Customer)
                    .OrderByDescending(o => o.order_date)
                    .Take(10)
                    .ToList();

                ViewBag.RecentCustomers = _context.tbl_customer
                    .OrderByDescending(c => c.customer_id)
                    .Take(10)
                    .ToList();

                return View();
            }

            return RedirectToAction("login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string adminEmail, string adminPassword)
        {
            var row = _context.tbl_admin.FirstOrDefault(a => a.admin_email == adminEmail);

            if (row != null && row.admin_password == adminPassword)
            {
                HttpContext.Session.SetString("admin_session", row.admin_id.ToString());
                return RedirectToAction("index");
            }

            ViewBag.message = "Incorrect Username or Password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("admin_session");
            return RedirectToAction("login");
        }

        // ================= PROFILE =================
        public IActionResult Profile()
        {
            var adminId = HttpContext.Session.GetString("admin_session");
            if (string.IsNullOrEmpty(adminId))
                return RedirectToAction("Login");

            int id = int.Parse(adminId);
            return View(_context.tbl_admin.Where(a => a.admin_id == id).ToList());
        }

        [HttpPost]
        public IActionResult Profile(Admin admin)
        {
            admin.admin_id = int.Parse(HttpContext.Session.GetString("admin_session"));

            _context.tbl_admin.Update(admin);
            _context.SaveChanges();

            return RedirectToAction("Profile");
        }

        [HttpPost]
        public IActionResult ChangeProfileImage(IFormFile admin_image, Admin admin)
        {
            var adminId = HttpContext.Session.GetString("admin_session");

            if (string.IsNullOrEmpty(adminId) || admin_image == null)
                return RedirectToAction("Profile");

            string ext = Path.GetExtension(admin_image.FileName).ToLower();
            string[] allowedExt = { ".jpg", ".jpeg", ".png" };

            if (!allowedExt.Contains(ext))
            {
                ViewBag.error = "Only JPG, JPEG, PNG images are allowed!";
                return View("Profile", _context.tbl_admin.Where(a => a.admin_id == int.Parse(adminId)).ToList());
            }

            string fileName = Guid.NewGuid().ToString() + ext;
            string path = Path.Combine(_env.WebRootPath, "admin_image", fileName);

            using (FileStream fs = new FileStream(path, FileMode.Create))
            {
                admin_image.CopyTo(fs);
            }

            admin.admin_id = int.Parse(adminId);
            admin.admin_image = fileName;

            _context.tbl_admin.Update(admin);
            _context.SaveChanges();

            return RedirectToAction("Profile");
        }

        // ================= CUSTOMER =================
        public IActionResult fetchCustomer()
        {
            return View(_context.tbl_customer.ToList());
        }

        public IActionResult customerDetails(int id)
        {
            return View(_context.tbl_customer.FirstOrDefault(c => c.customer_id == id));
        }

        public IActionResult updateCustomer(int id)
        {
            return View(_context.tbl_customer.Find(id));
        }

        [HttpPost]
        public IActionResult updateCustomer(Customer customer, IFormFile customer_image)
        {
            if (customer_image != null && customer_image.Length > 0)
            {
                string ext = Path.GetExtension(customer_image.FileName).ToLower();
                string[] allowedExt = { ".jpg", ".jpeg", ".png" };

                if (!allowedExt.Contains(ext))
                {
                    ViewBag.error = "Only JPG, JPEG, PNG images are allowed!";
                    return View(customer);
                }

                string fileName = Guid.NewGuid().ToString() + ext;
                string ImagePath = Path.Combine(_env.WebRootPath, "customer_images", fileName);

                using (FileStream fs = new FileStream(ImagePath, FileMode.Create))
                {
                    customer_image.CopyTo(fs);
                }

                customer.customer_image = fileName;
            }

            _context.tbl_customer.Update(customer);
            _context.SaveChanges();

            return RedirectToAction("fetchCustomer");
        }

        public IActionResult deletePermission(int id)
        {
            return View(_context.tbl_customer.FirstOrDefault(c => c.customer_id == id));
        }

        public IActionResult deleteCustomer(int id)
        {
            var customer = _context.tbl_customer.Find(id);
            if (customer != null)
            {
                _context.tbl_customer.Remove(customer);
                _context.SaveChanges();
            }
            return RedirectToAction("fetchCustomer");
        }

        // ================= CATEGORY =================
        public IActionResult fetchCategory()
        {
            return View(_context.tbl_category.ToList());
        }

        public IActionResult addCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult addCategory(Category cat, IFormFile category_image)
        {
            if (category_image != null && category_image.Length > 0)
            {
                string ext = Path.GetExtension(category_image.FileName).ToLower();
                string[] allowedExt = { ".jpg", ".jpeg", ".png" };

                if (allowedExt.Contains(ext))
                {
                    string fileName = Guid.NewGuid().ToString() + ext;
                    string path = Path.Combine(_env.WebRootPath, "category_images", fileName);

                    using (FileStream fs = new FileStream(path, FileMode.Create))
                    {
                        category_image.CopyTo(fs);
                    }
                    cat.category_image = fileName;
                }
            }

            _context.tbl_category.Add(cat);
            _context.SaveChanges();
            return RedirectToAction("fetchCategory");
        }

        public IActionResult updateCategory(int id)
        {
            return View(_context.tbl_category.Find(id));
        }

        [HttpPost]
        public IActionResult updateCategory(Category cat, IFormFile category_image)
        {
            var existing = _context.tbl_category.Find(cat.category_id);
            if (existing != null)
            {
                existing.category_name = cat.category_name;

                if (category_image != null && category_image.Length > 0)
                {
                    string ext = Path.GetExtension(category_image.FileName).ToLower();
                    string[] allowedExt = { ".jpg", ".jpeg", ".png" };

                    if (allowedExt.Contains(ext))
                    {
                        string fileName = Guid.NewGuid().ToString() + ext;
                        string path = Path.Combine(_env.WebRootPath, "category_images", fileName);

                        using (FileStream fs = new FileStream(path, FileMode.Create))
                        {
                            category_image.CopyTo(fs);
                        }
                        existing.category_image = fileName;
                    }
                }

                _context.SaveChanges();
            }
            return RedirectToAction("fetchCategory");
        }

        public IActionResult deletePermissionCategory(int id)
        {
            return View(_context.tbl_category.FirstOrDefault(c => c.category_id == id));
        }

        public IActionResult deleteCategory(int id)
        {
            var category = _context.tbl_category.Find(id);
            if (category != null)
            {
                _context.tbl_category.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction("fetchCategory");
        }

        // ================= PRODUCT =================
        public IActionResult fetchProduct()
        {
            return View(_context.tbl_product.ToList());
        }

        public IActionResult addProduct()
        {
            ViewData["category"] = _context.tbl_category.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult addProduct(Product product, IFormFile product_image, IFormFile product_pdf)
        {
            if (product_image == null || product_image.Length == 0)
            {
                ViewBag.error = "Image is required!";
                ViewData["category"] = _context.tbl_category.ToList();
                return View();
            }

            // Save Image
            string imgExt = Path.GetExtension(product_image.FileName).ToLower();
            string[] allowedImgExt = { ".jpg", ".jpeg", ".png" };

            if (!allowedImgExt.Contains(imgExt))
            {
                TempData["error"] = "Only JPG, JPEG, PNG allowed!";
                return RedirectToAction("addProduct");
            }

            string imgFileName = Guid.NewGuid().ToString() + imgExt;
            string imgPath = Path.Combine(_env.WebRootPath, "product_images", imgFileName);

            using (FileStream fs = new FileStream(imgPath, FileMode.Create))
            {
                product_image.CopyTo(fs);
            }
            product.product_image = imgFileName;

            // Save PDF
            if (product_pdf != null && product_pdf.Length > 0)
            {
                string pdfExt = Path.GetExtension(product_pdf.FileName).ToLower();
                if (pdfExt == ".pdf")
                {
                    string pdfFileName = Guid.NewGuid().ToString() + pdfExt;
                    string pdfPath = Path.Combine(_env.WebRootPath, "book_pdfs", pdfFileName);

                    using (FileStream fs = new FileStream(pdfPath, FileMode.Create))
                    {
                        product_pdf.CopyTo(fs);
                    }
                    product.product_pdf = pdfFileName;
                }
            }

            if (product.product_id == 0)
            {
                _context.tbl_product.Add(product);
                _context.SaveChanges();
            }

            return RedirectToAction("fetchProduct");
        }

        public IActionResult productDetails(int id)
        {
            return View(_context.tbl_product.Include(p => p.Category).FirstOrDefault(p => p.product_id == id));
        }

        public IActionResult deletePermissionProduct(int id)
        {
            return View(_context.tbl_product.FirstOrDefault(p => p.product_id == id));
        }

        public IActionResult deleteProduct(int id)
        {
            var product = _context.tbl_product.Find(id);
            if (product != null)
            {
                _context.tbl_product.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("fetchProduct");
        }

        public IActionResult updateProduct(int id)
        {
            ViewData["category"] = _context.tbl_category.ToList();
            var product = _context.tbl_product.Find(id);
            if (product == null)
                return RedirectToAction("fetchProduct");
            ViewBag.selectedCategoryId = product.cat_id;
            return View(product);
        }

        [HttpPost]
        public IActionResult updateProduct(Product product, IFormFile product_image, IFormFile product_pdf)
        {
            var dbProduct = _context.tbl_product.Find(product.product_id);
            if (dbProduct == null)
                return RedirectToAction("fetchProduct");

            dbProduct.product_name = product.product_name;
            dbProduct.product_price = product.product_price;
            dbProduct.product_description = product.product_description;
            dbProduct.cat_id = product.cat_id;

            // Update Image
            if (product_image != null && product_image.Length > 0)
            {
                string ext = Path.GetExtension(product_image.FileName).ToLower();
                string[] allowedExt = { ".jpg", ".jpeg", ".png" };
                if (allowedExt.Contains(ext))
                {
                    string fileName = Guid.NewGuid().ToString() + ext;
                    string path = Path.Combine(_env.WebRootPath, "product_images", fileName);
                    using (FileStream fs = new FileStream(path, FileMode.Create))
                    {
                        product_image.CopyTo(fs);
                    }
                    dbProduct.product_image = fileName;
                }
            }

            // Update PDF
            if (product_pdf != null && product_pdf.Length > 0)
            {
                string pdfExt = Path.GetExtension(product_pdf.FileName).ToLower();
                if (pdfExt == ".pdf")
                {
                    string pdfFileName = Guid.NewGuid().ToString() + pdfExt;
                    string pdfPath = Path.Combine(_env.WebRootPath, "book_pdfs", pdfFileName);
                    using (FileStream fs = new FileStream(pdfPath, FileMode.Create))
                    {
                        product_pdf.CopyTo(fs);
                    }
                    dbProduct.product_pdf = pdfFileName;
                }
            }

            _context.SaveChanges();
            return RedirectToAction("fetchProduct");
        }

        [HttpPost]
        public IActionResult ChangeProductImage(IFormFile product_image, Product product)
        {
            var dbProduct = _context.tbl_product.Find(product.product_id);
            if (dbProduct == null)
                return RedirectToAction("fetchProduct");

            if (product_image != null && product_image.Length > 0)
            {
                string ext = Path.GetExtension(product_image.FileName).ToLower();
                string[] allowedExt = { ".jpg", ".jpeg", ".png" };

                if (!allowedExt.Contains(ext))
                {
                    ViewBag.error = "Invalid image format!";
                    return View("updateProduct", dbProduct);
                }

                string fileName = Guid.NewGuid().ToString() + ext;
                string path = Path.Combine(_env.WebRootPath, "product_images", fileName);

                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    product_image.CopyTo(fs);
                }

                dbProduct.product_image = fileName;
                _context.SaveChanges();
            }

            return RedirectToAction("fetchProduct");
        }

        // ================= ORDERS MANAGEMENT =================
        public IActionResult Orders()
        {
            var orders = _context.tbl_orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.order_date)
                .ToList();
            return View(orders);
        }

        public IActionResult OrderDetails(int id)
        {
            var order = _context.tbl_orders.Include(o => o.Customer).FirstOrDefault(o => o.order_id == id);
            var orderDetails = _context.tbl_order_details.Include(od => od.Product).Where(od => od.order_id == id).ToList();
            ViewBag.OrderDetails = orderDetails;
            return View(order);
        }

        [HttpPost]
        public IActionResult UpdateOrderStatus(int orderId, string status)
        {
            var order = _context.tbl_orders.Find(orderId);
            if (order != null)
            {
                order.order_status = status;
                _context.SaveChanges();
                TempData["Success"] = "Order status updated successfully!";
            }
            return RedirectToAction("Orders");
        }

        public IActionResult SalesReport()
        {
            ViewBag.TotalOrders = _context.tbl_orders.Count();
            ViewBag.TotalRevenue = _context.tbl_orders.Sum(o => (decimal?)o.total_amount) ?? 0;
            ViewBag.PendingOrders = _context.tbl_orders.Count(o => o.order_status == "Pending");
            ViewBag.CompletedOrders = _context.tbl_orders.Count(o => o.order_status == "Delivered");

            var recentOrders = _context.tbl_orders.Include(o => o.Customer).OrderByDescending(o => o.order_date).Take(10).ToList();
            return View(recentOrders);
        }
    }
}