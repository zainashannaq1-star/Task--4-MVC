using Microsoft.AspNetCore.Mvc;

namespace Task__4__MVC.Controllers
{
    public class AccountController : Controller
    {
        // عرض صفحة Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //  استقبال بيانات Register
        [HttpPost]
        public IActionResult Register(IFormCollection form)
        {
            string name = form["name"];
            string email = form["email"];
            string password = form["password"];
            string confirmPassword = form["confirmPassword"];

            // تحقق من الباسورد
            if (password != confirmPassword)
            {
                ViewBag.Error = "كلمة المرور غير متطابقة";
                return View();
            }

            // تخزين البيانات مؤقتاً
            TempData["Email"] = email;
            TempData["Password"] = password;

            // الانتقال لصفحة Login
            return RedirectToAction("Login");
        }

        //  عرض صفحة Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //  استقبال بيانات Login
        [HttpPost]
        public IActionResult Login(IFormCollection form)
        {
            string email = form["email"];
            string password = form["password"];

            // استرجاع البيانات
            string savedEmail = TempData["Email"] as string;
            string savedPassword = TempData["Password"] as string;

           
            if (email == savedEmail && password == savedPassword)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "الإيميل أو كلمة المرور غير صحيحة";
                return View();
            }
        }





    }
}
