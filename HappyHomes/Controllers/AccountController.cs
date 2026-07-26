using System.Linq;
using System.Web.Mvc;
using HappyHomes.Data.Entities;
using HappyHomes.Data.Repository.Interfaces;
using HappyHomes.Data.Repository;

namespace HappyHomes.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository userRepository;

        public AccountController()
        {
            userRepository = new UserRepository();
        }

        // GET
        [HttpGet]
        public ActionResult Login()
        {
            return View(new User());
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // ✅ Get user from repository
            var user = userRepository
                        .GetAll()
                        .FirstOrDefault(x =>
                            x.Username == model.Username &&
                            x.PasswordHash == model.PasswordHash &&
                            x.IsActive);

            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["Username"] = user.Username;
                Session["Role"] = user.Role;

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password";
            return View(model);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}