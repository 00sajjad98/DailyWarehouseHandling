using DailyWarehouseHandling.Domain.Models;
using DailyWarehouseHandling.Domain.Models.Sepidz;
using DailyWarehouseHandling.Domain.ViewModels;
using DailyWarehouseHandling.Infrastructure.Infrastructures.Interface;
using DailyWarehouseHandling.Services.ApplicationService.interfaces;
using DailyWarehouseHandling.Services.DomainService.Sepidz.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DailyWarehouseHandling.Presentation.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IGenericRepository<Product> _productGenericRepository;
        private readonly IGenericRepository<Consumtion> _consumtionGenericRepository;
        private readonly IGenericRepository<Food> _foodGenericRepository;
        private readonly IGenericRepository<DailyWarehouseHandlingProce> _dailyWarehouseHandlingProceGenericRepository;
        private readonly IGenericRepository<DailyWarehouseHandlingProcesDetail> _dailyWahouseHandlingProcesDetailGenericRepository;
        private readonly ISepidzHandlerService _sepidzHandlerService;
        private readonly IDateTimeConverterService _dateTimeConverterService;
        private readonly IAlertService _alertService;

        public HomeController(ILogger<HomeController> logger, IGenericRepository<Product> productGenericRepository, IGenericRepository<Consumtion> consumtionGenericRepository, IGenericRepository<Food> foodGenericRepository, IGenericRepository<DailyWarehouseHandlingProce> dailyWarehouseHandlingProceGenericRepository, IGenericRepository<DailyWarehouseHandlingProcesDetail> dailyWahouseHandlingProcesDetailGenericRepository, ISepidzHandlerService sepidzHandlerService, IDateTimeConverterService dateTimeConverterService, IAlertService alertService)
        {
            _logger = logger;
            _productGenericRepository = productGenericRepository;
            _consumtionGenericRepository = consumtionGenericRepository;
            _foodGenericRepository = foodGenericRepository;
            _dailyWarehouseHandlingProceGenericRepository = dailyWarehouseHandlingProceGenericRepository;
            _dailyWahouseHandlingProcesDetailGenericRepository = dailyWahouseHandlingProcesDetailGenericRepository;
            _sepidzHandlerService = sepidzHandlerService;
            _dateTimeConverterService = dateTimeConverterService;
            _alertService = alertService;
        }

        #region IndexPage

        public IActionResult Index()
        {
            return RedirectToAction(nameof(DailyWahouseHandling));
        }


        public async Task<IActionResult> DailyWahouseHandling()
        {
            string value = ReadFile();
            if (value == "True")
            {
                if (DateTime.Now.TimeOfDay > Convert.ToDateTime("16:00").TimeOfDay)
                {
                    TempData["DailyWarehouseHandling"] = _dailyWarehouseHandlingProceGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false && e.DateCreated.Date == DateTime.Now.Date).Result.DistinctBy(e=>e.ProductId).ToList();
                    return View(await _productGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsForFood == true && e.IsHide == false && e.IsActive == true));
                }
                else
                {
                    return View("WaitForDailyWahouseHandling");
                }
            }
            else
            {
                TempData["DailyWarehouseHandling"] =  _dailyWarehouseHandlingProceGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsHide == false && e.DateCreated.Date == DateTime.Now.Date).Result.DistinctBy(e => e.ProductId).ToList();
                return View(await _productGenericRepository.GetAllEntitiesByConditionAsync(e => e.IsForFood == true && e.IsHide == false && e.IsActive == true));
            }

        }

        #endregion

        #region Utilities

        private async Task<List<SepidzCard>> GetDataFromSepidz()
        {
            var persianDate = _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now.Date);
            var splited = persianDate.Split("/");
            List<SepidzOrder> orders = new List<SepidzOrder>();
            orders.AddRange(await _sepidzHandlerService.GetSepidzOrders($"where (TarYY>={splited[0]} and TarYY<={splited[0]}) and (TarMM>={splited[1]} and TarMM<={splited[1]})and (TarDD>={splited[2]} and TarDD<={splited[2]})"));
            List<SepidzCard> cards = _sepidzHandlerService.GetSepidzCards(orders.Min(c => c.Num), orders.Max(c => c.Num));
            return cards;
        }

        private string ReadFile()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ApplyRestrictions.txt");
            string value = "";
            using (StreamReader readtxt = new StreamReader(path))
            {
                value = readtxt.ReadLine();
            }
            return value;
        }

        #endregion

        #region Show modal for User for Create

        public async Task<IActionResult> ShowModal(string productId)
        {
            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz();

            #endregion

            var AllConsumtionForThisProduct = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == productId, orderby: f => f.OrderBy(e => e.DateCreated), includes: f => f.Food);
            Product product = await _productGenericRepository.GetEntityByIdAsync(productId);
            cards = cards.Where(e => AllConsumtionForThisProduct.Any(f => f.Food.SepidzId == e.Code)).ToList();
            List<ShowSalesFoodsForModalInDailyWarehouseHandlingViewModel> viewmodel = new List<ShowSalesFoodsForModalInDailyWarehouseHandlingViewModel>();
            TempData["product"] = await _productGenericRepository.GetEntityByIdAsync(productId);
            foreach (var card in cards.GroupBy(e => e.Code).ToList())
            {
                viewmodel.Add(new ShowSalesFoodsForModalInDailyWarehouseHandlingViewModel
                {
                    ProductId = productId,
                    AmountSale = card.Sum(e => e.Ted),
                    Foodname = card.First().Name,
                    SepidzCode = card.First().Code,
                    ProductName = product.ProductName,
                    ProductDescription = product.Description,
                    ImageName = product.ImageName
                });
            }

            return PartialView(viewmodel);
        }

        [HttpPost]
        public ActionResult CalculateDailyWarehouseHandling(DataFromModalForDailyWarehouseHandlingViewModel viewModel)
        {
            #region CheckIfExists

            if (_dailyWarehouseHandlingProceGenericRepository.EntityExists(expression: e => e.ProductId == viewModel.ProductId && e.DateCreated.Date == DateTime.Now.Date) == true)
            {
                return RedirectToAction(nameof(DailyWahouseHandling));
            }

            #endregion

            #region Get Data from sepidz

            List<SepidzCard> cards = GetDataFromSepidz().Result;

            #endregion

            #region Get consumtions for this Product

            var AllConsumtions = _consumtionGenericRepository.GetAllEntitiesByCondition(e => e.ProductId == viewModel.ProductId, includes: e => e.Food);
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

            #region Insert To DB

            DailyWarehouseHandlingProce dailyWarehouseHandlingProces = new DailyWarehouseHandlingProce();
            DailyWarehouseHandlingProcesDetail details = new DailyWarehouseHandlingProcesDetail();

            string Id = Guid.NewGuid().ToString();
            details = new DailyWarehouseHandlingProcesDetail
            {
                Id = Guid.NewGuid().ToString(),
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                FirstPeriod = viewModel.FirstPeriod,
                EndPeroid = viewModel.EndPeriod,
                InputAmount = viewModel.AmountInput,
                TotalSepidzSale = AmountAllConsumtions,
                TotalZoodPazSale = viewModel.AnonymousSale,
                DailyWarehouseHandlingProcesId = Id,
                IsHide = false,
            };

            dailyWarehouseHandlingProces = new DailyWarehouseHandlingProce
            {
                Id = Id,
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                ProductId = viewModel.ProductId,
                IsHide = false,
                PersianDate = _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now.Date),
                AmountOfDifference = (details.TotalSepidzSale + details.TotalZoodPazSale) - (details.InputAmount + details.FirstPeriod) + (details.EndPeroid)
            };
            dailyWarehouseHandlingProces.AmountOfDifference = (float)Math.Round(Convert.ToDouble(dailyWarehouseHandlingProces.AmountOfDifference), 2);

            _dailyWarehouseHandlingProceGenericRepository.InsertEntity(dailyWarehouseHandlingProces);
            _dailyWarehouseHandlingProceGenericRepository.SaveChange();
            _dailyWahouseHandlingProcesDetailGenericRepository.InsertEntity(details);
            _dailyWahouseHandlingProcesDetailGenericRepository.SaveChange();

            #endregion

            TempData["Alert"] = _alertService.ShowAlert(Services.Enums.SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند");
            return RedirectToAction(nameof(DailyWahouseHandling));

        }
        #endregion

        #region Show modal for User for Edit

        public async Task<IActionResult> ShowModalForEdit(string productId)
        {
            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz();

            #endregion

            var AllConsumtionForThisProduct = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == productId, orderby: f => f.OrderBy(e => e.DateCreated), includes: f => f.Food);
            Product product = await _productGenericRepository.GetEntityByIdAsync(productId);
            cards = cards.Where(e => AllConsumtionForThisProduct.Any(f => f.Food.SepidzId == e.Code)).ToList();
            List<ShowSalesFoodsForModalInDailyWarehouseHandlingViewModel> viewmodel = new List<ShowSalesFoodsForModalInDailyWarehouseHandlingViewModel>();
            foreach (var card in cards.GroupBy(e => e.Code).ToList())
            {
                viewmodel.Add(new ShowSalesFoodsForModalInDailyWarehouseHandlingViewModel
                {
                    ProductId = productId,
                    AmountSale = card.Sum(e => e.Ted),
                    Foodname = card.First().Name,
                    SepidzCode = card.First().Code,
                    ProductName = product.ProductName,
                    ProductDescription = product.Description,
                    ImageName = product.ImageName
                });
            }
            DailyWarehouseHandlingProce dailyWarehouseHandlingProce = await _dailyWarehouseHandlingProceGenericRepository.GetEntityByConditionAsync(e => e.ProductId == productId && e.DateCreated.Date == DateTime.Now.Date);
            TempData["DailyWarehouseHandlingDetailProces"] = await _dailyWahouseHandlingProcesDetailGenericRepository.GetEntityByConditionAsync(e => e.DailyWarehouseHandlingProcesId == dailyWarehouseHandlingProce.Id);

            return PartialView(viewmodel);
        }

        [HttpPost]
        public async Task<IActionResult> CalculateDailyWarehouseHandlingForEdit(DataFromModalForDailyWarehouseHandlingViewModel viewModel)
        {

            #region Get Data from sepidz

            List<SepidzCard> cards = await GetDataFromSepidz();

            #endregion

            #region Get consumtions for this Product

            var AllConsumtions = await _consumtionGenericRepository.GetAllEntitiesByConditionAsync(e => e.ProductId == viewModel.ProductId, includes: e => e.Food);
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

            DailyWarehouseHandlingProce dailyWarehouseHandlingProces = await _dailyWarehouseHandlingProceGenericRepository.GetEntityByConditionAsync(e => e.IsHide == false && e.DateCreated.Date == DateTime.Now.Date && e.ProductId == viewModel.ProductId);
            DailyWarehouseHandlingProcesDetail details = await _dailyWahouseHandlingProcesDetailGenericRepository.GetEntityByConditionAsync(e => e.DailyWarehouseHandlingProcesId == dailyWarehouseHandlingProces.Id);

            #region DailyWarehouseHandlingProcesDetail

            details.Id = details.Id;
            details.DateCreated = details.DateCreated;
            details.DateModified = DateTime.Now;
            details.FirstPeriod = viewModel.FirstPeriod;
            details.EndPeroid = viewModel.EndPeriod;
            details.InputAmount = viewModel.AmountInput;
            details.TotalSepidzSale = AmountAllConsumtions;
            details.TotalZoodPazSale = viewModel.AnonymousSale;
            details.DailyWarehouseHandlingProcesId = dailyWarehouseHandlingProces.Id;
            details.IsHide = false;

            #endregion

            #region DailyWarehouseHandlingProce

            dailyWarehouseHandlingProces.Id = dailyWarehouseHandlingProces.Id;
            dailyWarehouseHandlingProces.DateCreated = dailyWarehouseHandlingProces.DateCreated;
            dailyWarehouseHandlingProces.DateModified = DateTime.Now;
            dailyWarehouseHandlingProces.ProductId = viewModel.ProductId;
            dailyWarehouseHandlingProces.IsHide = false;
            dailyWarehouseHandlingProces.PersianDate = _dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now.Date);
            dailyWarehouseHandlingProces.AmountOfDifference = (details.TotalSepidzSale + details.TotalZoodPazSale) - (details.InputAmount + details.FirstPeriod) + (details.EndPeroid);
            dailyWarehouseHandlingProces.AmountOfDifference = (float)Math.Round(Convert.ToDouble(dailyWarehouseHandlingProces.AmountOfDifference), 2);
            #endregion

            _dailyWahouseHandlingProcesDetailGenericRepository.UpdateEntity(details);
            _dailyWarehouseHandlingProceGenericRepository.UpdateEntity(dailyWarehouseHandlingProces);
            await _dailyWarehouseHandlingProceGenericRepository.SaveChangeAsync();

            #endregion
            TempData["Alert"] = _alertService.ShowAlert(Services.Enums.SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت ذخیره شدند");
            return RedirectToAction(nameof(DailyWahouseHandling));

        }

        #endregion

        #region ApplyRestrictions

        public async Task<IActionResult> ApplyRestrictions()
        {

            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ApplyRestrictions.txt");
            string value = ReadFile();
            if (value == "True")
            {
                using (StreamWriter writetext = new StreamWriter(path))
                {
                    writetext.WriteLine("False");
                }
            }
            else
            {
                using (StreamWriter writetext = new StreamWriter(path))
                {
                    writetext.WriteLine("True");
                }
            }
            return RedirectToAction(nameof(DailyWahouseHandling));
        }

        #endregion

        #region Bot Telegram

        [HttpPost]
        public async Task<IActionResult> SendDataToChanelTelegram()
        {
            var dailyWarehouseHandlingProce = await _dailyWarehouseHandlingProceGenericRepository.GetAllEntitiesByConditionAsync(e => e.DateCreated.Date == DateTime.Now.Date);
            List<SendDataToBotViewModel> productAmountDiffrent = new List<SendDataToBotViewModel>();
            foreach (var item in dailyWarehouseHandlingProce)
            {
                var product = await _productGenericRepository.GetEntityByIdAsync(item.ProductId);
                productAmountDiffrent.Add(new SendDataToBotViewModel
                {
                    ProductName = product.ProductName,
                    AmountDiffrent = item.AmountOfDifference
                });
            }
            string caption = $"❗❗ نتیجه انبار گردانی امروز ❗❗" + $"\r\n {_dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now)} \r\n ";
            foreach (var item in productAmountDiffrent)
            {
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

                caption += $"\r\n {item.ProductName} : {status} \r\n";
            }

            var botClient = new TelegramBotClient("6909860631:AAGx19ILL3ucpdFRmSy-haJgIzI4hrACJiM");
            Message message = await botClient.SendPhotoAsync(
                chatId: "-1002020454591",
                photo: "https://i.pinimg.com/564x/36/e5/23/36e5238c45ac6679d9706f41a3eb105a.jpg",
                caption: caption);



            caption = string.Empty;
            caption = $"❗❗ اقلام باقی مانده از انبار گردانی امروز ❗❗" + $"\r\n {_dateTimeConverterService.ConvertEnglishDateToPersianDate(DateTime.Now)} \r\n ";
            var dailyWarehouseHandlingDetailProce = await _dailyWahouseHandlingProcesDetailGenericRepository.GetAllEntitiesByConditionAsync(e => e.DateCreated.Date == DateTime.Now.Date.Date, includes: e => e.DailyWarehouseHandlingProces);
            productAmountDiffrent = new List<SendDataToBotViewModel>();
            foreach (var item in dailyWarehouseHandlingDetailProce)
            {
                var product = await _productGenericRepository.GetEntityByIdAsync(item.DailyWarehouseHandlingProces.ProductId);
                productAmountDiffrent.Add(new SendDataToBotViewModel
                {
                    ProductName = product.ProductName,
                    AmountDiffrent = item.EndPeroid
                });
            }

            foreach (var item in productAmountDiffrent)
            {
                string status = "";

                if (item.AmountDiffrent == 0)
                {
                    status = "0";
                }
                else if (item.AmountDiffrent > 0)
                {
                    status = item.AmountDiffrent.ToString().Replace("/", ".");
                }
                else
                {
                    status = item.AmountDiffrent.ToString().Replace("/", ".").Replace("-", "");
                }

                caption += $"\r\n {item.ProductName} : {status} \r\n";
            }

            botClient = new TelegramBotClient("6909860631:AAGx19ILL3ucpdFRmSy-haJgIzI4hrACJiM");
            message = await botClient.SendPhotoAsync(
                chatId: "-1002045008081",
                photo: "https://i.pinimg.com/564x/36/e5/23/36e5238c45ac6679d9706f41a3eb105a.jpg",
                caption: caption);

            TempData["Alert"] = _alertService.ShowAlert(Services.Enums.SweetAlertIcon.success, "پیغام موفقیت آمیز", "اطلاعات با موفقیت برای هیئت مدیره ارسال شد.");
            return RedirectToAction(nameof(DailyWahouseHandling));
        }

        #endregion
    }
}
