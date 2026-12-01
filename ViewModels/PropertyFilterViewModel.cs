using System.ComponentModel.DataAnnotations;

namespace RealEstate.ViewModels
{
    public class PropertyFilterViewModel
    {
        public string? Keyword { get; set; }

        public int? CategoryId { get; set; }

        public string? Province { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinArea { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxArea { get; set; }

        public string? SortBy { get; set; }

        public int Page { get; set; } = 1;
    }
}
