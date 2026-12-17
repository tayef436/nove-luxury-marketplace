using System;
using System.Data;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class ShopRepository : BaseRepository<Shop>
    {
        protected override string SelectSql
        {
            get
            {
                return "SELECT s.ShopId, s.OwnerId, u.FullName AS OwnerName, s.ShopName, s.Address, s.Status, s.CommissionRate " +
                       "FROM Shops s JOIN Users u ON u.UserId = s.OwnerId";
            }
        }
        protected override string KeyColumn { get { return "s.ShopId"; } }
        protected override string OrderBy { get { return "ORDER BY s.ShopId"; } }

        protected override Shop Map(DataRow r)
        {
            return new Shop
            {
                ShopId = Int(r, "ShopId"), OwnerId = Int(r, "OwnerId"), OwnerName = Str(r, "OwnerName"), ShopName = Str(r, "ShopName"),
                Address = Str(r, "Address"), Status = Str(r, "Status"), CommissionRate = Dec(r, "CommissionRate")
            };
        }

        /// <summary>Manage Brands grid with product count and average rating.</summary>
        public DataTable BrandGrid(string text, string status)
        {
            return Db.Table(
                "SELECT s.ShopId, s.ShopName AS Brand, u.FullName AS Owner, s.Status, s.CommissionRate AS [Commission %], " +
                "(SELECT COUNT(*) FROM Products p WHERE p.ShopId = s.ShopId) AS Products, " +
                "(SELECT CAST(AVG(CAST(r.Rating AS DECIMAL(3,2))) AS DECIMAL(3,2)) FROM Reviews r JOIN Products p ON p.ProductId = r.ProductId WHERE p.ShopId = s.ShopId) AS AvgRating " +
                "FROM Shops s JOIN Users u ON u.UserId = s.OwnerId " +
                "WHERE (s.ShopName LIKE '%' + @t + '%' OR u.FullName LIKE '%' + @t + '%') AND (@st IS NULL OR s.Status = @st) ORDER BY s.ShopId",
                Db.P("@t", text ?? ""), Db.P("@st", status));
        }

        /// <summary>Approved brands whose average rating is below 2.5 (suspended brands are already dealt with).</summary>
        public DataTable LowRated()
        {
            return Db.Table(
                "SELECT s.ShopId, s.ShopName, COUNT(r.ReviewId) AS ReviewCount, CAST(AVG(CAST(r.Rating AS DECIMAL(3,2))) AS DECIMAL(3,2)) AS AvgRating " +
                "FROM Shops s JOIN Products p ON p.ShopId = s.ShopId JOIN Reviews r ON r.ProductId = p.ProductId " +
                "WHERE s.Status = 'Approved' GROUP BY s.ShopId, s.ShopName HAVING AVG(CAST(r.Rating AS DECIMAL(3,2))) < 2.5");
        }

        public bool SetStatus(int shopId, string status)
        {
            return Db.Run("UPDATE Shops SET Status = @s WHERE ShopId = @id", Db.P("@s", status), Db.P("@id", shopId)) > 0;
        }

        public bool SetCommission(int shopId, decimal rate)
        {
            if (rate < 0 || rate > 100) throw new NoveException("Commission must be between 0 and 100 %.");
            return Db.Run("UPDATE Shops SET CommissionRate = @r WHERE ShopId = @id", Db.P("@r", rate), Db.P("@id", shopId)) > 0;
        }

        public Shop GetByOwner(int ownerId)
        {
            DataTable dt = Db.Table(SelectSql + " WHERE s.OwnerId = @o", Db.P("@o", ownerId));
            return dt.Rows.Count == 0 ? null : Map(dt.Rows[0]);
        }

        public override int Add(Shop s) { throw new NotSupportedException("Brands are created through registration (UserRepository.CreateBrandOwner)."); }

        /// <summary>Brand owner edits own brand name and address.</summary>
        public override bool Update(Shop s)
        {
            if (Db.ScalarInt("SELECT COUNT(*) FROM Shops WHERE ShopName = @n AND ShopId <> @id", Db.P("@n", s.ShopName), Db.P("@id", s.ShopId)) > 0)
                throw new NoveException("Another brand already uses the name \"" + s.ShopName + "\".");
            return Db.Run("UPDATE Shops SET ShopName = @n, Address = @a WHERE ShopId = @id",
                Db.P("@n", s.ShopName), Db.P("@a", s.Address), Db.P("@id", s.ShopId)) > 0;
        }

        /// <summary>
        /// Deletes the brand, its products, offers, reviews, cart lines and the owner account in ONE transaction.
        /// A brand that already has orders is part of the sales history, so it must be suspended instead.
        /// </summary>
        public override bool Delete(int shopId)
        {
            using (var s = new DbSession())
            {
                int orders = Convert.ToInt32(s.Scalar(
                    "SELECT COUNT(*) FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId WHERE p.ShopId = @id", Db.P("@id", shopId)));
                if (orders > 0) throw new NoveException("This brand already has orders, so it cannot be deleted. Suspend it instead.");

                object owner = s.Scalar("SELECT OwnerId FROM Shops WHERE ShopId = @id", Db.P("@id", shopId));
                if (owner == null) return false;

                s.Begin();
                string inShop = "ProductId IN (SELECT ProductId FROM Products WHERE ShopId = @id)";
                s.Run("DELETE FROM Offers  WHERE " + inShop, Db.P("@id", shopId));
                s.Run("DELETE FROM Reviews WHERE " + inShop, Db.P("@id", shopId));
                s.Run("DELETE FROM Cart    WHERE " + inShop, Db.P("@id", shopId));
                s.Run("DELETE FROM Products WHERE ShopId = @id", Db.P("@id", shopId));
                s.Run("DELETE FROM Shops WHERE ShopId = @id", Db.P("@id", shopId));
                s.Run("DELETE FROM Users WHERE UserId = @u AND UserType = 'Admin'", Db.P("@u", owner));
                s.Commit();
                return true;
            }
        }
    }
}
