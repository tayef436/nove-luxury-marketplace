namespace Nove.Models
{
    /// <summary>All the optional criteria of the Browse screen. A null means "do not filter on this".</summary>
    public class ProductFilter
    {
        public string Keyword { get; set; }
        public int? CategoryId { get; set; }
        public int? ShopId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool InStockOnly { get; set; }
        public bool OffersOnly { get; set; }
        public decimal? MinRating { get; set; }
        public bool ApprovedShopsOnly { get; set; } = true;
    }
}
