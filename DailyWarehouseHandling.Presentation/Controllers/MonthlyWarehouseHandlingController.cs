using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DailyWarehouseHandling.Presentation.Controllers
{
    public class MonthlyWarehouseHandlingController : Controller
    {
        private readonly IGenericRepository<MonthlyWarehouseHandlingPorce> _monthlyProce;
        private readonly IGenericRepository<MonthlyWarehouseHandlingDetail> _monthlyDetail;

        public MonthlyWarehouseHandlingController(IGenericRepository<MonthlyWarehouseHandlingPorce> proce,IGenericRepository<MonthlyWarehouseHandlingDetail> detail)
        {
            _monthlyDetail = detail;    
            _monthlyProce = proce;  
        }



        #region Proce

        public async Task<IActionResult> Index()
        {
            var proces = await _monthlyProce.GetAllEntitiesByConditionAsync(e => e.IsHide == false, orderby: or => or.OrderByDescending(f => f.DateCreated));
            proces = proces.Take(50).ToList();
            return View(proces);
        }

        #endregion

        #region Detail

        #endregion

    }
}
