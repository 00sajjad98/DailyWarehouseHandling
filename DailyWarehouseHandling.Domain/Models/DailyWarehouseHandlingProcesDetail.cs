
using DailyWarehouseHandling.Domain.Models.Common;

namespace DailyWarehouseHandling.Domain.Models;

public partial class DailyWarehouseHandlingProcesDetail : BaseEntity
{
    public string DailyWarehouseHandlingProcesId { get; set; } = null!;

    public float FirstPeriod { get; set; }

    public float EndPeroid { get; set; }

    public float TotalSepidzSale { get; set; }

    public float InputAmount { get; set; }

    public float TotalZoodPazSale { get; set; }

    public virtual DailyWarehouseHandlingProce DailyWarehouseHandlingProces { get; set; } = null!;
}
