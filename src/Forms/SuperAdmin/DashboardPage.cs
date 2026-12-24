using System.Drawing;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Controls;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.SuperAdminArea
{
    public partial class DashboardPage : PageControl
    {
        private readonly ReportRepository _reports = new ReportRepository();
        private readonly ShopRepository _shops = new ShopRepository();

        public DashboardPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "Super Admin Dashboard"; } }

        public override void OnPageShown() { LoadData(); }

        private void LoadData()
        {
            DataRow t = _reports.PlatformTotals(null, null);
            decimal revenue = Convert.ToDecimal(t["TotalRevenue"]), commission = Convert.ToDecimal(t["TotalCommission"]);
            int orders = Convert.ToInt32(t["TotalOrders"]);
            DataRow c = _reports.PlatformCounts();
            int pending = Convert.ToInt32(c["PendingBrands"]);

            cardRevenue.Value = Money.Format(revenue, true);
            cardCommission.Value = Money.Format(commission, true);
            cardOrders.Value = orders.ToString();
            cardPending.Value = pending.ToString();

            // brand table + TOTAL row
            DataTable src = _reports.ShopEarnings(null, null);
            var view = new DataTable();
            view.Columns.Add("Brand", typeof(string)); view.Columns.Add("Orders", typeof(int));
            view.Columns.Add("Revenue", typeof(decimal)); view.Columns.Add("Commission", typeof(decimal));
            foreach (DataRow r in src.Rows) view.Rows.Add(r["Brand"], r["Orders"], r["Sales"], r["Commission"]);
            view.Rows.Add("TOTAL", orders, revenue, commission);
            gridBrands.SetData(view, "Revenue", "Commission");
            foreach (DataGridViewColumn col in gridBrands.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;   // keep TOTAL last
            gridBrands.Center("Orders").Weight("Brand", 150).Weight("Orders", 50);
            if (gridBrands.Rows.Count > 0)
            {
                var last = gridBrands.Rows[gridBrands.Rows.Count - 1];
                last.DefaultCellStyle.BackColor = Theme.RowTotal;
                last.DefaultCellStyle.Font = Theme.BodyBold;
                gridBrands.ClearSelection();
            }

            chartPanel.Reload();
            LoadAlerts(pending);
        }

        private void LoadAlerts(int pending)
        {
            pnlAlerts.SuspendLayout();
            for (int i = pnlAlerts.Controls.Count - 1; i >= 0; i--)
            {
                Control c = pnlAlerts.Controls[i];
                if (c != btnReview && c != btnLow) { pnlAlerts.Controls.RemoveAt(i); c.Dispose(); }
            }
            int y = 0;
            if (pending > 0) y = AddAlert(y, pending + (pending == 1 ? " brand application is" : " brand applications are") + " waiting for approval", Theme.WarnBanner);
            DataTable low = _shops.LowRated();
            foreach (DataRow r in low.Rows)
                y = AddAlert(y, r["ShopName"] + " average rating is " + Convert.ToDecimal(r["AvgRating"]).ToString("0.0") + " (below 2.5)", Theme.ErrorBanner);
            if (y == 0) y = AddAlert(y, "No alerts. Everything looks healthy.", Theme.OkBanner);
            btnReview.Top = y + 8; btnLow.Top = y + 8;
            pnlAlerts.ResumeLayout(true);
        }

        private int AddAlert(int y, string text, System.Drawing.Color fill)
        {
            var p = new Panel { Left = 0, Top = y, Width = pnlAlerts.Width, Height = 44, BackColor = fill, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            p.Controls.Add(new Label { Dock = DockStyle.Fill, Text = text, Padding = new Padding(10, 0, 6, 0), TextAlign = System.Drawing.ContentAlignment.MiddleLeft, Font = Theme.Body });
            pnlAlerts.Controls.Add(p);
            return y + 50;
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            Host.Open(new ManageBrandsPage("Pending"), "Manage Brands");
        }

        private void btnLow_Click(object sender, EventArgs e)
        {
            Host.Open(new ManageBrandsPage(null, true), "Manage Brands");
        }

       

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
          
            var shared = new ReportRepository();
            chartPanel.Loader = weekly => weekly ? shared.Weekly(null) : shared.Monthly(null);
            Resize += (s, e) => DoLayout();
            DoLayout();
        }

        private void DoLayout()
        {
            int w = ClientSize.Width, h = ClientSize.Height;
            int cw = (w - 40 - 45) / 4;
            var cards = new Control[] { cardRevenue, cardCommission, cardOrders, cardPending };
            for (int i = 0; i < 4; i++) { cards[i].Left = 20 + i * (cw + 15); cards[i].Top = 17; cards[i].Width = cw; }
            int rightW = Math.Max(280, Math.Min(340, w / 3));
            int leftW = w - 40 - rightW - 15;
            gridBrands.SetBounds(20, 117, leftW, 192);
            lblAlertHead.Left = 20 + leftW + 15; pnlAlerts.SetBounds(20 + leftW + 15, 117, rightW, 192);
            btnLow.Left = rightW - btnLow.Width;
            chartPanel.SetBounds(20, 322, w - 40, Math.Max(150, h - 322 - 14));
        }
    }
}
