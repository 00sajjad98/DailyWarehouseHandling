using System.ComponentModel.DataAnnotations;

namespace DailyWarehouseHandling.Domain.ViewModels
{
	public class ProductViewModel
	{
		[Display(Name = "نام محصول")]
		public string? ProductName { get; set; }

		[Display(Name = "معیار")]
		public string? UnitOfMeasurement { get; set; }

		[Display(Name = "فعال است؟")]
		public bool IsActive { get; set; }


		[Display(Name = "توضیحات")]
		public string? Description { get; set; }

		public string? ImageName { get; set; }

        public bool IsForFood { get; set; }

    }
}
