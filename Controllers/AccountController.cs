using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;
using Velmora.Data.Context;
using Velmora.Data.Entities;
using Velmora.Models;
using Velmora.Service;
using Velmora.ViewModels;

namespace Velmora.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        //Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerView)
        {
            if(!ModelState.IsValid) 
                return View(registerView);

            await _accountService.RegisterAsync(registerView);

            return RedirectToAction("VerifyOtp", new { email = registerView.Email });
        }


        //Verify OTP
        [HttpGet]
        public IActionResult VerifyOtp(string email) 
        {
            return View(new VerifyOtpViewModel { Email = email });
        }
        [HttpPost]
        public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel verifyOtpViewModel)
        {
            if(!ModelState.IsValid)
                return View(verifyOtpViewModel);


            bool resualt = await _accountService.VerifyOtpAsync(verifyOtpViewModel.Email, verifyOtpViewModel.Otp);
            if(!resualt)
            {
                ModelState.AddModelError("", "Invalid OTP");
                return View(verifyOtpViewModel);
            }

            return RedirectToAction("Login");
        }

        //Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(loginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
                return View(loginViewModel);
            var resualt = await _accountService.LoginAsync(loginViewModel);
            if (resualt == null)
            {
                ModelState.AddModelError("", "Invalid Email or Password");
                return View(loginViewModel);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, resualt.Id.ToString()),
                new Claim(ClaimTypes.Name, resualt.FullName),
                new Claim(ClaimTypes.Email, resualt.Email)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Product");


            return RedirectToAction("Index", "Product");
        }

        //Logout

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }
    }
}
