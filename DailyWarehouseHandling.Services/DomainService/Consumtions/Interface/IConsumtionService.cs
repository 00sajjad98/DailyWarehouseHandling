using DailyWarehouseHandling.Domain.Models;

namespace DailyWarehouseHandling.Services.DomainService.Consumtions.Interface
{
    public interface IConsumtionService
    {
        Task<List<Consumtion>> GetAllConsumtionsWithIncludeProductAndFood();
    }
}
