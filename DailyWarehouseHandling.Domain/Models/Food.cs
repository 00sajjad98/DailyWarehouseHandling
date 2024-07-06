using DailyWarehouseHandling.Domain.Models.Common;

namespace DailyWarehouseHandling.Domain.Models;

public partial class Food : BaseEntity
{
    public string FoodName { get; set; } = null!;

    public int SepidzId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Consumtion> Consumtions { get; set; } = new List<Consumtion>();
}
