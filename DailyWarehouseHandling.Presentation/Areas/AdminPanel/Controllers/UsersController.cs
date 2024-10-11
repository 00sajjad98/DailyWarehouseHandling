using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Domain.ViewModels;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DailyWarehouseHandling.Presentation.Areas.AdminPanel.Controllers
{
	[Area("AdminPanel")]
	public class UsersController : Controller
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly IAlertService _alertService;


		public UsersController(UserManager<IdentityUser> userManager, IAlertService alertService)
		{
			_userManager = userManager;
			_alertService = alertService;
		}


		#region Index

		public async Task<IActionResult> Index()
		{
			return View(await _userManager.Users.ToListAsync());
		}

		#endregion

		#region Create

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(UserViewModel viewmodel)
		{
			if (string.IsNullOrEmpty(viewmodel.PhoneNumber)||string.IsNullOrEmpty(viewmodel.UserName))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "لطفا تمامی مقادیر را مقدار دهی کنید");
				return RedirectToAction(nameof(Index));
			}

			bool isPhoneNumberCorrectFormat = IsPhoneNumber(viewmodel.PhoneNumber);

			if (isPhoneNumberCorrectFormat)
			{
				User user = new User()
				{
					Id = Guid.NewGuid().ToString(),
					PhoneNumber = viewmodel.PhoneNumber,
					PhoneNumberConfirmed = viewmodel.IsConfirmedPhoneNumber,
					UserName = viewmodel.UserName
				};

				await _userManager.AddPasswordAsync(user, viewmodel.Password);
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ثبت شد");
				return RedirectToAction(nameof(Index));
			}
			else
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "شماره تلفن معتبر نمی باشد");
				return RedirectToAction(nameof(Index));
			}

		}

		#endregion



		#region Utilities
		public bool IsPhoneNumber(string phoneNumber)
		{
			return phoneNumber[0] == '0' && phoneNumber[1] == '9' && phoneNumber.Length == 11 && IsDigitPhoneNumber(phoneNumber);
		}
		private bool IsDigitPhoneNumber(string phonenumber)
		{
			foreach (char c in phonenumber)
			{
				if (c < '0' || c > '9')
				{
					return false;
				}
			}
			return true;
		}

		#endregion
	}
}
