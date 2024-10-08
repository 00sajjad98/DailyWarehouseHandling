using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.DbContext;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyWarehouseHandling.Presentation.Areas.AdminPanel.Controllers
{
	[Area("AdminPanel")]
    [Authorize]
    public class RolesController : Controller
	{
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IAlertService _alertService;

		public RolesController(RoleManager<IdentityRole> roleManager, IAlertService alertService)
		{
			_roleManager = roleManager;
			_alertService = alertService;
		}


		#region Index

		public async Task<IActionResult> Index()
		{
			return View(await _roleManager.Roles.ToListAsync());
		}

		#endregion

		#region Create Method

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(IdentityRole role)
		{
			IdentityResult result = await _roleManager.CreateAsync(role);
			if (result == IdentityResult.Success)
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
				return RedirectToAction(nameof(Index));
			}
			else
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "عملیات با شکست مواجه شد");
				return RedirectToAction(nameof(Index));
			}
		}

		#endregion

		#region Edit Method

		public async Task<IActionResult> Edit(string id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var role = await _roleManager.FindByIdAsync(id);
			if (role == null)
			{
				return NotFound();
			}
			return View(role);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, [Bind("Id,Name,NormalizedName,ConcurrencyStamp")] IdentityRole role)
		{
			if (id != role.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					IdentityResult result = await _roleManager.UpdateAsync(role);
					if (result == IdentityResult.Success)
					{
						TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
					}
					else
					{
						TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "عملیات با شکست مواجه شد");
					}
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!await RoleExists(role.Id))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(Index));
			}
			return View(role);
		}
		#endregion

		#region Delete

		public async Task<IActionResult> Delete(string id)
		{
			var role = await _roleManager.FindByIdAsync(id);
			if (role != null)
			{
				await _roleManager.DeleteAsync(role);
			}

			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
			return RedirectToAction(nameof(Index));
		}

		#endregion

		#region roleExists
		private async Task<bool> RoleExists(string id)
		{
			IdentityRole role = await _roleManager.FindByIdAsync(id);
			if (role != null)
			{
				return true;
			}
			else
			{
				return false;
			}
		} 
		#endregion
	}
}
