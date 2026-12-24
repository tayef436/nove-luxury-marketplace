using Nove.Controls;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    public partial class ManageOrdersPage : PageControl
    {
        private readonly OrderRepository _orders = new OrderRepository();

        public ManageOrdersPage() { InitializeComponent(); }

        public override string PageTitle { get { return "Manage Orders"; } }
        public override void OnPageShown() { Run(LoadData); }

        private void LoadData()
        {
            int keep = grid.SelectedInt("OrderItemId");
            string status = cboStatus.SelectedIndex <= 0 ? null : cboStatus.SelectedItem.ToString();
            DataTable src = _orders.ForShop(MyShopId, status);
            var view = new DataTable();
            view.Columns.Add("OrderItemId", typeof(int)); view.Columns.Add("Order", typeof(string)); view.Columns.Add("Date", typeof(DateTime));
            view.Columns.Add("Customer", typeof(string)); view.Columns.Add("Product", typeof(string)); view.Columns.Add("Qty", typeof(int));
            view.Columns.Add("Subtotal", typeof(decimal)); view.Columns.Add("Status", typeof(string));
            foreach (DataRow r in src.Rows) view.Rows.Add(r["OrderItemId"], "O-" + r["OrderId"], r["OrderDate"], r["Customer"], r["Product"], r["Quantity"], r["Subtotal"], r["Status"]);
            grid.SetData(view, "Subtotal");
            grid.HideCols("OrderItemId").Center("Qty").Center("Status").Weight("Order", 50).Weight("Date", 65).Weight("Customer", 110).Weight("Product", 150).Weight("Qty", 35);
            if (keep != 0) grid.SelectWhere("OrderItemId", keep);
            lblCount.Text = grid.Rows.Count + (grid.Rows.Count == 1 ? " item" : " items");
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            string st = grid.SelectedText("Status");
            btnShip.Enabled = st == "Processing";
            btnDeliver.Enabled = st == "Shipped";
        }

        private void Filter_Changed(object sender, EventArgs e) { Run(LoadData); }
        private void grid_SelectionChanged(object sender, EventArgs e) { UpdateButtons(); }

        private void Advance(string newStatus)
        {
            int id = grid.SelectedInt("OrderItemId");
            if (id == 0) { Ui.Info("Select an order item first."); return; }
            if (!Ui.Confirm("Mark " + grid.SelectedText("Product") + " (" + grid.SelectedText("Order") + ") as " + newStatus + "?")) return;
            Run(delegate { _orders.AdvanceStatus(id, MyShopId, newStatus); LoadData(); });
        }

        private void btnShip_Click(object sender, EventArgs e) { Advance("Shipped"); }
        private void btnDeliver_Click(object sender, EventArgs e) { Advance("Delivered"); }
    }
}
