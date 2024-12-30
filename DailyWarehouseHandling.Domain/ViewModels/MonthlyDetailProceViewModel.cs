using System.Security.Principal;

namespace DailyWarehouseHandling.Domain.ViewModels
{
    public class MonthlyDetailProceViewModel
    {
        public string ImageName { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string ProductId { get; set; }
        public string MonthlyWarehouseHandlingProceId { get; set; }
        public string FirstPeriod { get; set; }
        public string AmountInput { get; set; }
        public string EndPeriod { get; set; }
        public string AnonymousSale { get; set; }
    }
}
