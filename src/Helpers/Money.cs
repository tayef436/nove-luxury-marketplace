using System.Globalization;

namespace Nove.Helpers
{
    public static class Money
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        /// <summary>1850000 -> "1,850,000"</summary>
        public static string Format(decimal amount)
        {
            return amount.ToString("N0", Inv);
        }

        /// <summary>Overload that adds the currency code: "BDT 185,000".</summary>
        public static string Format(decimal amount, bool withCurrency)
        {
            return withCurrency ? "BDT " + Format(amount) : Format(amount);
        }

        /// <summary>Short form for charts: 1,779,000 -> "1,779k".</summary>
        public static string Short(decimal amount)
        {
            return (amount / 1000m).ToString("N0", Inv) + "k";
        }
    }
}
