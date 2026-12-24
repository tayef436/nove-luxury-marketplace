using Nove.Services;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Controls;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    public partial class AdminDashboardPage : PageControl
    {
        private readonly ReportRepository _reports = new ReportRepository();
        private readonly ProductRepository _products = new ProductRepository();

        public AdminDashboardPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return Nove.Services.SessionContext.CurrentBrand.ShopName + " \u2014 Dashboard"; } }

        public override void OnPageShown()
        {
            int shop = MyShopId;
            DataRow t = _reports.ShopTotals(shop, null, null);
            DataTable low = _products.LowStock(shop);
            cardSales.Value = Money.Format(Convert.ToDecimal(t["Sales"]), true);
            cardCommission.Value = Money.Format(Convert.ToDecimal(t["Commission"]), true);
            cardEarnings.Value = Money.Format(Convert.ToDecimal(t["Earnings"]), true);
            cardLow.Value = low.Rows.Count.ToString();

            DataTable recent = _reports.ShopSalesDetail(shop, null, null);
            var view = new DataTable();
            view.Columns.Add("Order", typeof(string)); view.Columns.Add("Date", typeof(DateTime)); view.Columns.Add("Customer", typeof(string));
            view.Columns.Add("Product", typeof(string)); view.Columns.Add("Qty", typeof(int)); view.Columns.Add("Total", typeof(decimal));
            int n = 0;
            foreach (DataRow r in recent.Rows)
            {
                if (n++ >= 6) break;
                view.Rows.Add("O-" + r["OrderId"], r["OrderDate"], r["Buyer"], r["Product"], r["Quantity"], r["Subtotal"]);
            }
            gridRecent.SetData(view, "Total");
            gridRecent.Center("Qty").Weight("Order", 45).Weight("Date", 65).Weight("Customer", 100).Weight("Product", 130).Weight("Qty", 30).Weight("Total", 70);

            pnlAlerts.SuspendLayout();
            pnlAlerts.Controls.Clear();
            int y = 0;
            foreach (DataRow r in low.Rows)
            {
                var p = new Panel { Left = 0, Top = y, Width = pnlAlerts.Width, Height = 44, BackColor = Theme.ErrorBanner, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
                p.Controls.Add(new Label { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 6, 0), TextAlign = System.Drawing.ContentAlignment.MiddleLeft, Font = Theme.Body,
                    Text = r["Name"] + ": only " + r["Stock"] + " left (min " + r["MinStock"] + ")" });
                pnlAlerts.Controls.Add(p);
                y += 50;
            }
            if (low.Rows.Count == 0)
            {
                var p = new Panel { Left = 0, Top = 0, Width = pnlAlerts.Width, Height = 44, BackColor = Theme.OkBanner, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
                p.Controls.Add(new Label { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 6, 0), TextAlign = System.Drawing.ContentAlignment.MiddleLeft, Font = Theme.Body, Text = "All products are above their minimum stock." });
                pnlAlerts.Controls.Add(p);
            }
            pnlAlerts.ResumeLayout(true);
            chartPanel.Reload();
        }

        private void gridRecent_DoubleClick(object sender, EventArgs e)
        {
            Host.Open(new SalesEarningsPage(), "Sales & Earnings");
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            var rep = new ReportRepository();
            chartPanel.Loader = weekly =>
            {
            int shop = SessionContext.CurrentBrand.ShopId;
            return weekly ? rep.Weekly(shop) : rep.Monthly(shop);
            };
            Resize += (s, e) => DoLayout();
            DoLayout();
        }

        private void DoLayout()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            int cw = (w - 40 - 45) / 4;
            var cards = new Control[] { cardSales, cardCommission, cardEarnings, cardLow };
            for (int i = 0; i < 4; i++) { cards[i].Left = 20 + i * (cw + 15); cards[i].Top = 17; cards[i].Width = cw; }
            int rightW = 230;
            gridRecent.SetBounds(20, 117, w - 40 - rightW - 15, 192);
            lblAlerts.Left = w - 20 - rightW; pnlAlerts.SetBounds(w - 20 - rightW, 117, rightW, 192);
            chartPanel.SetBounds(20, 322, w - 40, Math.Max(150, h - 322 - 14));
        }
    }
}
