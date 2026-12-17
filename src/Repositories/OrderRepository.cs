using System;
using System.Data;
using Nove.DataAccess;
using Nove.Models;

namespace Nove.Repositories
{
    public class OrderRepository
    {
        /// <summary>Customer "Order History" grid: one row per ordered item, with review status.</summary>
        public DataTable HistoryFor(int customerId)
        {
            return Db.Table(
                "SELECT o.OrderId, o.OrderDate, p.ProductId, p.Name AS Item, s.ShopName AS Brand, oi.Subtotal AS Total, oi.Status, " +
                "CASE WHEN r.ReviewId IS NOT NULL THEN 'Reviewed (' + CAST(r.Rating AS VARCHAR(1)) + '/5)' " +
                "WHEN oi.Status = 'Delivered' THEN 'Write Review' ELSE '-' END AS ReviewAction " +
                "FROM Orders o JOIN OrderItems oi ON oi.OrderId = o.OrderId JOIN Products p ON p.ProductId = oi.ProductId " +
                "JOIN Shops s ON s.ShopId = p.ShopId LEFT JOIN Reviews r ON r.CustomerId = o.CustomerId AND r.ProductId = oi.ProductId " +
                "WHERE o.CustomerId = @c ORDER BY o.OrderDate DESC, o.OrderId DESC", Db.P("@c", customerId));
        }

        /// <summary>One order with all its items (for the invoice). customerId guards against opening someone else's invoice.</summary>
        public Order GetOrder(int orderId, int customerId)
        {
            DataTable h = Db.Table(
                "SELECT o.OrderId, o.CustomerId, o.OrderDate, o.TotalAmount, o.PaymentMethod, o.DeliveryAddress, o.TransactionId, " +
                "u.FullName, u.Email, u.Phone FROM Orders o JOIN Users u ON u.UserId = o.CustomerId " +
                "WHERE o.OrderId = @o AND o.CustomerId = @c", Db.P("@o", orderId), Db.P("@c", customerId));
            if (h.Rows.Count == 0) return null;
            DataRow r = h.Rows[0];
            var order = new Order
            {
                OrderId = Convert.ToInt32(r["OrderId"]), CustomerId = Convert.ToInt32(r["CustomerId"]), OrderDate = Convert.ToDateTime(r["OrderDate"]),
                TotalAmount = Convert.ToDecimal(r["TotalAmount"]), PaymentMethod = r["PaymentMethod"].ToString(),
                DeliveryAddress = r["DeliveryAddress"].ToString(), TransactionId = r["TransactionId"] == DBNull.Value ? null : r["TransactionId"].ToString(),
                CustomerName = r["FullName"].ToString(), CustomerEmail = r["Email"].ToString(), CustomerPhone = r["Phone"] == DBNull.Value ? "" : r["Phone"].ToString()
            };
            DataTable items = Db.Table(
                "SELECT oi.OrderItemId, oi.ProductId, p.Name, s.ShopName, oi.Quantity, oi.UnitPrice, oi.Subtotal, oi.CommissionAmount, oi.Status " +
                "FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId JOIN Shops s ON s.ShopId = p.ShopId " +
                "WHERE oi.OrderId = @o ORDER BY oi.OrderItemId", Db.P("@o", orderId));
            foreach (DataRow i in items.Rows)
            {
                order.Items.Add(new OrderItem
                {
                    OrderItemId = Convert.ToInt32(i["OrderItemId"]), OrderId = orderId, ProductId = Convert.ToInt32(i["ProductId"]),
                    ProductName = i["Name"].ToString(), Brand = i["ShopName"].ToString(), Quantity = Convert.ToInt32(i["Quantity"]),
                    UnitPrice = Convert.ToDecimal(i["UnitPrice"]), Subtotal = Convert.ToDecimal(i["Subtotal"]),
                    CommissionAmount = Convert.ToDecimal(i["CommissionAmount"]), Status = i["Status"].ToString()
                });
            }
            return order;
        }

        /// <summary>Admin "Manage Orders": own brand's items only, optional status filter (null = All).</summary>
        public DataTable ForShop(int shopId, string status)
        {
            return Db.Table(
                "SELECT oi.OrderItemId, o.OrderId, o.OrderDate, u.FullName AS Customer, p.Name AS Product, oi.Quantity, oi.Subtotal, oi.Status " +
                "FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId JOIN Users u ON u.UserId = o.CustomerId " +
                "JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE p.ShopId = @s AND (@st IS NULL OR oi.Status = @st) ORDER BY o.OrderDate DESC, oi.OrderItemId DESC",
                Db.P("@s", shopId), Db.P("@st", status));
        }

        /// <summary>Processing -> Shipped -> Delivered, forward only. The ShopId check protects other brands' items.</summary>
        public void AdvanceStatus(int orderItemId, int shopId, string newStatus)
        {
            string needStatus;
            if (newStatus == "Shipped") needStatus = "Processing";
            else if (newStatus == "Delivered") needStatus = "Shipped";
            else throw new NoveException("Status can only move to Shipped or Delivered.");

            int n = Db.Run(
                "UPDATE oi SET oi.Status = @new FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE oi.OrderItemId = @id AND p.ShopId = @s AND oi.Status = @req",
                Db.P("@new", newStatus), Db.P("@id", orderItemId), Db.P("@s", shopId), Db.P("@req", needStatus));
            if (n == 0) throw new NoveException("This item is not '" + needStatus + "' any more, so it cannot be set to '" + newStatus + "'. Refresh the list.");
        }
    }
}
