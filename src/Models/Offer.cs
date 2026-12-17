using System;
using Nove.DataAccess;

namespace Nove.Models
{
    public class Offer
    {
        private int _discount;
        public int OfferId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int DiscountPercent
        {
            get { return _discount; }
            set
            {
                if (value < 1 || value > 90) throw new NoveException("Discount must be between 1 and 90 %.");
                _discount = value;
            }
        }

        public string Status
        {
            get
            {
                DateTime t = DateTime.Today;
                if (t < StartDate.Date) return "Upcoming";
                if (t > EndDate.Date) return "Expired";
                return "Active";
            }
        }

        public decimal OfferPrice { get { return Math.Round(ProductPrice * (100 - DiscountPercent) / 100m, 2); } }
    }
}
