using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DailyWarehouseHandling.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IGenericRepository<Product> _productGenericRepository;
        private readonly IGenericRepository<Consumtion> _consumtionGenericRepository;
        private readonly IGenericRepository<Food> _foodGenericRepository;
        private readonly IGenericRepository<DailyWarehouseHandlingProce> _dailyWarehouseHandlingProceGenericRepository;
        private readonly IGenericRepository<DailyWarehouseHandlingProcesDetail> _dailyWahouseHandlingProcesDetailGenericRepository;

        public HomeController(ILogger<HomeController> logger,IGenericRepository<Product> productGenericRepository, IGenericRepository<Consumtion> consumtionGenericRepository, IGenericRepository<Food> foodGenericRepository, IGenericRepository<DailyWarehouseHandlingProce> dailyWarehouseHandlingProceGenericRepository, IGenericRepository<DailyWarehouseHandlingProcesDetail> dailyWahouseHandlingProcesDetailGenericRepository)
        {
            _logger = logger;
            _productGenericRepository = productGenericRepository;
            _consumtionGenericRepository = consumtionGenericRepository;
            _foodGenericRepository = foodGenericRepository;
            _dailyWarehouseHandlingProceGenericRepository = dailyWarehouseHandlingProceGenericRepository;
            _dailyWahouseHandlingProcesDetailGenericRepository = dailyWahouseHandlingProcesDetailGenericRepository;
        }

        #region IndexPage

        public IActionResult Index()
        {
            return RedirectToAction(nameof(DailyWahouseHandling));
        }


        public async Task<IActionResult> DailyWahouseHandling()
        {
            return View(await _productGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsForFood == true && e.IsHide == false && e.IsActive == true));
        }

        #endregion

        #region Show modal for User

        public async Task<IActionResult> ShowModal(string productId)
        {
           var AllConsumtionForThisProduct = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e=>e.ProductId== productId);
            return null;
        }


        #endregion
    }
}
