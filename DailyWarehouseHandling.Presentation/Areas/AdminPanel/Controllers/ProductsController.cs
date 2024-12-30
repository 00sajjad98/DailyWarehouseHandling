using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Services.ApplicationService.Impelementation;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DailyWarehouseHandling.Presentation.Areas.AdminPanel.Controllers
{
	[Area("AdminPanel")]
    [Authorize]
    public class ProductsController : Controller
	{
		private readonly IGenericRepository<Product> _context;
		private readonly IAlertService _alertService;
		private readonly IImageUploadService _imageUploadService;

		public ProductsController(IGenericRepository<Product> context, IAlertService alertService, IImageUploadService imageUploadService)
		{
			_context = context;
			_alertService = alertService;
			_imageUploadService = imageUploadService;
		}

		#region Index

		public async Task<IActionResult> Index()
		{
			return View(await _context.GetAllEntitiesByConditionAsync(e=>e.IsHide==false));
		}

		#endregion

		#region Create

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		public async Task<IActionResult> InsertData(IFormFile? ImageName, string? ProductName, string UnitOfMeasurement = null, string Description = null , bool IsForFood=false)
		{
			if (ImageName is null || string.IsNullOrEmpty(ProductName) || string.IsNullOrEmpty(UnitOfMeasurement) || string.IsNullOrEmpty(Description))
			{
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "خطا", "تمام فیلد ها مقدار دهی نشده اند");
				return RedirectToAction(nameof(Index));
			}

			Product product = new Product();
			if (_imageUploadService.CheckContentImage(ImageName))
			{
				string imagename = _imageUploadService.GenerateImageNameWithFormat(ImageName);
				string mainPhotoAddress = _imageUploadService.PhotoPath(ImageType.MainPhoto, ImageFolders.Products, imagename);
				string thumbnailPhotoAddress = _imageUploadService.PhotoPath(ImageType.ThumbnailPhoto, ImageFolders.Products, "");
				await _imageUploadService.CreateMainImageAsync(mainPhotoAddress, ImageName);
				_imageUploadService.CreateThumbnailImage(mainPhotoAddress, thumbnailPhotoAddress);
				product.ImageName = imagename;
			}
			else
			{
				TempData["alert"] =
					_alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "عکس رو عوضش کن");
				return RedirectToAction(nameof(Index));
			}

			product.Id = Guid.NewGuid().ToString();
			product.Description = Description;
			product.IsActive = true;
			product.IsHide = false;
			product.DateCreated = DateTime.Now;
			product.DateModified = DateTime.Now;
			product.ProductName = ProductName;
			product.UnitOfMeasurement = UnitOfMeasurement;
			product.IsForFood = IsForFood;

			await _context.InsertEntityAsync(product);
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

			var product = await _context.GetEntityByIdAsync(id);
			if (product == null)
			{
				return NotFound();
			}
			return View(product);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditData(IFormFile? ImageName, Product product, bool IsForFood)
		{
			try
			{
				Product productFromDB =await _context.GetEntityByIdAsync(product.Id);

				if (ImageName is not null)
				{

					_imageUploadService.DeletePhoto(ImageType.MainPhoto, ImageFolders.Products, product.ImageName);
					_imageUploadService.DeletePhoto(ImageType.ThumbnailPhoto, ImageFolders.Products, product.ImageName);

					string userImageName = _imageUploadService.GenerateImageNameWithFormat(ImageName);
					string mainPhotoPath = _imageUploadService.PhotoPath(ImageType.MainPhoto, ImageFolders.Products, userImageName);
					string thumbnailPhotoPath = _imageUploadService.PhotoPath(ImageType.ThumbnailPhoto, ImageFolders.Products, "");
					await _imageUploadService.CreateMainImageAsync(mainPhotoPath, ImageName);
					_imageUploadService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
					productFromDB.ImageName = userImageName;
				}

				productFromDB.DateCreated = product.DateCreated;
				productFromDB.Description=product.Description;
				productFromDB.IsActive=product.IsActive;
				productFromDB.ProductName=product.ProductName;
				productFromDB.UnitOfMeasurement=product.UnitOfMeasurement;
				productFromDB.IsHide=product.IsHide;
				productFromDB.IsForFood = product.IsForFood;
				productFromDB.DateModified=DateTime.Now;
				_context.UpdateEntity(productFromDB);
				await _context.SaveChangeAsync();
				TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ویرایش شدند");
				return RedirectToAction(nameof(Index));
			}
			catch (DbUpdateConcurrencyException)
			{
				if (!await ProductExists(product.Id))
				{
					return NotFound();
				}
				else
				{

					TempData["alert"] =
						_alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "خطای غیر منتظره"); 
					return RedirectToAction(nameof(Index));
				}

			}
		}


		#endregion

		#region Delete

		public async Task<IActionResult> Delete(string id)
		{
			var product = await _context.GetEntityByIdAsync(id);
			if (product != null)
			{
				product.IsHide = true;
				product.DateOfHiding = DateTime.Now;
				product.DateModified = DateTime.Now;
				_context.UpdateEntity(product);
			}

			await _context.SaveChangeAsync();
			TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت حذف شدند");
			return RedirectToAction(nameof(Index));
		}

		#endregion

		private async Task<bool> ProductExists(string id)
		{
			return await _context.EntityExistAsync(e => e.Id == id);
		}
	}
}
