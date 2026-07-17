using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using INFASS_ACT_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace INFASS_ACT_1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegisterPost()
        {
            // Read posted form values directly (no model, no DB)
            var form = Request.Form;
            var name = form["Name"].ToString();
            var address = form["Address"].ToString();
            var gender = form["Gender"].ToString();
            var ageStr = form["Age"].ToString();
            var username = form["Username"].ToString();
            var password = form["Password"].ToString();

            // Basic server-side validation
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(gender) ||
                string.IsNullOrWhiteSpace(ageStr) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                TempData["Error"] = "Please fill all required fields.";
                return RedirectToAction("Register");
            }

            if (!int.TryParse(ageStr, out var age) || age < 1)
            {
                TempData["Error"] = "Please enter a valid age.";
                return RedirectToAction("Register");
            }

            // Hash the password in-memory (do NOT persist or log)
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password),
                salt,
                iterations: 100_000,
                HashAlgorithmName.SHA256,
                32);

            // Intentionally do not save credentials anywhere.
            // If you need to inspect for debugging, use a secure channel and never log raw password/hash.

            TempData["Message"] = "Registration received. Credentials were not saved.";
            return RedirectToAction("Login");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
