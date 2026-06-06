using InventoryManagementSystem_v1.Services;
using InventoryManagementSystem_v1.Models;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class AccountController : Controller
    {
        AccountService accountService = new AccountService();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = accountService.Login(username, password);
            if (user != null)
            {
                Session["User"] = user.Username;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string username)
        {
            var user = accountService.GetUserByUsername(username);
            if (user == null)
            {
                ViewBag.Error = "Username not found";
                return View();
            }

            string token = accountService.GenerateResetToken(user);
            ViewBag.Message = "Use this link to reset your password:";
            ViewBag.Link = Url.Action("ResetPassword", "Account", new { token = token }, Request.Url.Scheme);
            return View();
        }

        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            var user = accountService.GetUserByToken(token);
            if (user == null)
            {
                ViewBag.Error = "Invalid or expired token";
                return View("ForgotPassword");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string token, string newPassword)
        {
            bool success = accountService.ResetPassword(token, newPassword);
            if (!success)
            {
                ViewBag.Error = "Invalid or expired token";
                return View("ForgotPassword");
            }

            return RedirectToAction("Login");
        }
    }
}
