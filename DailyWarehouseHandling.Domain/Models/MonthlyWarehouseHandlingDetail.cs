using DailyWarehouseHandling.Domain.Models.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DailyWarehouseHandling.Domain.Models
{
    public class MonthlyWarehouseHandlingDetail:BaseEntity
    {
        #region Properties

        [Display(Name = "پروسه انبار گردانی")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string MonthlyWarehouseHandlingId { get; set; }


        [Display(Name = "نام محصول")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public string ProductId { get; set; }


        [Display(Name = "اول دوره")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public double FirstOfTheMonth { get; set; }


        [Display(Name = "آخر دوره")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} باید مقدار دهی شود")]
        public double EndOfTheMonth { get; set; }


        [Display(Name = "میزان ورودی")]
        public double Entrance { get; set; }


        [Display(Name = "میزان فروش")]
        public double AmountSales { get; set; }


        [Display(Name = "فروش متفرقه")]
        public double AnnonymousSales { get; set; }


        [Display(Name = "نتیجه")]
        public double Result { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(MonthlyWarehouseHandlingId))]
        [InverseProperty(nameof(DailyWarehouseHandling.Domain.Models.MonthlyWarehouseHandlingPorce.MonthlyWarehouseHandlingDetails))]
        public virtual MonthlyWarehouseHandlingPorce MonthlyWarehouseHandlingPorce { get; set; }

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(DailyWarehouseHandling.Domain.Models.Product.MonthlyWarehouseHandlingDetails))]
        public virtual Product Product { get; set; }

        #endregion
    }
}
