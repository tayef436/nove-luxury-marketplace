using Nove.DataAccess;
using Nove.Helpers;

namespace Nove.Models
{
    public class Shop
    {
        private string _name;
        private decimal _commission = 10m;

        public int ShopId { get; set; }
        public int OwnerId { get; set; }
        public string OwnerName { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }

        public string ShopName
        {
            get { return _name; }
            set
            {
                if (!Validator.HasText(value, 100)) throw new NoveException("Brand name is required (max 100 characters).");
                _name = value.Trim();
            }
        }

        public override string ToString() { return ShopName; }

        public decimal CommissionRate
        {
            get { return _commission; }
            set
            {
                if (value < 0 || value > 100) throw new NoveException("Commission must be between 0 and 100 %.");
                _commission = value;
            }
        }
    }
}
