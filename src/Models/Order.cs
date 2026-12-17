using System;
using System.Collections.Generic;
using System.Linq;

namespace Nove.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
        public decimal CommissionAmount { get; set; }
        public string Status { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string DeliveryAddress { get; set; }
        public string TransactionId { get; set; }
        public List<OrderItem> Items { get; private set; } = new List<OrderItem>();

        public string OrderNo { get { return "O-" + OrderId; } }
        public string InvoiceNo { get { return "INV-" + OrderDate.Year + "-" + OrderId; } }
        public int TotalUnits { get { return Items.Sum(i => i.Quantity); } }
    }
}
