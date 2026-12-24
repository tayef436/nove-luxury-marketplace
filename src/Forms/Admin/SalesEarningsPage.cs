using Nove.Controls;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Repositories;
using Nove.Services;

namespace Nove.Forms.AdminArea
{
    public partial class SalesEarningsPage : PageControl
    {
        private readonly ReportRepository _reports = new ReportRepository();
        private DataTable _last;

        public SalesEarningsPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "Sales & Earnings"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                object first = Db.Scalar("SELECT MIN(o.OrderDate) FROM Orders o JOIN OrderItems oi ON oi.OrderId = o.OrderId JOIN Products p ON p.ProductId = oi.ProductId WHERE p.ShopId = @s", Db.P("@s", MyShopId));
                dtFrom.Value = first == null ? DateTime.Today.AddMonths(-1) : Convert.ToDateTime(first).Date;
                dtTo.Value = DateTime.Today;
                Generate();
            });
        }

        private void Generate()
        {
            if (dtFrom.Value.Date > dtTo.Value.Date) throw new NoveException("The \"From\" date must not be after the \"To\" date.");
            int shop = MyShopId;
            DataTable src = _reports.ShopSalesDetail(shop, dtFrom.Value.Date, dtTo.Value.Date);
            DataRow t = _reports.ShopTotals(shop, dtFrom.Value.Date, dtTo.Value.Date);

            var view = new DataTable();
            view.Columns.Add("Order", typeof(string)); view.Columns.Add("Date", typeof(DateTime)); view.Columns.Add("Customer", typeof(string));
            view.Columns.Add("Product", typeof(string)); view.Columns.Add("Qty", typeof(int)); view.Columns.Add("Unit", typeof(decimal)); view.Columns.Add("Total", typeof(decimal));
            foreach (DataRow r in src.Rows) view.Rows.Add("O-" + r["OrderId"], r["OrderDate"], r["Buyer"], r["Product"], r["Quantity"], r["UnitPrice"], r["Subtotal"]);
            _last = view.Copy();

            int orders = Convert.ToInt32(t["Orders"]);
            view.Rows.Add(orders + (orders == 1 ? " order" : " orders"), DBNull.Value, DBNull.Value, DBNull.Value, Convert.ToInt32(t["Units"]), DBNull.Value, Convert.ToDecimal(t["Sales"]));
            grid.SetData(view, "Unit", "Total");
            foreach (DataGridViewColumn c in grid.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            grid.Center("Qty").Weight("Order", 55).Weight("Date", 70).Weight("Customer", 110).Weight("Product", 150).Weight("Qty", 35);
            var last = grid.Rows[grid.Rows.Count - 1];
            last.DefaultCellStyle.BackColor = Theme.RowTotal; last.DefaultCellStyle.Font = Theme.BodyBold;
            grid.ClearSelection();

            decimal sales = Convert.ToDecimal(t["Sales"]), com = Convert.ToDecimal(t["Commission"]), net = Convert.ToDecimal(t["Earnings"]);
            decimal rate = sales == 0 ? 0 : Math.Round(com / sales * 100, 1);
            cardGross.Value = Money.Format(sales, true);
            cardCommission.Caption = "Commission (" + rate.ToString("0.#") + "%)";
            cardCommission.Value = Money.Format(com, true);
            cardNet.Value = Money.Format(net, true);
        }

        private void btnGenerate_Click(object sender, EventArgs e) { Run(Generate); }
        private void btnExport_Click(object sender, EventArgs e) { Run(delegate { CsvExporter.Export(_last, "Nove_Sales_" + SessionContext.CurrentBrand.ShopName.Replace(' ', '_')); }); }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            Resize += (s, e) =>
            {
            int w = ClientSize.Width, h = ClientSize.Height; int cw = (w - 30 - 30) / 3;
            grid.Width = w - 30; grid.Height = Math.Max(100, h - 78 - 82);
            var c = new Control[] { cardGross, cardCommission, cardNet };
            for (int i = 0; i < 3; i++) { c[i].Left = 15 + i * (cw + 15); c[i].Width = cw; c[i].Top = h - 70; }
            };
        }
    }
}
