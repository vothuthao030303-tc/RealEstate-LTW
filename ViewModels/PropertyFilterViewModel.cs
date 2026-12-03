using System.ComponentModel.DataAnnotations;

namespace RealEstate.ViewModels
{
    public class PropertyFilterViewModel
    {
        [StringLength(200)]
        public string? Keyword { get; set; }

        [Range(1, int.MaxValue)]
        public int? CategoryId { get; set; }

        [StringLength(200)]
        public string? Province { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinArea { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxArea { get; set; }

        [RegularExpression("^(price-asc|price-desc|area-asc|area-desc|newest)$")]
        public string? SortBy { get; set; }

        public int Page { get; set; } = 1;
    }
}
