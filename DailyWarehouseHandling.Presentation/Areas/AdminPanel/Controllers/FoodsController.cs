using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.DbContext;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Authorization;

namespace DailyWarehouseHandling.Presentation.Areas.AdminPanel.Controllers
{
	[Area("AdminPanel")]
    [Authorize]
    public class FoodsController : Controller
	{
		private readonly IGenericRepository<Food> _context;
		private readonly IAlertService _alertService;

		public FoodsController(IGenericRepository<Food> context, IAlertService alertService)
		{
			_context = context;
			_alertService = alertService;
		}

		#region Index Method

		public async Task<IActionResult> Index()
		{
			return View(await _context.GetAllEntitiesByConditionAsync(e => e.IsHide == false));
		}

		#endregion

		#region Create Method

		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("FoodName,SepidzId,IsActive,Id,DateCreated,DateModified,IsHide,DateOfHiding,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty")] Food food)
		{
			if (string.IsNullOrEmpty(food.SepidzId.ToString()) || string.IsNullOrEmpty(food.FoodName))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام شکست عملیات", "لطفا تمامی مقادیر خواسته شده را پر کنید");
				return RedirectToAction(nameof(Index));
			}
			food.IsActive = true;
			food.DateModified = DateTime.Now;
			food.IsHide = false;
			await _context.InsertEntityAsync(food);
			await _context.SaveChangeAsync();
			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ثبت شدند");
			return RedirectToAction(nameof(Index));
		}

		#endregion

		#region Edit Method
		public async Task<IActionResult> Edit(string id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var food = await _context.GetEntityByIdAsync(id);
			if (food == null)
			{
				return NotFound();
			}
			return View(food);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, [Bind("FoodName,SepidzId,IsActive,Id,DateCreated,DateModified,IsHide,DateOfHiding,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty")] Food food)
		{
			if (id != food.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					food.DateModified=DateTime.Now;
					_context.UpdateEntity(food);
					await _context.SaveChangeAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!await FoodExists(food.Id))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}

				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ویرایش شدند");
				return RedirectToAction(nameof(Index));
			}
			return View(food);
		}
		#endregion

		#region Delete Method

		public async Task<IActionResult> Delete(string id)
		{
			var food = await _context.GetEntityByIdAsync(id);
			if (food != null)
			{
				food.IsHide = true; 
				food.DateOfHiding = DateTime.Now;
				food.DateModified=DateTime.Now;
				_context.UpdateEntity(food);
			}

			await _context.SaveChangeAsync();

			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت حذف شدند");
			return RedirectToAction(nameof(Index));
		}
		#endregion

		#region FoodExists

		private async Task<bool> FoodExists(string id)
		{
			return await _context.EntityExistAsync(f => f.Id == id);
		}

		#endregion

	}
}
