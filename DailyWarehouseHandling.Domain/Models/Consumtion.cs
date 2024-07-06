using DailyWarehouseHandling.Domain.Models.Common;

namespace DailyWarehouseHandling.Domain.Models;

public partial class Consumtion : BaseEntity
{
    public string FoodId { get; set; } = null!;

    public string ProductId { get; set; } = null!;

    public float Amount { get; set; }

    public virtual Food Food { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
