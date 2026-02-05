using System;

namespace TechnoSystemsRentalApp.Models
{
    public class Tariff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Category { get; set; }
        public int MonthCount { get; set; }
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public decimal? BasePrice { get; set; }
        public int UserLimit { get; set; }
        public int FreeLicense { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        // Вычисляемые свойства для подсветки
        public bool HasBigDiscount => BasePrice.HasValue && BasePrice.Value > 0 &&
                                     (BasePrice.Value - Price) / BasePrice.Value > 0.15m;

        public bool HasLowLicenses => FreeLicense < (UserLimit * 0.1);

        public bool StartsSoon => (Date - DateTime.Now).TotalDays < 7 &&
                                 (Date - DateTime.Now).TotalDays > 0;

        public decimal? DiscountPercent => BasePrice.HasValue && BasePrice.Value > 0 ?
            Math.Round((1 - Price / BasePrice.Value) * 100, 0) : (decimal?)null;
    }
}