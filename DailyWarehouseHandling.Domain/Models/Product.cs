using DailyWarehouseHandling.Domain.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace DailyWarehouseHandling.Domain.Models;

public partial class Product : BaseEntity
{
    public Product()
    {
        MonthlyWarehouseHandlingDetails = new HashSet<MonthlyWarehouseHandlingDetail>();
    }

    [Display(Name = "نام محصول")]
	public string? ProductName { get; set; }


	[Display(Name = "معیار")]
	public string? UnitOfMeasurement { get; set; }

	[Display(Name = "فعال است؟")]
	public bool? IsActive { get; set; }

	public string? Description { get; set; }

	public string? ImageName { get; set; }

    public bool IsForFood { get; set; }
    public virtual ICollection<Consumtion> Consumtions { get; set; } = new List<Consumtion>();
    public virtual ICollection<MonthlyWarehouseHandlingDetail> MonthlyWarehouseHandlingDetails { get; set; }
}
