using System;
using Nove.Interfaces;

namespace Nove.Services
{
    public class OfferAwarePricing : IPricingPolicy
    {
        public decimal UnitPrice(decimal listPrice, int discountPercent)
        {
            return Math.Round(listPrice * (100 - discountPercent) / 100m, 2);
        }

        public decimal Commission(decimal subtotal, decimal ratePercent)
        {
            return Math.Round(subtotal * ratePercent / 100m, 2);
        }
    }
}
