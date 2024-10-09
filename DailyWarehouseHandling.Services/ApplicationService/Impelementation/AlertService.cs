using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.Enums;
using Newtonsoft.Json;

namespace DailyWarehouseHandling.Services.ApplicationService.Impelementation
{
	public class AlertService : IAlertService
	{
		public object ShowAlert(SweetAlertIcon sweetAlertIcon, string title, string text)
		{
			object alertContent = new
			{
				text = text,
				title = title,
				sweetAlertIcon = sweetAlertIcon.ToString()
			};
			return JsonConvert.SerializeObject(alertContent);
		}
	}
}
