using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Domain.Models.Sepidz;
using DailyWarehouseHandling.Domain.ViewModels;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Services.ApplicationService.Impelementation;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.DomainService.Sepidz.Interfaces;
using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DailyWarehouseHandling.Presentation.Controllers
{
    public class MonthlyWarehouseHandlingController : Controller
    {
        private readonly IGenericRepository<MonthlyWarehouseHandlingPorce> _monthlyProce;
        private readonly IGenericRepository<MonthlyWarehouseHandlingDetail> _monthlyDetail;
        private readonly IGenericRepository<Consumtion> _consumtionGenericRepository;
        private readonly IGenericRepository<Product> _productGenericRepository;
        private readonly IAlertService _alertService;
        private readonly ISepidzHandlerService _sepidzHandlerService;
        private readonly IDateTimeConverterService _dateTimeConverterService;

        public MonthlyWarehouseHandlingController(IGenericRepository<MonthlyWarehouseHandlingPorce> proce, IGenericRepository<MonthlyWarehouseHandlingDetail> detail, IAlertService alertService, IGenericRepository<Product> productGenericRepository, IDateTimeConverterService dateTimeConverterService, ISepidzHandlerService sepidzHandlerService, IGenericRepository<Consumtion> consumtionGenericRepository)
        {
            _monthlyDetail = detail;
            _monthlyProce = proce;
            _alertService = alertService;
            _productGenericRepository = productGenericRepository;
            _dateTimeConverterService = dateTimeConverterService;
            _sepidzHandlerService = sepidzHandlerService;
            _consumtionGenericRepository = consumtionGenericRepository;
        }

        #region Utilities

        private async Task<List<SepidzCard>> GetDataFromSepidz(string startDate, string EndDate)
        {
            var splitedStartDate = startDate.Split("/");
            var splitedEndDate = EndDate.Split("/");
            List<SepidzOrder> orders = new List<SepidzOrder>();
            orders.AddRange(await _sepidzHandlerService.GetSepidzOrders($"where (TarYY>={splitedStartDate[0]} and TarYY<={splitedEndDate[0]}) and (TarMM>={splitedStartDate[1]} and TarMM<={splitedEndDate[1]})and (TarDD>={splitedStartDate[2]} and TarDD<={splitedEndDate[2]})"));
            List<SepidzCard> cards = _sepidzHandlerService.GetSepidzCards(orders.Min(c => c.Num), orders.Max(c => c.Num));
            return cards;
        }

        #endregion

        #region Proce

        public async Task<IActionResult> Index()
        {
            var proces = await _monthlyProce.GetAllEntitiesByConditionAsync(e => e.IsHide == false, orderby: or => or.OrderByDescending(f => f.DateCreated));
            proces = proces.Take(50).ToList();
            return View(proces);
        }

        public async Task<IActionResult> Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MonthlyWarehouseHandlingPorce model)
        {
            if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.StartDate) || string.IsNullOrEmpty(model.EndDate))
            {
                TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "خطا", "تمام فیلد ها مقدار دهی نشده اند");
                return RedirectToAction(nameof(Index));
            }

            model.DateCreated = DateTime.Now;
            model.DateModified = DateTime.Now;
            model.IsHide = false;
            model.IsFinally = false;
            model.Id = Guid.NewGuid().ToString();
            await _monthlyProce.InsertEntityAsync(model);
            await _monthlyProce.SaveChangeAsync();


            TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند.");
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            MonthlyWarehouseHandlingPorce model = await _monthlyProce.GetEntityByIdAsync(id);
            if (model == null)
            {
                TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            return PartialView(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MonthlyWarehouseHandlingPorce model)
        {
            if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.StartDate) || string.IsNullOrEmpty(model.EndDate))
            {
                TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "خطا", "تمام فیلد ها مقدار دهی نشده اند");
                return RedirectToAction(nameof(Index));
            }

            model.DateCreated = model.DateCreated;
            model.DateModified = DateTime.Now;
            model.IsHide = false;
            model.IsFinally = false;
            model.Id = model.Id;
            _monthlyProce.UpdateEntity(model);
            await _monthlyProce.SaveChangeAsync();

            TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند.");
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            await _monthlyProce.DeleteEntityByIdAsync(id);
            await _monthlyProce.SaveChangeAsync();

            TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند.");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Detail

        public async Task<IActionResult> IndexForMonthlyWarehouseHandlingDetail(string monthlyWarehouseHandlingProceId)
        {
            if (string.IsNullOrEmpty(monthlyWarehouseHandlingProceId))
            {
                TempData["Alert"] = _alertService.ShowAlert(SweetAlertIcon.error, "پیغام شکست عملیات", "اطلاعاتی یافت نشد.");
                return RedirectToAction(nameof(Index));
            }

            TempData["monthlyId"] = monthlyWarehouseHandlingProceId;
            var alls =  _monthlyDetail.GetAllEntitiesByConditionAsync(e => e.MonthlyWarehouseHandlingId == monthlyWarehouseHandlingProceId).Result.Distinct().ToList();
            TempData["monthlyDetail"] = alls;
            List<Product> products = await _productGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false);
            return View(products);
        }

        #region Show modal for User for Create

        public async Task<IActionResult> ShowModalMonthly(string productId, string monthlyWarehouseHandlingProceId)
        {
            #region FindMonthly

            var monthly = await _monthlyProce.GetEntityByIdAsync(monthlyWarehouseHandlingProceId);

            #endregion

            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz(monthly.StartDate, monthly.EndDate);

            #endregion

            var AllConsumtionForThisProduct = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == productId && e.IsHide == false, orderby: f => f.OrderBy(e => e.DateCreated), includes: f => f.Food);
            Product product = await _productGenericRepository.GetEntityByIdAsync(productId);
            cards = cards.Where(e => AllConsumtionForThisProduct.Any(f => f.Food.SepidzId == e.Code)).ToList();
            List<ShowSalesFoodsForModalInMonthlyWarehouseHandlingViewModel> viewmodel = new List<ShowSalesFoodsForModalInMonthlyWarehouseHandlingViewModel>();
            TempData["product"] = product;
            foreach (var card in cards.GroupBy(e => e.Code).ToList())
            {
                viewmodel.Add(new ShowSalesFoodsForModalInMonthlyWarehouseHandlingViewModel
                {
                    ProductId = productId,
                    AmountSale = card.Sum(e => e.Ted),
                    Foodname = card.First().Name,
                    SepidzCode = card.First().Code,
                    ProductName = product.ProductName,
                    ProductDescription = product.Description,
                    ImageName = product.ImageName,
                    MonthlyWarehouseHandlingProceId = monthlyWarehouseHandlingProceId
                });
            }

            List<PersonalityfoodsViewModel> personalityfoodsViewModels = new List<PersonalityfoodsViewModel>();
            var splitedStartDate = monthly.StartDate.Split("/");
            var splitedEndDate = monthly.EndDate.Split("/");
            List<SepidzOrder> orders = new List<SepidzOrder>();
            orders.AddRange(await _sepidzHandlerService.GetSepidzOrders($"where (TarYY>={splitedStartDate[0]} and TarYY<={splitedEndDate[0]}) and (TarMM>={splitedStartDate[1]} and TarMM<={splitedEndDate[1]})and (TarDD>={splitedStartDate[2]} and TarDD<={splitedEndDate[2]})"));
            List<SepidzCard> cards2 = _sepidzHandlerService.GetSepidzCardsForPersonalityFactors(orders.Min(c => c.Num), orders.Max(c => c.Num));
            orders = orders.Where(e => e.Code == 799).ToList();
            cards2 = cards2.Where(e => orders.Any(c => c.Num == e.Num)).ToList();    
            cards2 = cards2.Where(e => AllConsumtionForThisProduct.Any(f => f.Food.SepidzId == e.Code)).ToList();
            var cd2 = cards2.GroupBy(e => e.Code).ToList();
            for (int i = 0; i < cd2.Count; i++)
            {
                var card = cards2[i].Code;
                personalityfoodsViewModels.Add(new PersonalityfoodsViewModel
                {
                    Count = cards2.Where(e => e.Code == card).Sum(e => e.Ted).ToString(),
                    Foodname = cards2[i].Name
                });
            }

            TempData["PersonalityFactors"] = personalityfoodsViewModels.DistinctBy(e=>e.Foodname).ToList();

            return PartialView(viewmodel);
        }

        [HttpPost]
        public async Task<IActionResult> CalculateMonthlyWarehouseHandling(string FirstPeriod, string ProductId, string AmountInput, string EndPeriod, string AnonymousSale, string monthlyWarehouseHandlingProceId, string PersonalityFoods)
        {
            if (string.IsNullOrEmpty(PersonalityFoods))
            {
                PersonalityFoods = "0";
            }

            #region FindMonthly

            var monthly = await _monthlyProce.GetEntityByIdAsync(monthlyWarehouseHandlingProceId);

            #endregion

            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz(monthly.StartDate, monthly.EndDate);

            #endregion

            #region Get consumtions for this Product

            var AllConsumtions = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == ProductId && e.IsHide == false, includes: e => e.Food);
            cards = cards.Where(e => AllConsumtions.Any(f => f.Food.SepidzId == e.Code)).ToList();
            AllConsumtions = AllConsumtions.Where(e => cards.Any(f => f.Code == e.Food.SepidzId)).ToList();

            #endregion

            #region calculate

            Consumtion consumtion = new Consumtion();
            List<Consumtion> consumtions = new List<Consumtion>();

            foreach (var item in cards)
            {
                consumtion = AllConsumtions.First(e => e.Food.SepidzId == item.Code);
                consumtions.Add(new Consumtion
                {
                    Amount = consumtion.Amount * item.Ted,
                });
            }

            float AmountAllConsumtions = consumtions.Sum(e => e.Amount);

            #endregion
            var FirstPeriodD = Convert.ToDouble(FirstPeriod);
            var EndPeriodD = Convert.ToDouble(EndPeriod);
            var AmountInputD = Convert.ToDouble(AmountInput);
            var AnonymousSaleD = Convert.ToDouble(AnonymousSale);

            #region Insert To DB

            MonthlyWarehouseHandlingDetail details = new MonthlyWarehouseHandlingDetail();

            details = new MonthlyWarehouseHandlingDetail
            {
                Id = Guid.NewGuid().ToString(),
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                FirstOfTheMonth = FirstPeriodD,
                EndOfTheMonth = EndPeriodD,
                Entrance = AmountInputD,
                AmountSales = AmountAllConsumtions,
                AnnonymousSales = AnonymousSaleD,
                MonthlyWarehouseHandlingId = monthlyWarehouseHandlingProceId,
                IsHide = false,
                ProductId = ProductId,
                FirstExtraProperty=PersonalityFoods
            };
            AmountAllConsumtions -= float.Parse(PersonalityFoods);
            details.Result = (AmountAllConsumtions + AnonymousSaleD) - (AmountInputD + FirstPeriodD) + (EndPeriodD);
            details.Result = (double)Math.Round(Convert.ToDouble(details.Result), 2);

            await _monthlyDetail.InsertEntityAsync(details);
            await _monthlyDetail.SaveChangeAsync();

            #endregion

            TempData["Alert"] = _alertService.ShowAlert(Services.Enums.SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند");
            return Redirect($"/MonthlyWarehouseHandling/IndexForMonthlyWarehouseHandlingDetail?monthlyWarehouseHandlingProceId={monthlyWarehouseHandlingProceId}");

        }
        #endregion

        #region Show modal for User for Edit

        public async Task<IActionResult> ShowModalForEditMonthlyForUser(string productId, string monthlyWarehouseHandlingDetail)
        {
            var detail = await _monthlyDetail.GetEntityByIdAsync(monthlyWarehouseHandlingDetail);
            #region FindMonthly

            var monthly = await _monthlyProce.GetEntityByIdAsync(detail.MonthlyWarehouseHandlingId);

            #endregion

            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz(monthly.StartDate, monthly.EndDate);

            #endregion

            var AllConsumtionForThisProduct = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == productId && e.IsHide == false, orderby: f => f.OrderBy(e => e.DateCreated), includes: f => f.Food);
            Product product = await _productGenericRepository.GetEntityByIdAsync(productId);
            cards = cards.Where(e => AllConsumtionForThisProduct.Any(f => f.Food.SepidzId == e.Code)).ToList();
            List<ShowSalesFoodsForModalInMonthlyWarehouseHandlingViewModel> viewmodel = new List<ShowSalesFoodsForModalInMonthlyWarehouseHandlingViewModel>();
            ViewBag.product = product;
            foreach (var card in cards.GroupBy(e => e.Code).ToList())
            {
                viewmodel.Add(new ShowSalesFoodsForModalInMonthlyWarehouseHandlingViewModel
                {
                    ProductId = productId,
                    AmountSale = card.Sum(e => e.Ted),
                    Foodname = card.First().Name,
                    SepidzCode = card.First().Code,
                    ProductName = product.ProductName,
                    ProductDescription = product.Description,
                    ImageName = product.ImageName,
                    MonthlyWarehouseHandlingProceId = detail.MonthlyWarehouseHandlingId
                });
            }

            ViewBag.FirstPeriod = detail.FirstOfTheMonth;
            ViewBag.EndPeriod = detail.EndOfTheMonth;
            ViewBag.AmountInput = detail.Entrance;
            ViewBag.AnonymousSale = detail.AnnonymousSales;
            ViewBag.DetailId = monthlyWarehouseHandlingDetail;
            ViewBag.ProceId = detail.MonthlyWarehouseHandlingId;
            ViewBag.PersonalityFoods = detail.FirstExtraProperty;

            return PartialView(viewmodel);
        }

        [HttpPost]
        public async Task<IActionResult> CalculateDailyWarehouseHandlingForEdit(string monthlyWarehouseHandlingDetail, string FirstPeriod, string ProductId, string AmountInput, string EndPeriod, string AnonymousSale, string monthlyWarehouseHandlingProceId,string PersonalityFoods)
        {
            if (string.IsNullOrEmpty(PersonalityFoods))
            {
                PersonalityFoods = "0";
            }
            var detail = await _monthlyDetail.GetEntityByIdAsync(monthlyWarehouseHandlingDetail);
            #region FindMonthly

            var monthly = await _monthlyProce.GetEntityByIdAsync(detail.MonthlyWarehouseHandlingId);

            #endregion

            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz(monthly.StartDate, monthly.EndDate);

            #endregion


            #region Get consumtions for this Product

            var AllConsumtions = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == ProductId && e.IsHide == false, includes: e => e.Food);
            cards = cards.Where(e => AllConsumtions.Any(f => f.Food.SepidzId == e.Code)).ToList();
            AllConsumtions = AllConsumtions.Where(e => cards.Any(f => f.Code == e.Food.SepidzId)).ToList();

            #endregion

            #region calculate

            Consumtion consumtion = new Consumtion();
            List<Consumtion> consumtions = new List<Consumtion>();

            foreach (var item in cards)
            {
                consumtion = AllConsumtions.First(e => e.Food.SepidzId == item.Code);
                consumtions.Add(new Consumtion
                {
                    Amount = consumtion.Amount * item.Ted,
                });
            }

            float AmountAllConsumtions = consumtions.Sum(e => e.Amount);

            #endregion

            #region Update Data DB

            MonthlyWarehouseHandlingDetail details = detail;


            var FirstPeriodD = Convert.ToDouble(FirstPeriod);
            var EndPeriodD = Convert.ToDouble(EndPeriod);
            var AmountInputD = Convert.ToDouble(AmountInput);
            var AnonymousSaleD = Convert.ToDouble(AnonymousSale);

            #region DailyWarehouseHandlingProcesDetail

            details.Id = details.Id;
            details.DateCreated = details.DateCreated;
            details.DateModified = DateTime.Now;
            details.FirstOfTheMonth = FirstPeriodD;
            details.EndOfTheMonth = EndPeriodD;
            details.Entrance = AmountInputD;
            details.AmountSales = AmountAllConsumtions;
            details.AnnonymousSales = AnonymousSaleD;
            details.MonthlyWarehouseHandlingId = monthlyWarehouseHandlingProceId;
            details.IsHide = false;
            details.ProductId = ProductId;
            details.FirstExtraProperty = PersonalityFoods;
            AmountAllConsumtions -= float.Parse(PersonalityFoods);
            details.Result = (AmountAllConsumtions + AnonymousSaleD) - (AmountInputD + FirstPeriodD) + (EndPeriodD);
            //details.Result = details.Result - Convert.ToDouble(PersonalityFoods);
            details.Result = (double)Math.Round(Convert.ToDouble(details.Result), 2);
            details.Entrance = (double)Math.Round(Convert.ToDouble(AmountInputD), 2);


            #endregion

            _monthlyDetail.UpdateEntity(details);
            await _monthlyDetail.SaveChangeAsync();

            #endregion
            TempData["Alert"] = _alertService.ShowAlert(Services.Enums.SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند");
            return Redirect($"/MonthlyWarehouseHandling/IndexForMonthlyWarehouseHandlingDetail?monthlyWarehouseHandlingProceId={detail.MonthlyWarehouseHandlingId}");

        }

        #endregion


        #endregion

        #region Bot Telegram

        [HttpPost]
        public async Task<IActionResult> SendDataToChanelTelegram(string proceId)
        {

            var monthlyProce = await _monthlyProce.GetEntityByIdAsync(proceId);
            List<MonthlyWarehouseHandlingDetail> monthlyWarehouseHandlingDetails = await _monthlyDetail.GetAllEntitiesByConditionAsync(e => e.MonthlyWarehouseHandlingId == proceId);
            List<SendDataToBotViewModel> productAmountDiffrent = new List<SendDataToBotViewModel>();


            foreach (var item in monthlyWarehouseHandlingDetails)
            {
                var product = await _productGenericRepository.GetEntityByIdAsync(item.ProductId);
                productAmountDiffrent.Add(new SendDataToBotViewModel
                {
                    ProductName = product.ProductName,
                    AmountDiffrent = (float)item.Result,
                    AvalDore = item.FirstOfTheMonth.ToString(),
                    PayanDore = item.EndOfTheMonth.ToString(),
                    Voroodi = item.Entrance.ToString(),

                });
            }
            foreach (var item in productAmountDiffrent)
            {
                string caption = $"❗❗ نتیجه انبار گردانی ماهانه ❗❗" + $"\r\n \r\n از تاریخ : {monthlyProce.StartDate} \r\n " + $" تا تاریخ : {monthlyProce.EndDate} \r\n ";

                string status = "";

                if (item.AmountDiffrent == 0)
                {
                    status = "✅";
                }
                else if (item.AmountDiffrent > 0)
                {
                    status = item.AmountDiffrent.ToString().Replace("/", ".") + " + ";
                }
                else
                {
                    status = item.AmountDiffrent.ToString().Replace("/", ".").Replace("-", "") + " - ";
                }

                caption += $"\r\n {item.ProductName} : {status} \r\n اول دوره : {item.AvalDore} \r\n پایان دوره : {item.PayanDore} \r\n ورودی : {item.Voroodi} \r\n -------------------- \r\n";
                var botClient = new TelegramBotClient("6909860631:AAGx19ILL3ucpdFRmSy-haJgIzI4hrACJiM");
                Message message = await botClient.SendPhotoAsync(
                    chatId: "-1002020454591",
                    photo: "https://i.pinimg.com/564x/36/e5/23/36e5238c45ac6679d9706f41a3eb105a.jpg",
                    caption: caption);

            }

            //var botClient = new TelegramBotClient("6909860631:AAGx19ILL3ucpdFRmSy-haJgIzI4hrACJiM");
            //Message message = await botClient.SendPhotoAsync(
            //    chatId: "-1002020454591",
            //    photo: "https://i.pinimg.com/564x/36/e5/23/36e5238c45ac6679d9706f41a3eb105a.jpg",
            //    caption: caption);

            monthlyProce.IsFinally = true;
            _monthlyProce.UpdateEntity(monthlyProce);
            await _monthlyProce.SaveChangeAsync();

            TempData["Alert"] = _alertService.ShowAlert(Services.Enums.SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت برای هیئت مدیره ارسال شد.");
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
