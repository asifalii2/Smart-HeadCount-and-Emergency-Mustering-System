using FypProject.Database;
using FypProject.Repositories.IRepository;
using FypProject.Repositories.Repository;
using Microsoft.AspNetCore.Mvc;

namespace FypProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserSetup _userSetup;

        public AccountController(ProjectContext projectContext)
        {
            this._userSetup = new UserSetup(projectContext);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            var adminList = _userSetup.GetAdmins(null).list;
            if (adminList.Any())
            {
                var userRow = adminList.Where(m => m.email == email && m.password == m.password &&
                m.status==true).FirstOrDefault();

                if (userRow!=null)
                {
                    return RedirectToAction("Dashboard", "SHEMS");
                }
            }

            return RedirectToAction("Login", "Account");
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Login");
        }
    }
}
