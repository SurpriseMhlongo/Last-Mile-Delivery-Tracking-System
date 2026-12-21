using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using LastMileTrackingSystem.Models.Context;
using LastMileTrackingSystem.Models.Entities;
using System.Linq;

namespace LastMileTrackingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public IActionResult Login(string role, string identifier, string password, string returnUrl = null)
        {
            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(identifier))
            {
                ViewData["ErrorMessage"] = "Please select your role and enter your email/phone";
                return View();
            }

            if (role == "Customer")
            {
                var customer = _context.Customers.FirstOrDefault(c => c.Email == identifier);
                if (customer != null && customer.PasswordHash == password)
                {
                    HttpContext.Session.SetString("UserId", customer.CustomerId.ToString());
                    HttpContext.Session.SetString("UserEmail", customer.Email ?? "");
                    HttpContext.Session.SetString("UserRole", "Customer");
                    HttpContext.Session.SetString("UserName", $"{customer.FirstName ?? ""} {customer.LastName ?? ""}".Trim());

                    if (!string.IsNullOrEmpty(returnUrl))
                        return Redirect(returnUrl);
                    return RedirectToAction("Index", "Home");
                }
            }
            else if (role == "Merchant")
            {
                var merchant = _context.Merchants.FirstOrDefault(m => m.Email == identifier);
                if (merchant != null && merchant.PasswordHash == password)
                {
                    HttpContext.Session.SetString("UserId", merchant.MerchantId.ToString());
                    HttpContext.Session.SetString("UserEmail", merchant.Email ?? "");
                    HttpContext.Session.SetString("UserRole", "Merchant");
                    HttpContext.Session.SetString("UserName", merchant.BusinessName ?? "");

                    if (!string.IsNullOrEmpty(returnUrl))
                        return Redirect(returnUrl);
                    return RedirectToAction("Index", "Merchant");
                }
            }
            else if (role == "Courier")
            {
                var courier = _context.Couriers.FirstOrDefault(c => c.Phone == identifier);
                if (courier != null && courier.PasswordHash == password)
                {
                    HttpContext.Session.SetString("UserId", courier.CourierId.ToString());
                    HttpContext.Session.SetString("UserEmail", courier.Phone ?? "");
                    HttpContext.Session.SetString("UserRole", "Courier");
                    HttpContext.Session.SetString("UserName", $"{courier.FirstName ?? ""} {courier.LastName ?? ""}".Trim());

                    if (!string.IsNullOrEmpty(returnUrl))
                        return Redirect(returnUrl);
                    return RedirectToAction("Index", "Courier");
                }
            }

            ViewData["ErrorMessage"] = $"Invalid {(role == "Courier" ? "phone number" : "email")} or password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Profile()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login");

            ViewBag.UserRole = role;
            ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string role, string firstName, string lastName, string email, string phone,
            string password, string confirmPassword, string businessName = null,
            string deliveryStreet = null, string deliverySuburb = null, string deliveryCity = null, string deliveryPostalCode = null)
        {
            if (password != confirmPassword)
            {
                ViewData["ErrorMessage"] = "Passwords do not match";
                return View();
            }

            if (role == "Customer")
            {
                if (_context.Customers.Any(c => c.Email == email))
                {
                    ViewData["ErrorMessage"] = "Email already registered";
                    return View();
                }

                var customer = new Customer
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Phone = phone,
                    PasswordHash = password,
                    DeliveryStreet = deliveryStreet,
                    DeliverySurburb = deliverySuburb,
                    DeliveryCity = deliveryCity,
                    DeliveryPostalCode = deliveryPostalCode
                };

                _context.Customers.Add(customer);
                _context.SaveChanges();

                ViewData["SuccessMessage"] = "Customer account created! Please sign in.";
                return View();
            }
            else if (role == "Merchant")
            {
                if (_context.Merchants.Any(m => m.Email == email))
                {
                    ViewData["ErrorMessage"] = "Email already registered";
                    return View();
                }

                var merchant = new Merchant
                {
                    BusinessName = businessName ?? firstName + " " + lastName,
                    Email = email,
                    Phone = phone,
                    PasswordHash = password
                };

                _context.Merchants.Add(merchant);
                _context.SaveChanges();

                ViewData["SuccessMessage"] = "Merchant account created! Please sign in.";
                return View();
            }
            else if (role == "Courier")
            {
                if (_context.Couriers.Any(c => c.Phone == phone))
                {
                    ViewData["ErrorMessage"] = "Phone number already registered";
                    return View();
                }

                var courier = new Courier
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Phone = phone,
                    PasswordHash = password,
                    IsOnDuty = false
                };

                _context.Couriers.Add(courier);
                _context.SaveChanges();

                ViewData["SuccessMessage"] = "Courier account created! Please sign in.";
                return View();
            }

            ViewData["ErrorMessage"] = "Invalid role selected";
            return View();
        }

        [HttpGet]
        public IActionResult KeepAlive()
        {
            HttpContext.Session.SetString("LastActive", DateTime.Now.ToString());
            return Ok();
        }
    }
}