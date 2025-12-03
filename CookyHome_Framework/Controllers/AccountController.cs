using System.Linq;
using System.Web.Mvc;
using CookyHome_Framework.Models;

namespace CookyHome_Framework.Controllers
{
    public class AccountController : Controller
    {
        private CookyHomeDBContext db = new CookyHomeDBContext();

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                var check = db.Users.FirstOrDefault(s => s.Username == user.Username);
                if (check == null)
                {
                    db.Users.Add(user);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Đăng ký thành công! Hãy đăng nhập.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = "Email này đã được sử dụng!";
                    return View();
                }
            }
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["Username"] = user.Username;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Sai email hoặc mật khẩu!";
                return View();
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}