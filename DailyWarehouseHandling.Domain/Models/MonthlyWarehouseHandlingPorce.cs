using DailyWarehouseHandling.Domain.Models.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DailyWarehouseHandling.Domain.Models
{
    public class MonthlyWarehouseHandlingPorce:BaseEntity
    {
        #region Ctor

        public MonthlyWarehouseHandlingPorce()
        {
            MonthlyWarehouseHandlingDetails = new HashSet<MonthlyWarehouseHandlingDetail>();
        }

        #endregion

        #region Properties

        [Display(Name = "عنوان")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MinLength(2, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
        [MaxLength(100, ErrorMessage = "شما بیشتر از حد مجاز کاراکتر وارد کرده اید")]
        public string Title { get; set; }


        [Display(Name = "نهایی شده؟")]
        public bool IsFinally { get; set; }


        [Display(Name = "شروع تاریخ :")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MinLength(2, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
        [MaxLength(100, ErrorMessage = "شما بیشتر از حد مجاز کاراکتر وارد کرده اید")]
        public string StartDate { get; set; }


        [Display(Name = "پایان تاریخ")]
        public string EndDate { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(MonthlyWarehouseHandlingDetail.MonthlyWarehouseHandlingPorce))]
        public virtual ICollection<MonthlyWarehouseHandlingDetail> MonthlyWarehouseHandlingDetails { get; set; }

        #endregion
    }
}
