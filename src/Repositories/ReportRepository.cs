using System;
using System.Data;
using Nove.DataAccess;

namespace Nove.Repositories
{
    public class ReportRepository
    {
        /// <summary>Platform totals. from/to are optional date bounds (inclusive).</summary>
        public DataRow PlatformTotals(DateTime? from, DateTime? to)
        {
            DataTable dt = Db.Table(
                "SELECT COUNT(DISTINCT oi.OrderId) AS TotalOrders, ISNULL(SUM(oi.Subtotal), 0) AS TotalRevenue, ISNULL(SUM(oi.CommissionAmount), 0) AS TotalCommission " +
                "FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId " +
                "WHERE (@f IS NULL OR o.OrderDate >= @f) AND (@t IS NULL OR o.OrderDate < DATEADD(DAY, 1, @t))",
                Db.P("@f", from), Db.P("@t", to));
            return dt.Rows[0];
        }

        public DataRow PlatformCounts()
        {
            return Db.Table(
                "SELECT (SELECT COUNT(*) FROM Shops WHERE Status = 'Approved') AS ActiveBrands, " +
                "(SELECT COUNT(*) FROM Shops WHERE Status = 'Pending') AS PendingBrands, " +
                "(SELECT COUNT(*) FROM Users WHERE UserType = 'Customer') AS Customers, " +
                "(SELECT COUNT(*) FROM Products) AS Products").Rows[0];
        }

        /// <summary>Sales & Commission Report: one row per brand in the period.</summary>
        public DataTable ShopEarnings(DateTime? from, DateTime? to)
        {
            return Db.Table(
                "SELECT s.ShopName AS Brand, COUNT(DISTINCT oi.OrderId) AS Orders, ISNULL(SUM(oi.Quantity), 0) AS Units, " +
                "ISNULL(SUM(oi.Subtotal), 0) AS Sales, ISNULL(SUM(oi.CommissionAmount), 0) AS Commission, " +
                "ISNULL(SUM(oi.Subtotal - oi.CommissionAmount), 0) AS BrandEarnings " +
                "FROM Shops s JOIN Products p ON p.ShopId = s.ShopId " +
                "JOIN OrderItems oi ON oi.ProductId = p.ProductId JOIN Orders o ON o.OrderId = oi.OrderId " +
                "WHERE (@f IS NULL OR o.OrderDate >= @f) AND (@t IS NULL OR o.OrderDate < DATEADD(DAY, 1, @t)) " +
                "GROUP BY s.ShopName ORDER BY Sales DESC",
                Db.P("@f", from), Db.P("@t", to));
        }

        /// <summary>Monthly sales for the bar chart. shopId null = whole platform.</summary>
        public DataTable Monthly(int? shopId)
        {
            return Db.Table(
                "SELECT CONVERT(VARCHAR(7), o.OrderDate, 120) AS Period, SUM(oi.Subtotal) AS Sales, SUM(oi.CommissionAmount) AS Commission " +
                "FROM Orders o JOIN OrderItems oi ON oi.OrderId = o.OrderId JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE (@s IS NULL OR p.ShopId = @s) GROUP BY CONVERT(VARCHAR(7), o.OrderDate, 120) ORDER BY Period",
                Db.P("@s", shopId));
        }

        /// <summary>Weekly sales (weeks start on Monday). Period = the Monday of that week.</summary>
        public DataTable Weekly(int? shopId)
        {
            return Db.Table(
                "SELECT DATEADD(DAY, (DATEDIFF(DAY, '19000101', o.OrderDate) / 7) * 7, '19000101') AS Period, SUM(oi.Subtotal) AS Sales, SUM(oi.CommissionAmount) AS Commission " +
                "FROM Orders o JOIN OrderItems oi ON oi.OrderId = o.OrderId JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE (@s IS NULL OR p.ShopId = @s) " +
                "GROUP BY DATEADD(DAY, (DATEDIFF(DAY, '19000101', o.OrderDate) / 7) * 7, '19000101') ORDER BY Period",
                Db.P("@s", shopId));
        }

        public DataRow ShopTotals(int shopId, DateTime? from, DateTime? to)
        {
            return Db.Table(
                "SELECT COUNT(DISTINCT oi.OrderId) AS Orders, ISNULL(SUM(oi.Quantity), 0) AS Units, ISNULL(SUM(oi.Subtotal), 0) AS Sales, " +
                "ISNULL(SUM(oi.CommissionAmount), 0) AS Commission, ISNULL(SUM(oi.Subtotal - oi.CommissionAmount), 0) AS Earnings " +
                "FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE p.ShopId = @s AND (@f IS NULL OR o.OrderDate >= @f) AND (@t IS NULL OR o.OrderDate < DATEADD(DAY, 1, @t))",
                Db.P("@s", shopId), Db.P("@f", from), Db.P("@t", to)).Rows[0];
        }

        /// <summary>Admin "Sales & Earnings" detail grid.</summary>
        public DataTable ShopSalesDetail(int shopId, DateTime? from, DateTime? to)
        {
            return Db.Table(
                "SELECT o.OrderId, o.OrderDate, u.FullName AS Buyer, p.Name AS Product, oi.Quantity, oi.UnitPrice, oi.Subtotal, " +
                "oi.CommissionAmount AS Commission, oi.Subtotal - oi.CommissionAmount AS Earnings " +
                "FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId JOIN Users u ON u.UserId = o.CustomerId JOIN Products p ON p.ProductId = oi.ProductId " +
                "WHERE p.ShopId = @s AND (@f IS NULL OR o.OrderDate >= @f) AND (@t IS NULL OR o.OrderDate < DATEADD(DAY, 1, @t)) " +
                "ORDER BY o.OrderDate DESC, o.OrderId DESC",
                Db.P("@s", shopId), Db.P("@f", from), Db.P("@t", to));
        }
    }
}
