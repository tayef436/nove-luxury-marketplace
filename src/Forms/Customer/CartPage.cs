using Nove.Controls;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Helpers;
using Nove.Models;
using Nove.Services;

namespace Nove.Forms.CustomerArea
{
    public partial class CartPage : PageControl
    {
        private readonly CartService _cart = new CartService();
        private List<CartItem> _items = new List<CartItem>();

        public CartPage() : base(new System.Drawing.Size(1000, 490)) { InitializeComponent(); }

        public override string PageTitle { get { return "My Cart"; } }
        public override void OnPageShown() { LoadData(); }

        private void LoadData()
        {
            int keep = grid.SelectedInt("ProductId");
            _items = _cart.Get(Me.UserId);
            var view = new DataTable();
            view.Columns.Add("ProductId", typeof(int)); view.Columns.Add("Product", typeof(string)); view.Columns.Add("Brand", typeof(string));
            view.Columns.Add("Price", typeof(decimal)); view.Columns.Add("Qty", typeof(int)); view.Columns.Add("Subtotal", typeof(decimal));
            foreach (CartItem i in _items)
                view.Rows.Add(i.ProductId, i.ProductName + (i.DiscountPercent > 0 ? "  (-" + i.DiscountPercent + "%)" : ""), i.Brand, i.UnitPrice, i.Quantity, i.LineTotal);
            grid.SetData(view, "Price", "Subtotal");
            grid.AddButton("Remove", "[ Remove ]", 70);
            grid.HideCols("ProductId").Center("Qty").Weight("Product", 200).Weight("Brand", 130).Weight("Price", 80).Weight("Qty", 45).Weight("Subtotal", 90);
            if (keep != 0) grid.SelectWhere("ProductId", keep);

            // problems the customer must fix before paying
            var problems = new List<string>();
            foreach (CartItem i in _items)
            {
                if (i.Stock == 0) problems.Add(i.ProductName + " is out of stock - remove it.");
                else if (i.Quantity > i.Stock) problems.Add(i.ProductName + ": only " + i.Stock + " left (you have " + i.Quantity + "). Update the quantity.");
            }
            lblProblem.Visible = problems.Count > 0;
            lblProblem.Text = string.Join("   \u2022   ", problems);

            int units = _items.Sum(i => i.Quantity);
            lblItems.Text = "Items: " + units;
            lblDelivery.Text = "Delivery: Free";
            lblTotal.Text = "Total: BDT " + Money.Format(CartService.Total(_items));
            bool empty = _items.Count == 0;
            btnCheckout.Enabled = !empty && problems.Count == 0;
            btnClear.Enabled = btnUpdate.Enabled = !empty;
            lblEmpty.Visible = empty;
            UpdateQty();
        }

        private void UpdateQty()
        {
            int id = grid.SelectedInt("ProductId");
            CartItem it = _items.FirstOrDefault(i => i.ProductId == id);
            numQty.Enabled = btnUpdate.Enabled = it != null;
            if (it != null) numQty.Value = Math.Max(1, Math.Min(numQty.Maximum, it.Quantity));
        }

        private void grid_SelectionChanged(object sender, EventArgs e) { UpdateQty(); }

        private void grid_ButtonClicked(int row, string column)
        {
            if (column != "Remove") return;
            int id = Convert.ToInt32(grid.Rows[row].Cells["ProductId"].Value);
            Run(delegate { _cart.Remove(Me.UserId, id); LoadData(); });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("ProductId");
            if (id == 0) { Ui.Info("Select a cart line first."); return; }
            Run(delegate { _cart.SetQuantity(Me.UserId, id, (int)numQty.Value); LoadData(); });
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Remove everything from your cart?")) return;
            Run(delegate { foreach (CartItem i in _items) _cart.Remove(Me.UserId, i.ProductId); LoadData(); });
        }

        private void btnContinue_Click(object sender, EventArgs e) { Host.Open(new BrowsePage(), "Home / Browse"); }
        private void btnCheckout_Click(object sender, EventArgs e) { Host.Open(new CheckoutPage(), "My Cart"); }
    }
}
