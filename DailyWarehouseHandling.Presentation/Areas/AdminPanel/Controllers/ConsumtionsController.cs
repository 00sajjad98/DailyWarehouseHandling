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
using DailyWarehouseHandling.Services.DomainService.Consumtions.Interface;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Authorization;

namespace DailyWarehouseHandling.Presentation.Areas.AdminPanel.Controllers
{
	[Area("AdminPanel")]
    [Authorize]
    public class ConsumtionsController : Controller
	{
		private readonly IGenericRepository<Consumtion> _context;
		private readonly IConsumtionService _consumtionService;
		private readonly IGenericRepository<Food> _foodGenericRepository;
		private readonly IGenericRepository<Product> _productGenericRepository;
		private readonly IAlertService _alertService;

		public ConsumtionsController(IGenericRepository<Consumtion> context, IConsumtionService consumtionService, IGenericRepository<Food> foodGenericRepository, IGenericRepository<Product> productGenericRepository, IAlertService alertService)
		{
			_context = context;
			_consumtionService = consumtionService;
			_foodGenericRepository = foodGenericRepository;
			_productGenericRepository = productGenericRepository;
			_alertService = alertService;
		}

		#region Index
		public async Task<IActionResult> Index()
		{
			return View(await _consumtionService.GetAllConsumtionsWithIncludeProductAndFood());
		}
		#endregion

		#region Create

		public async Task<IActionResult> Create()
		{
			ViewData["FoodId"] = new SelectList(await _foodGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false), "Id", "FoodName");
			ViewData["ProductId"] = new SelectList(await _productGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false), "Id", "ProductName");
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("FoodId,ProductId,Amount,Id,DateCreated,DateModified,IsHide,DateOfHiding,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty")] Consumtion consumtion)
		{
			consumtion.IsHide = false;
			consumtion.DateModified = DateTime.Now;
			await _context.InsertEntityAsync(consumtion);
			await _context.SaveChangeAsync();

			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ثبت شدند");
			return RedirectToAction(nameof(Index));
		}

		#endregion

		#region Edit
		public async Task<IActionResult> Edit(string id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var consumtion = await _context.GetEntityByIdAsync(id);
			if (consumtion == null)
			{
				return NotFound();
			}
			ViewData["FoodId"] = new SelectList(await _foodGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false), "Id", "FoodName", consumtion.FoodId);
			ViewData["ProductId"] = new SelectList(await _productGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false), "Id", "ProductName", consumtion.ProductId);
			return View(consumtion);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, [Bind("FoodId,ProductId,Amount,Id,DateCreated,DateModified,IsHide,DateOfHiding,FirstExtraProperty,SecondExtraProperty,ThirdExtraProperty,FourthExtraProperty,FifthExtraProperty")] Consumtion consumtion)
		{
			if (id != consumtion.Id)
			{
				return NotFound();
			}

			try
			{
				consumtion.DateModified = DateTime.Now;
				_context.UpdateEntity(consumtion);
				await _context.SaveChangeAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!await ConsumtionExists(consumtion.Id))
				{
					return NotFound();
				}
				else
				{
					throw;
				}
			}
			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ثبت شدند");
			return RedirectToAction(nameof(Index));
		}
		#endregion


		#region Delete
		public async Task<IActionResult> Delete(string id)
		{
			var consumtion = await _context.GetEntityByIdAsync(id);
			if (consumtion != null)
			{
				consumtion.IsHide = true;
				consumtion.DateModified = DateTime.Now;
				consumtion.DateOfHiding = DateTime.Now;
				_context.UpdateEntity(consumtion);
			}

			await _context.SaveChangeAsync();
			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ثبت شدند");

			return RedirectToAction(nameof(Index));
		}
		#endregion


		#region ConsumtionExists

		private async Task<bool> ConsumtionExists(string id)
		{
			return await _context.EntityExistAsync(e => e.Id == id);
		}
		#endregion

	}
}
