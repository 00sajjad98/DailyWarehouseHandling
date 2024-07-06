using DailyWarehouseHandling.Domain.Models.Common;

namespace DailyWarehouseHandling.Domain.Models;

public partial class Product : BaseEntity
{
    public string? ProductName { get; set; }

    public string? UnitOfMeasurement { get; set; }

    public bool? IsActive { get; set; }

    public string? Description { get; set; }

    public string? ImageName { get; set; }

    public virtual ICollection<Consumtion> Consumtions { get; set; } = new List<Consumtion>();
}
