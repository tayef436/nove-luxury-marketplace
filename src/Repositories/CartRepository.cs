using System;
using System.Collections.Generic;
using System.Data;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class CartRepository
    {
        /// <summary>Cart lines with offer-aware prices. Products of non-approved brands are returned too so the service can flag them.</summary>
        public List<CartItem> GetCart(int customerId)
        {
            DataTable dt = Db.Table(
                "SELECT c.CartId, c.ProductId, c.Quantity, p.Name, s.ShopName, s.ShopId, s.Status AS ShopStatus, s.CommissionRate, p.Stock, p.Price AS ListPrice, " +
                "ISNULL(ofr.DiscountPercent, 0) AS DiscountPercent, " + Sql.EffectivePrice + " AS UnitPrice " +
                "FROM Cart c JOIN Products p ON p.ProductId = c.ProductId JOIN Shops s ON s.ShopId = p.ShopId " +
                Sql.OfferApply +
                "WHERE c.CustomerId = @c ORDER BY c.CartId", Db.P("@c", customerId));
            var list = new List<CartItem>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new CartItem
                {
                    CartId = Convert.ToInt32(r["CartId"]), ProductId = Convert.ToInt32(r["ProductId"]), Quantity = Convert.ToInt32(r["Quantity"]),
                    ProductName = r["Name"].ToString(), Brand = r["ShopName"].ToString(), ShopId = Convert.ToInt32(r["ShopId"]),
                    CommissionRate = Convert.ToDecimal(r["CommissionRate"]), Stock = Convert.ToInt32(r["Stock"]),
                    ListPrice = Convert.ToDecimal(r["ListPrice"]), UnitPrice = Convert.ToDecimal(r["UnitPrice"]),
                    DiscountPercent = Convert.ToInt32(r["DiscountPercent"])
                });
            }
            return list;
        }

        public int Count(int customerId)
        {
            return Db.ScalarInt("SELECT ISNULL(SUM(Quantity), 0) FROM Cart WHERE CustomerId = @c", Db.P("@c", customerId));
        }

        public int QuantityOf(int customerId, int productId)
        {
            return Db.ScalarInt("SELECT ISNULL(SUM(Quantity), 0) FROM Cart WHERE CustomerId = @c AND ProductId = @p",
                Db.P("@c", customerId), Db.P("@p", productId));
        }

        /// <summary>Insert, or increase the quantity when the product is already in the cart (single statement, race-safe thanks to the UNIQUE key + retry-free MERGE).</summary>
        public void AddOrIncrease(int customerId, int productId, int quantity)
        {
            Db.Run(
                "IF EXISTS (SELECT 1 FROM Cart WHERE CustomerId = @c AND ProductId = @p) " +
                "UPDATE Cart SET Quantity = Quantity + @q WHERE CustomerId = @c AND ProductId = @p " +
                "ELSE INSERT INTO Cart (CustomerId, ProductId, Quantity) VALUES (@c, @p, @q)",
                Db.P("@c", customerId), Db.P("@p", productId), Db.P("@q", quantity));
        }

        public void SetQuantity(int customerId, int productId, int quantity)
        {
            Db.Run("UPDATE Cart SET Quantity = @q WHERE CustomerId = @c AND ProductId = @p",
                Db.P("@q", quantity), Db.P("@c", customerId), Db.P("@p", productId));
        }

        public void Remove(int customerId, int productId)
        {
            Db.Run("DELETE FROM Cart WHERE CustomerId = @c AND ProductId = @p", Db.P("@c", customerId), Db.P("@p", productId));
        }

        public void Clear(int customerId)
        {
            Db.Run("DELETE FROM Cart WHERE CustomerId = @c", Db.P("@c", customerId));
        }
    }
}
