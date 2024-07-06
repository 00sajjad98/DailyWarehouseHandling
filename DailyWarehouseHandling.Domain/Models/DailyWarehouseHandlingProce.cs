using DailyWarehouseHandling.Domain.Models.Common;

namespace DailyWarehouseHandling.Domain.Models;

public partial class DailyWarehouseHandlingProce : BaseEntity
{
    public string ProductId { get; set; } = null!;

    public string PersianDate { get; set; } = null!;

    public float AmountOfDifference { get; set; }

    public virtual ICollection<DailyWarehouseHandlingProcesDetail> DailyWarehouseHandlingProcesDetails { get; set; } = new List<DailyWarehouseHandlingProcesDetail>();
}
