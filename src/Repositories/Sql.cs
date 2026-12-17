namespace Nove.Repositories
{
    /// <summary>SQL fragments reused by several repositories (fixed text only - values always travel as parameters).</summary>
    internal static class Sql
    {
        /// <summary>Best active offer for the product today (alias: ofr). Requires alias p for Products.</summary>
        public const string OfferApply =
            "OUTER APPLY (SELECT TOP 1 o.DiscountPercent FROM Offers o " +
            "WHERE o.ProductId = p.ProductId AND CAST(GETDATE() AS DATE) BETWEEN o.StartDate AND o.EndDate " +
            "ORDER BY o.DiscountPercent DESC) ofr ";

        public const string EffectivePrice =
            "CAST(p.Price * (100 - ISNULL(ofr.DiscountPercent, 0)) / 100.0 AS DECIMAL(12,2))";

        public const string RatingApply =
            "OUTER APPLY (SELECT CAST(AVG(CAST(r.Rating AS DECIMAL(3,2))) AS DECIMAL(3,2)) AS AvgRating, COUNT(*) AS Cnt " +
            "FROM Reviews r WHERE r.ProductId = p.ProductId) rv ";
    }
}
