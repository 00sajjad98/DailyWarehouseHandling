using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Domain.ViewModels;
using DailyWarehouseHandling.Infrastructure.DbContext;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DailyWarehouseHandling.Presentation.Areas.AdminPanel.Controllers
{
	[Area("AdminPanel")]
    [Authorize]
    public class UsersController : Controller
	{
		private readonly UserManager<IdentityUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IAlertService _alertService;
		private readonly DailyWarehouseHandilngDbContext _context;


		public UsersController(UserManager<IdentityUser> userManager, IAlertService alertService, RoleManager<IdentityRole> roleManager, DailyWarehouseHandilngDbContext dbcontext)
		{
			_userManager = userManager;
			_alertService = alertService;
			_roleManager = roleManager;
			_context = dbcontext;
		}


		#region Index

		public async Task<IActionResult> Index()
		{
			List<IdentityUser> Users = await _userManager.Users.ToListAsync();
			List<IdentityRole> roles = await _roleManager.Roles.ToListAsync();
			var usersRole = await _context.UserRoles.ToListAsync();
			List<UsersRoleViewModel> usersRoleViewModels = new List<UsersRoleViewModel>();
			foreach (var user in Users)
			{
				usersRoleViewModels.Add(new UsersRoleViewModel()
				{
					UserId = user.Id,
					Roles = roles.Where(e => usersRole.Any(f => f.UserId == user.Id && f.RoleId == e.Id)).Select(e => e.Name).ToList()
				});
			}

			TempData["userrole"] = usersRoleViewModels;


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
			if (string.IsNullOrEmpty(viewmodel.PhoneNumber) || string.IsNullOrEmpty(viewmodel.UserName))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "لطفا تمامی مقادیر را مقدار دهی کنید");
				return RedirectToAction(nameof(Index));
			}

			bool isPhoneNumberCorrectFormat = IsPhoneNumber(viewmodel.PhoneNumber);

			if (isPhoneNumberCorrectFormat)
			{
				IdentityUser user = new IdentityUser()
				{
					PhoneNumber = viewmodel.PhoneNumber,
					PhoneNumberConfirmed = viewmodel.IsConfirmedPhoneNumber,
					UserName = viewmodel.UserName,

				};

				IdentityResult result = await _userManager.CreateAsync(user, viewmodel.Password);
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

		#region Update

		public async Task<IActionResult> Edit(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return NotFound();
			}

			IdentityUser user = await _userManager.FindByIdAsync(id);

			if (user == null)
			{
				return NotFound();
			}
			return View(user);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(IdentityUser user)
		{
			var finduser = await _userManager.FindByIdAsync(user.Id);
			if (string.IsNullOrEmpty(user.UserName) || string.IsNullOrEmpty(user.PhoneNumber))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "لطفا تمامی مقادیر را پرکنید");
				return RedirectToAction(nameof(Index));
			}

			IdentityResult result = await _userManager.UpdateAsync(user);

			if (result.Succeeded)
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ثبت شد");
				return RedirectToAction(nameof(Index));
			}
			else
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "خطایی رخ داده است!");
				return RedirectToAction(nameof(Index));
			}
		}


		#endregion

		#region Delete

		public async Task<IActionResult> Delete(string id)
		{
			var role = await _userManager.FindByIdAsync(id);
			if (role != null)
			{
				await _userManager.DeleteAsync(role);
			}

			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
			return RedirectToAction(nameof(Index));
		}

		#endregion

		#region UserRole


		[HttpGet]
		public async Task<IActionResult> UserRole(string userId)
		{
			if (string.IsNullOrEmpty(userId))
			{
				return NotFound();
			}

			IdentityUser user = await _userManager.FindByIdAsync(userId);

			if (user is null)
			{
				return NotFound();
			}

			TempData["userRoles"] = await _userManager.GetRolesAsync(user);
			List<IdentityRole> roles = await _roleManager.Roles.ToListAsync();
			TempData["userId"] = userId;
			return View(roles);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UserRole(List<string> roleNames, string userId)
		{
			if (roleNames is not null && roleNames.Any())
			{
				IdentityUser user = await _userManager.FindByIdAsync(userId);
				List<string> currentRoles = (List<string>)await _userManager.GetRolesAsync(user);

				List<string> addRoles = roleNames.Where(f => !currentRoles.Any(e => e == f)).Select(e => e).ToList();
				List<string> deleteRoles = currentRoles.Where(f => !roleNames.Any(e => e == f)).Select(e => e).ToList();
				await _userManager.RemoveFromRolesAsync(user, deleteRoles);
				await _userManager.AddToRolesAsync(user, addRoles);
				TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
				return RedirectToAction(nameof(Index));
			}
			TempData["alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "حداقل یک نقش را برای کاربر در نظر بگیرید");
			return RedirectToAction(nameof(Index));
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
