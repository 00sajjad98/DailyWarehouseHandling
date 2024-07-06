namespace DailyWarehouseHandling.Domain.Models.Common
{
    public class BaseEntity
    {
        public string Id { get; set; } = null!;
        public DateTime DateCreated { get; set; }

        public DateTime DateModified { get; set; }

        public bool IsHide { get; set; }

        public DateTime DateOfHiding { get; set; }

        public string? FirstExtraProperty { get; set; }

        public string? SecondExtraProperty { get; set; }

        public string? ThirdExtraProperty { get; set; }

        public string? FourthExtraProperty { get; set; }

        public string? FifthExtraProperty { get; set; }
    }
}
