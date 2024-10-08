namespace DailyWarehouseHandling.Services.ApplicationService.interfaces
{
    public interface IDateTimeConverterService
    {
        DateTime ConvertPersianDateToEnglishDate(string datetime);
        DateTime ConvertPersianDateToEnglishDate2(string datetime);
        string ConvertEnglishDateToPersianDate(DateTime datetime);
        string ConvertEnglishDateToPersianDate2(DateTime datetime);
    }
}
