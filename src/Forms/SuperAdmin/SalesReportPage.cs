using Nove.Controls;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.SuperAdminArea
{
    public partial class SalesReportPage : PageControl
    {
        private readonly ReportRepository _reports = new ReportRepository();
        private readonly ShopRepository _shops = new ShopRepository();
        private DataTable _lastReport;

        public SalesReportPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "Sales & Commission Report"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                cboBrand.Items.Clear();
                cboBrand.Items.Add("All Brands");
                foreach (var s in _shops.GetAll()) cboBrand.Items.Add(s.ShopName);
                cboBrand.SelectedIndex = 0;

                object first = Db.Scalar("SELECT MIN(OrderDate) FROM Orders");
                dtFrom.Value = first == null ? DateTime.Today.AddMonths(-3) : Convert.ToDateTime(first).Date;
                dtTo.Value = DateTime.Today;
                Generate();
            });
        }

        private void Generate()
        {
            if (dtFrom.Value.Date > dtTo.Value.Date) throw new NoveException("The \"From\" date must not be after the \"To\" date.");
            DataTable src = _reports.ShopEarnings(dtFrom.Value.Date, dtTo.Value.Date);
            string brand = cboBrand.SelectedIndex > 0 ? cboBrand.SelectedItem.ToString() : null;

            var view = new DataTable();
            view.Columns.Add("Brand", typeof(string)); view.Columns.Add("Orders", typeof(int)); view.Columns.Add("Revenue", typeof(decimal));
            view.Columns.Add("Avg Order", typeof(decimal)); view.Columns.Add("Rate", typeof(string)); view.Columns.Add("Commission", typeof(decimal));

            decimal totalRev = 0, totalCom = 0; string top = "-"; decimal topRev = -1;
            foreach (DataRow r in src.Rows)
            {
                if (brand != null && r["Brand"].ToString() != brand) continue;
                int orders = Convert.ToInt32(r["Orders"]); decimal rev = Convert.ToDecimal(r["Sales"]); decimal com = Convert.ToDecimal(r["Commission"]);
                view.Rows.Add(r["Brand"], orders, rev, orders == 0 ? 0 : Math.Round(rev / orders, 0), (rev == 0 ? 0 : Math.Round(com / rev * 100, 1)).ToString("0.#") + "%", com);
                totalRev += rev; totalCom += com;
                if (rev > topRev) { topRev = rev; top = r["Brand"].ToString(); }
            }
            // distinct order count for the selected scope (an order may contain items of several brands)
            int totalOrders = 0;
            if (brand == null) totalOrders = Convert.ToInt32(_reports.PlatformTotals(dtFrom.Value.Date, dtTo.Value.Date)["TotalOrders"]);
            else foreach (DataRow r in view.Rows) totalOrders += Convert.ToInt32(r["Orders"]);

            _lastReport = view.Copy();
            view.Rows.Add("TOTAL", totalOrders, totalRev, totalOrders == 0 ? 0 : Math.Round(totalRev / totalOrders, 0), (totalRev == 0 ? 0 : Math.Round(totalCom / totalRev * 100, 1)).ToString("0.#") + "%", totalCom);

            grid.SetData(view, "Revenue", "Avg Order", "Commission");
            foreach (DataGridViewColumn c in grid.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Center("Orders").Center("Rate").Weight("Brand", 170);
            var last = grid.Rows[grid.Rows.Count - 1];
            last.DefaultCellStyle.BackColor = Theme.RowTotal; last.DefaultCellStyle.Font = Theme.BodyBold;
            grid.ClearSelection();

            cardRevenue.Value = Money.Format(totalRev, true);
            cardCommission.Value = Money.Format(totalCom, true);
            cardTop.Value = topRev > 0 ? top : "-";
        }

        private void btnGenerate_Click(object sender, EventArgs e) { Run(Generate); }

        private void btnExport_Click(object sender, EventArgs e)
        {
            Run(delegate { CsvExporter.Export(_lastReport, "Nove_Sales_Commission_Report"); });
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            Resize += (s, e) =>
            {
            int w = ClientSize.Width; int cw = (w - 40 - 30) / 3;
            grid.Width = w - 40; grid.Height = Math.Max(100, ClientSize.Height - 78 - 80);
            cardRevenue.Width = cw; cardCommission.Left = 20 + cw + 15; cardCommission.Width = cw; cardTop.Left = 20 + 2 * (cw + 15); cardTop.Width = cw;
            };
        }
    }
}
