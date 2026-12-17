namespace Nove.Models
{
    public class CartItem
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public int ShopId { get; set; }
        public decimal ListPrice { get; set; }
        public decimal UnitPrice { get; set; }       // after any active offer
        public int DiscountPercent { get; set; }
        public int Stock { get; set; }
        public decimal CommissionRate { get; set; }
        public int Quantity { get; set; }

        public decimal LineTotal { get { return UnitPrice * Quantity; } }
    }
}
