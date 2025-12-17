using DailyWarehouseHandling.Domain.Models.Sepidz;

namespace DailyWarehouseHandling.Services.DomainService.Sepidz.Interfaces
{
    public interface ISepidzHandlerService
    {
        Task<List<SepidzFood>> GetSepidzFoodsAsync();
        Task<List<SepidzOrder>> GetSepidzOrders(string query);
        Task<List<SepidzCard>> GetSepidzCards(long Num);
        List<SepidzCard> GetSepidzCards(long FromNum,long ToNum);
        List<SepidzCard> GetSepidzCardsForPersonalityFactors(long FromNum,long ToNum);
    }
}
