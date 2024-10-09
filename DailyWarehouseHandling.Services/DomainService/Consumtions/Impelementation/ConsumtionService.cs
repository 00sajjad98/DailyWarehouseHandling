using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Infrastructure.DbContext;
using DailyWarehouseHandling.Services.DomainService.Consumtions.Interface;
using Microsoft.EntityFrameworkCore;

namespace DailyWarehouseHandling.Services.DomainService.Consumtions.Impelementation
{
    public class ConsumtionService:IConsumtionService
    {
        private readonly DailyWarehouseHandilngDbContext _dbContext;

        public ConsumtionService(DailyWarehouseHandilngDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Consumtion>> GetAllConsumtionsWithIncludeProductAndFood()
        {
            try
            {
                return await _dbContext.Consumtions.Include(e => e.Product).Include(e => e.Food)
                    .Where(e => e.IsHide == false).ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }
    }
}
