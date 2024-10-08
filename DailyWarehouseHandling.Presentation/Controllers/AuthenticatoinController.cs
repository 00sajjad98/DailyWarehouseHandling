using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Domain.ViewModels;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace DailyWarehouseHandling.Presentation.Controllers
{
    public class AuthenticatoinController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IAlertService _alertService;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AuthenticatoinController(UserManager<IdentityUser> userManager, IAlertService alertService, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _alertService = alertService;
            _signInManager = signInManager;
        }

        #region Login

        [HttpGet]
        [Route("Login")]
        public IActionResult Login(string returnUrl)
        {
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToAction("Index", "Home");
            }

            TempData["returnUrl"] = (string.IsNullOrEmpty(returnUrl)) ? null : returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginViewModel viewModel, string returnUrl)
        {
           
                IdentityUser user = _userManager.Users.FirstOrDefault(e => e.PhoneNumber == viewModel.PhoneNumber);

                if (user == null)
                {
                    TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "کاربری با این مشخصات یافت نشد");
                    return View(viewModel);
                }

                bool checkPassword = await _userManager.CheckPasswordAsync(user, viewModel.Password);

                if (checkPassword == false)
                {
                    TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "کاربری با این مشخصات یافت نشد");
                    return View(viewModel);
                }

                SignInResult signInResult = await _signInManager.PasswordSignInAsync(user, viewModel.Password, true, false);

                if (signInResult == SignInResult.Success)
                {
                    TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", $"{user.UserName} عزیز خوش آمدید");
                    var roles = await _userManager.GetRolesAsync(user);
                    foreach (var role in roles)
                    {
                        ClaimsIdentity cliam = new ClaimsIdentity(new[]
                        {
                             new Claim(ClaimTypes.Role, role),
                        });
                        HttpContext.User.AddIdentity(cliam);
                    }

                    if (Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام خطا", "متاسفانه درخواست شما توسط سیستم رد شد");
                    return View(viewModel);
                }
        }


        #endregion

        #region SignOut

        [Route("SignOut")]
        public async Task<IActionResult> SignOut()
        {
            if (_signInManager.IsSignedIn(User))
            {
                await _signInManager.SignOutAsync();
            }

            return Redirect("/");
        }

        #endregion
    }
}
