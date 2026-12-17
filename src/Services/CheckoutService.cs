using System;
using System.Data;
using System.Linq;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Interfaces;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Services
{
    public class CheckoutService
    {
        private readonly CartRepository _cart = new CartRepository();
        private readonly IPricingPolicy _pricing;

        public CheckoutService() : this(new OfferAwarePricing()) { }
        public CheckoutService(IPricingPolicy pricing) { _pricing = pricing; }

        /// <summary>
        /// Places the order in ONE transaction: Orders + OrderItems (offer-aware price, commission on the discounted subtotal),
        /// stock decrement (guarded, so it can never go below 0) and cart clearing. Returns the new order id.
        /// </summary>
        public int PlaceOrder(int customerId, string deliveryAddress, PaymentMethod payment, string paymentNumber, string transactionId)
        {
            if (!Validator.HasText(deliveryAddress, 200)) throw new NoveException("Delivery address is required (max 200 characters).");
            if (payment == null) throw new NoveException("Choose a payment method.");
            payment.Validate(paymentNumber, transactionId);

            using (var s = new DbSession())
            {
                s.Begin();

                // read the cart INSIDE the transaction so prices and stock are the ones we really charge
                DataTable lines = s.Table(
                    "SELECT c.ProductId, c.Quantity, p.Name, p.Stock, p.Price, sh.Status AS ShopStatus, sh.CommissionRate, ISNULL(ofr.DiscountPercent, 0) AS DiscountPercent " +
                    "FROM Cart c JOIN Products p ON p.ProductId = c.ProductId JOIN Shops sh ON sh.ShopId = p.ShopId " + Sql.OfferApply +
                    "WHERE c.CustomerId = @c", Db.P("@c", customerId));
                if (lines.Rows.Count == 0) throw new NoveException("Your cart is empty.");

                decimal total = 0;
                var priced = lines.Rows.Cast<DataRow>().Select(r =>
                {
                    int qty = Convert.ToInt32(r["Quantity"]);
                    string name = r["Name"].ToString();
                    if (r["ShopStatus"].ToString() != "Approved") throw new NoveException("\"" + name + "\" is no longer available (brand not active). Remove it from your cart.");
                    if (Convert.ToInt32(r["Stock"]) < qty) throw new NoveException("Not enough stock for \"" + name + "\" (only " + r["Stock"] + " left).");
                    decimal unit = _pricing.UnitPrice(Convert.ToDecimal(r["Price"]), Convert.ToInt32(r["DiscountPercent"]));
                    decimal sub = unit * qty;
                    return new { ProductId = Convert.ToInt32(r["ProductId"]), Qty = qty, Unit = unit, Sub = sub, Comm = _pricing.Commission(sub, Convert.ToDecimal(r["CommissionRate"])) };
                }).ToList();
                total = priced.Sum(x => x.Sub);

                int orderId = Convert.ToInt32(s.Scalar(
                    "INSERT INTO Orders (CustomerId, TotalAmount, PaymentMethod, DeliveryAddress, TransactionId) " +
                    "VALUES (@c, @t, @pm, @addr, @txn); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    Db.P("@c", customerId), Db.P("@t", total), Db.P("@pm", payment.Name), Db.P("@addr", deliveryAddress.Trim()),
                    Db.P("@txn", payment.NeedsTransactionId ? transactionId.Trim() : null)));

                foreach (var x in priced)
                {
                    s.Run("INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice, Subtotal, CommissionAmount) VALUES (@o, @p, @q, @u, @s, @cm)",
                        Db.P("@o", orderId), Db.P("@p", x.ProductId), Db.P("@q", x.Qty), Db.P("@u", x.Unit), Db.P("@s", x.Sub), Db.P("@cm", x.Comm));
                    int ok = s.Run("UPDATE Products SET Stock = Stock - @q WHERE ProductId = @p AND Stock >= @q", Db.P("@q", x.Qty), Db.P("@p", x.ProductId));
                    if (ok == 0) throw new NoveException("Someone just bought the last items of one product. Please review your cart.");
                }
                s.Run("DELETE FROM Cart WHERE CustomerId = @c", Db.P("@c", customerId));
                s.Commit();
                return orderId;
            }
        }
    }
}
