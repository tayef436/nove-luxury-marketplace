using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class ProductRepository : BaseRepository<Product>
    {
        protected override string SelectSql
        {
            get
            {
                return "SELECT p.ProductId, p.ShopId, p.CategoryId, p.Name, p.Price, p.Stock, p.MinStock, p.Description, p.ImagePath, p.AuthCertNo, " +
                       "s.ShopName, c.CategoryName, ISNULL(ofr.DiscountPercent, 0) AS DiscountPercent, " +
                       "ISNULL(rv.AvgRating, 0) AS AvgRating, ISNULL(rv.Cnt, 0) AS ReviewCount " +
                       "FROM Products p JOIN Shops s ON s.ShopId = p.ShopId JOIN Categories c ON c.CategoryId = p.CategoryId " +
                       Sql.OfferApply + Sql.RatingApply;
            }
        }
        protected override string KeyColumn { get { return "p.ProductId"; } }
        protected override string OrderBy { get { return "ORDER BY p.ProductId"; } }

        protected override Product Map(DataRow r)
        {
            return new Product
            {
                ProductId = Int(r, "ProductId"), ShopId = Int(r, "ShopId"), CategoryId = Int(r, "CategoryId"),
                Name = Str(r, "Name"), Price = Dec(r, "Price"), Stock = Int(r, "Stock"), MinStock = Int(r, "MinStock"),
                Description = Str(r, "Description"), ImagePath = Str(r, "ImagePath"), AuthCertNo = Str(r, "AuthCertNo"),
                ShopName = Str(r, "ShopName"), CategoryName = Str(r, "CategoryName"),
                DiscountPercent = Int(r, "DiscountPercent"), AvgRating = Dec(r, "AvgRating"), ReviewCount = Int(r, "ReviewCount")
            };
        }

        // ---------- OVERLOADED search (compile-time polymorphism) ----------

        /// <summary>Keyword search over name and description (approved brands only).</summary>
        public DataTable Search(string keyword)
        {
            return Search(new ProductFilter { Keyword = keyword });
        }

        /// <summary>Browse screen: any combination of filters. Values are parameters; only fixed text is concatenated.</summary>
        public DataTable Search(ProductFilter f)
        {
            var sb = new StringBuilder();
            sb.Append("SELECT p.ProductId, p.Name, s.ShopName AS Brand, c.CategoryName AS Category, p.Price, ");
            sb.Append(Sql.EffectivePrice).Append(" AS OfferPrice, ISNULL(ofr.DiscountPercent, 0) AS DiscountPercent, ");
            sb.Append("p.Stock, ISNULL(rv.AvgRating, 0) AS AvgRating, ISNULL(rv.Cnt, 0) AS ReviewCount ");
            sb.Append("FROM Products p JOIN Shops s ON s.ShopId = p.ShopId JOIN Categories c ON c.CategoryId = p.CategoryId ");
            sb.Append(Sql.OfferApply).Append(Sql.RatingApply);
            sb.Append("WHERE 1 = 1 ");

            var ps = new List<SqlParameter>();
            if (f.ApprovedShopsOnly) sb.Append("AND s.Status = 'Approved' ");
            if (!string.IsNullOrWhiteSpace(f.Keyword))
            {
                sb.Append("AND (p.Name LIKE '%' + @kw + '%' OR p.Description LIKE '%' + @kw + '%' OR s.ShopName LIKE '%' + @kw + '%') ");
                ps.Add(Db.P("@kw", f.Keyword.Trim()));
            }
            if (f.CategoryId.HasValue) { sb.Append("AND p.CategoryId = @cat "); ps.Add(Db.P("@cat", f.CategoryId.Value)); }
            if (f.ShopId.HasValue) { sb.Append("AND p.ShopId = @shop "); ps.Add(Db.P("@shop", f.ShopId.Value)); }
            if (f.MinPrice.HasValue) { sb.Append("AND " + Sql.EffectivePrice + " >= @minp "); ps.Add(Db.P("@minp", f.MinPrice.Value)); }
            if (f.MaxPrice.HasValue) { sb.Append("AND " + Sql.EffectivePrice + " <= @maxp "); ps.Add(Db.P("@maxp", f.MaxPrice.Value)); }
            if (f.InStockOnly) sb.Append("AND p.Stock > 0 ");
            if (f.OffersOnly) sb.Append("AND ofr.DiscountPercent IS NOT NULL ");
            if (f.MinRating.HasValue) { sb.Append("AND ISNULL(rv.AvgRating, 0) >= @minr "); ps.Add(Db.P("@minr", f.MinRating.Value)); }
            sb.Append("ORDER BY p.Name");
            return Db.Table(sb.ToString(), ps.ToArray());
        }

        /// <summary>Product Management grid: own shop only (optional text and category filter).</summary>
        public DataTable ForShop(int shopId, string keyword, int? categoryId)
        {
            return Db.Table(
                "SELECT p.ProductId, 'P' + CAST(100 + p.ProductId AS VARCHAR(10)) AS Code, p.Name, p.CategoryId, c.CategoryName AS Category, p.Price, p.Stock, p.MinStock, " +
                "p.Description, ISNULL(p.AuthCertNo, '') AS AuthCertNo " +
                "FROM Products p JOIN Categories c ON c.CategoryId = p.CategoryId " +
                "WHERE p.ShopId = @shop AND (p.Name LIKE '%' + @kw + '%' OR c.CategoryName LIKE '%' + @kw + '%') AND (@cat IS NULL OR p.CategoryId = @cat) ORDER BY p.ProductId",
                Db.P("@shop", shopId), Db.P("@kw", keyword ?? ""), Db.P("@cat", categoryId));
        }

        public override int Add(Product p)
        {
            return Convert.ToInt32(Db.Scalar(
                "INSERT INTO Products (ShopId, CategoryId, Name, Price, Stock, MinStock, Description, ImagePath, AuthCertNo) " +
                "VALUES (@shop, @cat, @n, @pr, @st, @min, @d, @img, @cert); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                Db.P("@shop", p.ShopId), Db.P("@cat", p.CategoryId), Db.P("@n", p.Name), Db.P("@pr", p.Price),
                Db.P("@st", p.Stock), Db.P("@min", p.MinStock), Db.P("@d", p.Description), Db.P("@img", p.ImagePath), Db.P("@cert", p.AuthCertNo)));
        }

        /// <summary>The ShopId in the WHERE clause is the data-isolation rule: an Admin can only change own products.</summary>
        public override bool Update(Product p)
        {
            return Db.Run(
                "UPDATE Products SET CategoryId = @cat, Name = @n, Price = @pr, Stock = @st, MinStock = @min, Description = @d, AuthCertNo = @cert " +
                "WHERE ProductId = @id AND ShopId = @shop",
                Db.P("@cat", p.CategoryId), Db.P("@n", p.Name), Db.P("@pr", p.Price), Db.P("@st", p.Stock), Db.P("@min", p.MinStock),
                Db.P("@d", p.Description), Db.P("@cert", p.AuthCertNo), Db.P("@id", p.ProductId), Db.P("@shop", p.ShopId)) > 0;
        }

        public bool Restock(int productId, int shopId, int quantity)
        {
            if (quantity <= 0) throw new NoveException("Restock quantity must be at least 1.");
            return Db.Run("UPDATE Products SET Stock = Stock + @q WHERE ProductId = @id AND ShopId = @shop",
                Db.P("@q", quantity), Db.P("@id", productId), Db.P("@shop", shopId)) > 0;
        }

        /// <summary>A product that has been ordered is part of the sales history and cannot be removed.</summary>
        public override bool Delete(int id)
        {
            if (Db.ScalarInt("SELECT COUNT(*) FROM OrderItems WHERE ProductId = @id", Db.P("@id", id)) > 0)
                throw new NoveException("This product already has orders, so it cannot be deleted. Set its stock to 0 instead.");
            using (var s = new DbSession())
            {
                s.Begin();
                s.Run("DELETE FROM Offers  WHERE ProductId = @id", Db.P("@id", id));
                s.Run("DELETE FROM Reviews WHERE ProductId = @id", Db.P("@id", id));
                s.Run("DELETE FROM Cart    WHERE ProductId = @id", Db.P("@id", id));
                int n = s.Run("DELETE FROM Products WHERE ProductId = @id", Db.P("@id", id));
                s.Commit();
                return n > 0;
            }
        }

        public bool Delete(int id, int shopId)
        {
            if (Db.ScalarInt("SELECT COUNT(*) FROM Products WHERE ProductId = @id AND ShopId = @s", Db.P("@id", id), Db.P("@s", shopId)) == 0)
                throw new NoveException("You can only delete products of your own brand.");
            return Delete(id);
        }

        /// <summary>Inventory screen: sold vs left per product (own shop).</summary>
        public DataTable Inventory(int shopId)
        {
            return Db.Table(
                "SELECT p.ProductId, 'P' + CAST(100 + p.ProductId AS VARCHAR(10)) AS Code, p.Name, ISNULL(SUM(oi.Quantity), 0) AS Sold, p.Stock AS InStock, p.MinStock, " +
                "CASE WHEN p.Stock < p.MinStock THEN 'LOW STOCK' ELSE 'OK' END AS StockState " +
                "FROM Products p LEFT JOIN OrderItems oi ON oi.ProductId = p.ProductId " +
                "WHERE p.ShopId = @shop GROUP BY p.ProductId, p.Name, p.Stock, p.MinStock ORDER BY p.ProductId",
                Db.P("@shop", shopId));
        }

        public DataTable LowStock(int shopId)
        {
            return Db.Table("SELECT ProductId, Name, Stock, MinStock FROM Products WHERE ShopId = @shop AND Stock < MinStock ORDER BY Stock",
                Db.P("@shop", shopId));
        }
    }
}
