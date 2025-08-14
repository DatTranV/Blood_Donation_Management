using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BloodDonationSystem.Services.DatTV;
using System.Threading.Tasks;

namespace BloodDonationSystem.MVCWebApp.DatTV.Controllers
{
    public class AccountController : Controller
    {
        private readonly IServiceProviders _serviceProviders;

        public AccountController(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string userName, string password)
        {
            var userAccount = await _serviceProviders.SystemUserAccountService.GetUserAccount(userName, password);

            if (userAccount != null)
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, userName),
            new Claim(ClaimTypes.Role, userAccount.RoleId.ToString())
        };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                Response.Cookies.Append("UserName", userAccount.UserName);

                return RedirectToAction("Index", "BloodSeekersDatTvs");
            }
            else
            {
                TempData["Message"] = "Login fail, please check your account";
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Forbidden()
        {
            return View();
        }

    }
}
