using System;
using System.Data;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class ReviewRepository : BaseRepository<Review>
    {
        protected override string SelectSql
        {
            get
            {
                return "SELECT r.ReviewId, r.CustomerId, r.ProductId, r.Rating, r.Comment, r.ReviewDate, u.FullName AS Customer, p.Name AS Product, s.ShopName AS Brand " +
                       "FROM Reviews r JOIN Users u ON u.UserId = r.CustomerId JOIN Products p ON p.ProductId = r.ProductId JOIN Shops s ON s.ShopId = p.ShopId";
            }
        }
        protected override string KeyColumn { get { return "r.ReviewId"; } }
        protected override string OrderBy { get { return "ORDER BY r.ReviewDate DESC"; } }

        protected override Review Map(DataRow r)
        {
            return new Review
            {
                ReviewId = Int(r, "ReviewId"), CustomerId = Int(r, "CustomerId"), ProductId = Int(r, "ProductId"), Rating = Int(r, "Rating"),
                Comment = Str(r, "Comment"), ReviewDate = Date(r, "ReviewDate"), CustomerName = Str(r, "Customer"), ProductName = Str(r, "Product"), Brand = Str(r, "Brand")
            };
        }

        /// <summary>Rule: only a customer who received (Delivered) the product may review it, once.</summary>
        public override int Add(Review rv)
        {
            using (var s = new DbSession())
            {
                int delivered = Convert.ToInt32(s.Scalar(
                    "SELECT COUNT(*) FROM Orders o JOIN OrderItems oi ON oi.OrderId = o.OrderId " +
                    "WHERE o.CustomerId = @c AND oi.ProductId = @p AND oi.Status = 'Delivered'", Db.P("@c", rv.CustomerId), Db.P("@p", rv.ProductId)));
                if (delivered == 0) throw new NoveException("You can review a product only after it has been delivered to you.");
                int existing = Convert.ToInt32(s.Scalar("SELECT COUNT(*) FROM Reviews WHERE CustomerId = @c AND ProductId = @p",
                    Db.P("@c", rv.CustomerId), Db.P("@p", rv.ProductId)));
                if (existing > 0) throw new NoveException("You have already reviewed this product.");
                return Convert.ToInt32(s.Scalar(
                    "INSERT INTO Reviews (CustomerId, ProductId, Rating, Comment) VALUES (@c, @p, @r, @cm); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@c", rv.CustomerId), Db.P("@p", rv.ProductId), Db.P("@r", rv.Rating), Db.P("@cm", rv.Comment)));
            }
        }

        public override bool Update(Review r) { throw new NotSupportedException("Reviews cannot be edited; a Super Admin may delete them."); }

        public override bool Delete(int id)
        {
            return Db.Run("DELETE FROM Reviews WHERE ReviewId = @id", Db.P("@id", id)) > 0;
        }

        /// <summary>Product Details screen.</summary>
        public DataTable ForProduct(int productId)
        {
            return Db.Table(
                "SELECT u.FullName AS Reviewer, r.Rating, r.Comment, r.ReviewDate FROM Reviews r JOIN Users u ON u.UserId = r.CustomerId " +
                "WHERE r.ProductId = @p ORDER BY r.ReviewDate DESC", Db.P("@p", productId));
        }

        /// <summary>Super Admin moderation list. shopId / star range are optional filters.</summary>
        public DataTable Moderation(int? shopId, int minStars, int maxStars)
        {
            return Db.Table(
                "SELECT r.ReviewId, u.FullName AS Customer, p.Name AS Product, s.ShopName AS Brand, r.Rating, r.Comment, r.ReviewDate " +
                "FROM Reviews r JOIN Users u ON u.UserId = r.CustomerId JOIN Products p ON p.ProductId = r.ProductId JOIN Shops s ON s.ShopId = p.ShopId " +
                "WHERE r.Rating BETWEEN @lo AND @hi AND (@shop IS NULL OR s.ShopId = @shop) ORDER BY r.ReviewDate DESC",
                Db.P("@lo", minStars), Db.P("@hi", maxStars), Db.P("@shop", shopId));
        }

        /// <summary>Admin: read-only reviews of own products.</summary>
        public DataTable ForShop(int shopId)
        {
            return Db.Table(
                "SELECT p.Name AS Product, r.Rating, r.Comment, r.ReviewDate FROM Reviews r JOIN Products p ON p.ProductId = r.ProductId " +
                "WHERE p.ShopId = @s ORDER BY r.ReviewDate DESC", Db.P("@s", shopId));
        }
    }
}
