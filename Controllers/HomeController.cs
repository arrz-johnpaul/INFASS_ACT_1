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

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Login() => View();

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        ////old nga register
        //[HttpPost]
        //public IActionResult Register(string Name,string Email,string Gender,int Age,string Username,string Password)
        //{
        //    // Instantiate 
        //    User user = new User();

        //    // Store the values sa gi himo nga object
        //    user.Name = Name;
        //    user.Email = Email;
        //    user.Gender = Gender;
        //    user.Age = Age;
        //    user.Username = Username;
        //    user.Password = Password;

        //    // tawgon ang katung query chuchu sa model
        //    string query = user._sql(user.Name,user.Email,user.Gender,user.Age.ToString(),user.Username,user.Password);

        //    // pasa balik ang data sa jquery
        //    return Json(new
        //    {
        //        name = user.Name,
        //        email = user.Email,
        //        gender = user.Gender,
        //        age = user.Age,
        //        username = user.Username,
        //        password = user.Password,
        //        sql = query
        //    });
        //}

        //Register
        [HttpPost]
        public IActionResult Register(string name, string email, string gender, string age, string username, string password)
        {

            User userQuery = new User();

            string[] userColumns = { "Name", "Email", "Gender", "Age", "Username", "Password" };

            string[] userValues = { name, email, gender, age, username, password };

            string sqlQuery = userQuery._insert(userColumns, userValues, "Users");

            return Content(sqlQuery);
        }

        //Update
        [HttpPost]
        public IActionResult Update(string name, string email, string gender, string age, string username, string password)
        {
            User userQuery = new User();

            string[] userColumns = { "Name", "Email", "Gender", "Age", "Username", "Password" };

            string[] updatedValues = { name, email, gender, age, username, password };

            string sqlQuery = userQuery._update(userColumns, updatedValues, "Users", "Username", username);

            return Json(new { sql = sqlQuery });
        }

        [HttpPost]
        public IActionResult Delete(string username)
        {
            User userQuery = new User();

            string sqlQuery = userQuery._delete("Users", "Username", username);

            return Json(new { sql = sqlQuery });
        }

        [HttpGet]
        public IActionResult View(string tableName)
        {
            tableName = "Users";


            User userQuery = new User();
            string sqlQuery = userQuery._view(tableName);
            return Json(new { sql = sqlQuery });
        }
    }
}
