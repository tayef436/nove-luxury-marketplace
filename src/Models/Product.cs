using Nove.DataAccess;
using Nove.Helpers;

namespace Nove.Models
{
    public class Product
    {
        private string _name;
        private decimal _price;
        private int _stock;
        private int _minStock = 5;
        private string _description;
        private string _cert;

        public int ProductId { get; set; }
        public int ShopId { get; set; }
        public int CategoryId { get; set; }
        public string ImagePath { get; set; }

        // read-only extras that come from JOINs
        public string ShopName { get; set; }
        public string CategoryName { get; set; }
        public int DiscountPercent { get; set; }
        public decimal AvgRating { get; set; }
        public int ReviewCount { get; set; }

        public string Name
        {
            get { return _name; }
            set
            {
                if (!Validator.HasText(value, 150)) throw new NoveException("Product name is required (max 150 characters).");
                _name = value.Trim();
            }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value <= 0) throw new NoveException("Price must be greater than 0.");
                if (value > 9999999999m) throw new NoveException("Price is too large.");
                _price = value;
            }
        }

        public int Stock
        {
            get { return _stock; }
            set
            {
                if (value < 0) throw new NoveException("Stock cannot be negative.");
                _stock = value;
            }
        }

        public int MinStock
        {
            get { return _minStock; }
            set
            {
                if (value < 0) throw new NoveException("Minimum stock cannot be negative.");
                _minStock = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (value != null && value.Length > 500) throw new NoveException("Description is too long (max 500 characters).");
                _description = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        public string AuthCertNo
        {
            get { return _cert; }
            set
            {
                if (value != null && value.Length > 30) throw new NoveException("Certificate number is too long (max 30 characters).");
                _cert = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
        }

        public bool IsLowStock { get { return Stock < MinStock; } }
        public bool HasOffer { get { return DiscountPercent > 0; } }
    }
}
