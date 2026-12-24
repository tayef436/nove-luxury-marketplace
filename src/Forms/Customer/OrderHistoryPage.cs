using Nove.Controls;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Forms.Dialogs;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.CustomerArea
{
    public partial class OrderHistoryPage : PageControl
    {
        private readonly OrderRepository _orders = new OrderRepository();

        public OrderHistoryPage() : base(new System.Drawing.Size(1000, 490)) { InitializeComponent(); }

        public override string PageTitle { get { return "Order History"; } }
        public override void OnPageShown() { LoadData(0); }

        private void LoadData(int keepOrder)
        {
            DataTable src = _orders.HistoryFor(Me.UserId);
            var view = new DataTable();
            view.Columns.Add("OrderId", typeof(int)); view.Columns.Add("ProductId", typeof(int)); view.Columns.Add("Order", typeof(string));
            view.Columns.Add("Date", typeof(DateTime)); view.Columns.Add("Item", typeof(string)); view.Columns.Add("Brand", typeof(string));
            view.Columns.Add("Total", typeof(decimal)); view.Columns.Add("Status", typeof(string)); view.Columns.Add("Review", typeof(string));
            foreach (DataRow r in src.Rows)
                view.Rows.Add(r["OrderId"], r["ProductId"], "O-" + r["OrderId"], r["OrderDate"], r["Item"], r["Brand"], r["Total"], r["Status"], r["ReviewAction"]);
            grid.SetData(view, "Total");
            grid.HideCols("OrderId", "ProductId").Center("Status").Center("Review").Weight("Order", 55).Weight("Date", 80).Weight("Item", 190).Weight("Brand", 140).Weight("Total", 90).Weight("Status", 80).Weight("Review", 100);
            foreach (DataGridViewRow row in grid.Rows)
                if (Convert.ToString(row.Cells["Review"].Value) == "Write Review")
                {
                    row.Cells["Review"].Style.ForeColor = Theme.Gold; row.Cells["Review"].Style.Font = Theme.BodyBold;
                }
            if (keepOrder != 0) grid.SelectWhere("OrderId", keepOrder);
            lblEmpty.Visible = grid.Rows.Count == 0;
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnReview.Enabled = grid.SelectedText("Review") == "Write Review";
            btnInvoice.Enabled = grid.SelectedInt("OrderId") != 0;
        }

        private void grid_SelectionChanged(object sender, EventArgs e) { UpdateButtons(); }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Review" && btnReview.Enabled) btnReview_Click(sender, EventArgs.Empty);
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            if (!btnReview.Enabled) return;
            int order = grid.SelectedInt("OrderId");
            using (var d = new ReviewDialog(Me.UserId, grid.SelectedInt("ProductId"), grid.SelectedText("Item"), grid.SelectedText("Brand"), grid.SelectedText("Order")))
            {
                if (Ui.ShowDimmed(d, FindForm()) == DialogResult.OK)
                {
                    Ui.Info("Thank you! Your review has been published.");
                    Run(delegate { LoadData(order); });
                }
            }
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            int order = grid.SelectedInt("OrderId");
            if (order == 0) return;
            Host.Open(new InvoicePage(order, "Order History"), "Order History");
        }
    }
}
