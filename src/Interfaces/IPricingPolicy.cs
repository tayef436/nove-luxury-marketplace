namespace Nove.Interfaces
{
    public interface IPricingPolicy
    {
        /// <summary>Price after any active offer.</summary>
        decimal UnitPrice(decimal listPrice, int discountPercent);

        /// <summary>Nove's commission on a line subtotal.</summary>
        decimal Commission(decimal subtotal, decimal ratePercent);
    }
}
