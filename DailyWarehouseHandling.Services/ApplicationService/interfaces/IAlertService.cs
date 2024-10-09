using DailyWarehouseHandling.Services.Enums;

namespace DailyWarehouseHandling.Services.ApplicationService.interfaces
{
	public interface IAlertService
	{
		object ShowAlert(SweetAlertIcon sweetAlertIcon, string title, string text);
	}
}
