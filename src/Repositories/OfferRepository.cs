using System;
using System.Data;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class OfferRepository : BaseRepository<Offer>
    {
        protected override string SelectSql
        {
            get
            {
                return "SELECT o.OfferId, o.ProductId, p.Name, p.Price, o.DiscountPercent, o.StartDate, o.EndDate " +
                       "FROM Offers o JOIN Products p ON p.ProductId = o.ProductId";
            }
        }
        protected override string KeyColumn { get { return "o.OfferId"; } }
        protected override string OrderBy { get { return "ORDER BY o.EndDate DESC"; } }

        protected override Offer Map(DataRow r)
        {
            return new Offer
            {
                OfferId = Int(r, "OfferId"), ProductId = Int(r, "ProductId"), ProductName = Str(r, "Name"), ProductPrice = Dec(r, "Price"),
                DiscountPercent = Int(r, "DiscountPercent"), StartDate = Date(r, "StartDate"), EndDate = Date(r, "EndDate")
            };
        }

        /// <summary>Admin "Manage Offers" grid (own shop only).</summary>
        public DataTable ForShop(int shopId)
        {
            return Db.Table(
                "SELECT o.OfferId, p.Name AS Product, o.DiscountPercent AS [Discount %], o.StartDate, o.EndDate, " +
                "CASE WHEN CAST(GETDATE() AS DATE) < o.StartDate THEN 'Upcoming' WHEN CAST(GETDATE() AS DATE) > o.EndDate THEN 'Expired' ELSE 'Active' END AS Status, " +
                "CAST(p.Price * (100 - o.DiscountPercent) / 100.0 AS DECIMAL(12,2)) AS OfferPrice " +
                "FROM Offers o JOIN Products p ON p.ProductId = o.ProductId WHERE p.ShopId = @s ORDER BY o.EndDate DESC, o.OfferId DESC",
                Db.P("@s", shopId));
        }

        private static void CheckDates(Offer o)
        {
            if (o.EndDate.Date < o.StartDate.Date) throw new NoveException("The end date cannot be before the start date.");
            if (o.EndDate.Date < DateTime.Today) throw new NoveException("The end date is already in the past.");
        }

        private static void CheckOverlap(Offer o, int ignoreOfferId)
        {
            int clash = Db.ScalarInt(
                "SELECT COUNT(*) FROM Offers WHERE ProductId = @p AND OfferId <> @id AND StartDate <= @e AND EndDate >= @s",
                Db.P("@p", o.ProductId), Db.P("@id", ignoreOfferId), Db.P("@e", o.EndDate.Date), Db.P("@s", o.StartDate.Date));
            if (clash > 0) throw new NoveException("This product already has an offer in that period. Change the dates or edit the existing offer.");
        }

        /// <summary>Adds an offer only for a product that belongs to the given shop.</summary>
        public int AddForShop(Offer o, int shopId)
        {
            CheckDates(o);
            if (Db.ScalarInt("SELECT COUNT(*) FROM Products WHERE ProductId = @p AND ShopId = @s", Db.P("@p", o.ProductId), Db.P("@s", shopId)) == 0)
                throw new NoveException("You can only create offers for your own products.");
            CheckOverlap(o, 0);
            return Add(o);
        }

        public override int Add(Offer o)
        {
            return Convert.ToInt32(Db.Scalar(
                "INSERT INTO Offers (ProductId, DiscountPercent, StartDate, EndDate) VALUES (@p, @d, @s, @e); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@p", o.ProductId), Db.P("@d", o.DiscountPercent), Db.P("@s", o.StartDate.Date), Db.P("@e", o.EndDate.Date)));
        }

        public bool UpdateForShop(Offer o, int shopId)
        {
            CheckDates(o);
            if (Db.ScalarInt("SELECT COUNT(*) FROM Products WHERE ProductId = @p AND ShopId = @s",
                    Db.P("@p", o.ProductId), Db.P("@s", shopId)) == 0)
                throw new NoveException("You can only create offers for your own products.");
            CheckOverlap(o, o.OfferId);
            return Db.Run(
                "UPDATE o SET o.ProductId = @p, o.DiscountPercent = @d, o.StartDate = @s, o.EndDate = @e " +
                "FROM Offers o JOIN Products p ON p.ProductId = o.ProductId " +
                "WHERE o.OfferId = @id AND p.ShopId = @shop",
                Db.P("@p", o.ProductId), Db.P("@d", o.DiscountPercent), Db.P("@s", o.StartDate.Date),
                Db.P("@e", o.EndDate.Date), Db.P("@id", o.OfferId), Db.P("@shop", shopId)) > 0;
        }

        public override bool Update(Offer o)
        {
            return Db.Run("UPDATE Offers SET DiscountPercent = @d, StartDate = @s, EndDate = @e WHERE OfferId = @id",
                Db.P("@d", o.DiscountPercent), Db.P("@s", o.StartDate.Date), Db.P("@e", o.EndDate.Date), Db.P("@id", o.OfferId)) > 0;
        }

        public override bool Delete(int id)
        {
            return Db.Run("DELETE FROM Offers WHERE OfferId = @id", Db.P("@id", id)) > 0;
        }

        public bool DeleteForShop(int offerId, int shopId)
        {
            return Db.Run("DELETE o FROM Offers o JOIN Products p ON p.ProductId = o.ProductId WHERE o.OfferId = @id AND p.ShopId = @s",
                Db.P("@id", offerId), Db.P("@s", shopId)) > 0;
        }
    }
}
