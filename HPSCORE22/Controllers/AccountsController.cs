using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QCMS.Models;
using QCMS.Repositories;
using QCMS.Services;
using System.Security.Claims;

namespace QCMS.Controllers
{
    public class AccountsController : Controller
    {
        private readonly UserRepository _userRepository;

        public AccountsController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // =========================
        // LOGIN VIEW
        // =========================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // =========================
        // LOGIN POST
        // =========================

        [HttpPost]
        public async Task<IActionResult> Login(
               string Username,
               string Password,
               string StaffID,
               string HRISPassword,
               bool StayLoggedIn = false)
        {
            var user = _userRepository.GetUserInfo(Username, Password);

            if (user == null)
            {
                TempData["LoginError"] = "Invalid system credentials.";
                return RedirectToAction("Login", "Account");
            }

            if (user.SOFT_ON == "N")
            {
                TempData["LoginError"] = user.INFO_WELCOME_MSG;
                return RedirectToAction("Login", "Account");
            }

            HttpContext.Session.SetString("USERID", user.USERID ?? "");
            HttpContext.Session.SetString("USERNAME", user.USERNAME ?? "");
            HttpContext.Session.SetInt32("ZoneID", user.ZoneID);
            HttpContext.Session.SetInt32("CompanyID", user.CompanyID);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.USERNAME ?? ""),
            new Claim("USERID", user.USERID ?? ""),
            new Claim("WHID", user.DUSR_WHID ?? "")
        };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = StayLoggedIn,
                    ExpiresUtc = DateTime.UtcNow.AddMinutes(30)
                });

            return RedirectToAction("Index", "Home");
        }


        // =========================
        // LOGOUT
        // =========================
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        // =========================
        // ACCESS DENIED
        // =========================
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Denied()
        {
            return View();
        }
    }
}
