using DailyWarehouseHandling.Domain.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace DailyWarehouseHandling.Domain.Models;

public partial class Food : BaseEntity
{

	[Display(Name = "نام غذا")]
	public string FoodName { get; set; } = null!;

	[Display(Name = "کد محصول")]
	public int SepidzId { get; set; }

	public bool IsActive { get; set; }

	public virtual ICollection<Consumtion> Consumtions { get; set; } = new List<Consumtion>();
}
