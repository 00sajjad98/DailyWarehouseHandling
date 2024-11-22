using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DailyWarehouseHandling.Presentation.Controllers
{
	public class MonthlyWarehouseHandlingController : Controller
	{
		private readonly IGenericRepository<MonthlyWarehouseHandlingPorce> _monthlyProce;
		private readonly IGenericRepository<MonthlyWarehouseHandlingDetail> _monthlyDetail;
		private readonly IAlertService _alertService;

		public MonthlyWarehouseHandlingController(IGenericRepository<MonthlyWarehouseHandlingPorce> proce, IGenericRepository<MonthlyWarehouseHandlingDetail> detail, IAlertService alertService)
		{
			_monthlyDetail = detail;
			_monthlyProce = proce;
			_alertService = alertService;
		}



		#region Proce

		public async Task<IActionResult> Index()
		{
			var proces = await _monthlyProce.GetAllEntitiesByConditionAsync(e => e.IsHide == false, orderby: or => or.OrderByDescending(f => f.DateCreated));
			proces = proces.Take(50).ToList();
			return View(proces);
		}

		public async Task<IActionResult> Create()
		{
			return PartialView();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(MonthlyWarehouseHandlingPorce model)
		{
			if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.StartDate) || string.IsNullOrEmpty(model.EndDate))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "خطا", "تمام فیلد ها مقدار دهی نشده اند");
				return RedirectToAction(nameof(Index));
			}

			model.DateCreated = DateTime.Now;
			model.DateModified = DateTime.Now;
			model.IsHide = false;
			model.IsFinally = false;
			model.Id = Guid.NewGuid().ToString();
			await _monthlyProce.InsertEntityAsync(model);
			await _monthlyProce.SaveChangeAsync();


			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند.");
			return RedirectToAction(nameof(Index));

		}

		public async Task<IActionResult> Edit(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
				return RedirectToAction(nameof(Index));
			}

			MonthlyWarehouseHandlingPorce model = await _monthlyProce.GetEntityByIdAsync(id);
			if (model == null)
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
				return RedirectToAction(nameof(Index));
			}

			return PartialView(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(MonthlyWarehouseHandlingPorce model)
		{
			if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.StartDate) || string.IsNullOrEmpty(model.EndDate))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "خطا", "تمام فیلد ها مقدار دهی نشده اند");
				return RedirectToAction(nameof(Index));
			}

			model.DateCreated = model.DateCreated;
			model.DateModified = DateTime.Now;
			model.IsHide = false;
			model.IsFinally = false;
			model.Id = model.Id;
			_monthlyProce.UpdateEntity(model);
			await _monthlyProce.SaveChangeAsync();

			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند.");
			return RedirectToAction(nameof(Index));
		}


		public async Task<IActionResult> Delete(string id)
		{
            if (string.IsNullOrEmpty(id))
            {
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
				return RedirectToAction(nameof(Index));
			}

			await _monthlyProce.DeleteEntityByIdAsync(id);
			await _monthlyProce.SaveChangeAsync();

            TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند.");
			return RedirectToAction(nameof(Index));
		}

		#endregion

		#region Detail

		#endregion

	}
}
