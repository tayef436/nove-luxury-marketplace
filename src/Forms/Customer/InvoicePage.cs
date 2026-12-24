using Nove.Controls;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Forms.CustomerArea
{
    public partial class InvoicePage : PageControl
    {
        private readonly int _orderId;
        private readonly string _backHighlight;
        private readonly OrderRepository _orders = new OrderRepository();
        private Order _order;

        public InvoicePage(int orderId, string backHighlight) : base(new Size(1000, 490))
        {
            _orderId = orderId; _backHighlight = backHighlight;
            InitializeComponent(); WireUp();
        }

        public override string PageTitle { get { return "Invoice"; } }

        private string PaymentText
        {
            get
            {
                if (_order == null) return "";
                bool allDelivered = _order.Items.Count > 0 && _order.Items.TrueForAll(i => i.Status == "Delivered");
                if (_order.PaymentMethod == "Cash on Delivery") return allDelivered ? "Cash on Delivery (PAID)" : "Cash on Delivery (pay when delivered)";
                return _order.PaymentMethod + " (PAID)";
            }
        }

        public override void OnPageShown()
        {
            Run(delegate
            {
                _order = _orders.GetOrder(_orderId, Me.UserId);
                if (_order == null) throw new NoveException("This invoice could not be found.");
                lblInvoiceNo.Text = "INVOICE " + _order.InvoiceNo + "  |  " + _order.OrderDate.ToString("dd MMM yyyy");
                lblOrderNo.Text = "Order " + _order.OrderNo;
                lblBilled.Text = "Billed to: " + _order.CustomerName + ", " + _order.DeliveryAddress + "   |   Payment: " + PaymentText +
                                 (string.IsNullOrEmpty(_order.TransactionId) ? "" : "   |   Txn: " + _order.TransactionId);

                var view = new DataTable();
                view.Columns.Add("Item", typeof(string)); view.Columns.Add("Brand", typeof(string)); view.Columns.Add("Qty", typeof(int));
                view.Columns.Add("Unit", typeof(decimal)); view.Columns.Add("Total", typeof(decimal));
                foreach (OrderItem i in _order.Items) view.Rows.Add(i.ProductName, i.Brand, i.Quantity, i.UnitPrice, i.Subtotal);
                view.Rows.Add("Total Paid (BDT)", "", _order.TotalUnits, DBNull.Value, _order.TotalAmount);
                grid.SetData(view, "Unit", "Total");
                foreach (DataGridViewColumn c in grid.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
                grid.Center("Qty").Weight("Item", 200).Weight("Brand", 120).Weight("Qty", 40).Weight("Unit", 80).Weight("Total", 90);
                var last = grid.Rows[grid.Rows.Count - 1];
                last.DefaultCellStyle.BackColor = Theme.RowTotal; last.DefaultCellStyle.Font = Theme.BodyBold;
                grid.ClearSelection();
                grid.Height = Math.Min(26 * (grid.Rows.Count + 1) + 4, 230);
                btnPrint.Top = btnHome.Top = grid.Bottom + 20;
            });
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (_backHighlight == "Order History") Host.Open(new OrderHistoryPage(), "Order History");
            else Host.Open(new BrowsePage(), "Home / Browse");
        }

        // ---------- printing ----------
        private void btnPrint_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                using (var doc = new PrintDocument())
                {
                    doc.DocumentName = _order.InvoiceNo;
                    doc.PrintPage += PrintInvoice;
                    using (var preview = new PrintPreviewDialog { Document = doc, Width = 900, Height = 700, StartPosition = FormStartPosition.CenterParent })
                        preview.ShowDialog(FindForm());
                }
            });
        }

        private void PrintInvoice(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left, right = e.MarginBounds.Right, y = e.MarginBounds.Top;
            using (var logo = new Font("Georgia", 28f, FontStyle.Bold))
            using (var h = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (var n = new Font("Segoe UI", 10f))
            using (var b = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (var gold = new SolidBrush(Theme.Gold))
            using (var line = new Pen(Theme.Border))
            {
                g.DrawString("Nove", logo, gold, left, y);
                var rightAlign = new StringFormat { Alignment = StringAlignment.Far };
                g.DrawString("INVOICE " + _order.InvoiceNo, h, Brushes.Black, new RectangleF(left, y + 6, right - left, 24), rightAlign);
                g.DrawString(_order.OrderDate.ToString("dd MMM yyyy") + "   |   " + _order.OrderNo, n, Brushes.Gray, new RectangleF(left, y + 30, right - left, 20), rightAlign);
                y += 70;
                g.DrawString("Billed to: " + _order.CustomerName + "  (" + _order.CustomerPhone + ")", n, Brushes.Black, left, y); y += 22;
                g.DrawString("Address: " + _order.DeliveryAddress, n, Brushes.Black, left, y); y += 22;
                g.DrawString("Payment: " + PaymentText + (string.IsNullOrEmpty(_order.TransactionId) ? "" : "   Txn: " + _order.TransactionId), n, Brushes.Black, left, y); y += 36;

                int cItem = left, cQty = right - 260, cUnit = right - 170, cTot = right - 80;
                g.FillRectangle(Brushes.Black, left, y, right - left, 26);
                g.DrawString("Item", b, Brushes.White, cItem + 6, y + 4); g.DrawString("Qty", b, Brushes.White, cQty, y + 4);
                g.DrawString("Unit", b, Brushes.White, cUnit, y + 4); g.DrawString("Total", b, Brushes.White, cTot, y + 4);
                y += 30;
                foreach (OrderItem i in _order.Items)
                {
                    g.DrawString(i.ProductName + "  (" + i.Brand + ")", n, Brushes.Black, new RectangleF(cItem + 6, y, cQty - cItem - 10, 22));
                    g.DrawString(i.Quantity.ToString(), n, Brushes.Black, cQty, y);
                    g.DrawString(Money.Format(i.UnitPrice), n, Brushes.Black, cUnit, y);
                    g.DrawString(Money.Format(i.Subtotal), n, Brushes.Black, cTot, y);
                    y += 24; g.DrawLine(line, left, y - 3, right, y - 3);
                }
                y += 6;
                g.DrawString("Total Paid (BDT)", b, Brushes.Black, cItem + 6, y);
                g.DrawString(_order.TotalUnits.ToString(), b, Brushes.Black, cQty, y);
                g.DrawString(Money.Format(_order.TotalAmount), b, Brushes.Black, cTot, y);
                y += 60;
                g.DrawString("Thank you for shopping with Nove - authentic luxury, delivered.", n, Brushes.Gray, left, y);
            }
            e.HasMorePages = false;
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            btnHome.Text = _backHighlight == "Order History" ? "\u25C0 Back to Orders" : "Back to Home";
            Resize += (s, e) => card.Left = Math.Max(10, (ClientSize.Width - card.Width) / 2);
            card.Left = Math.Max(10, (ClientSize.Width - card.Width) / 2);
        }
    }
}
