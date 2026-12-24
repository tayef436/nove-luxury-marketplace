using Nove.Controls;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Forms.Dialogs;
using Nove.Helpers;
using Nove.Models;
using Nove.Services;

namespace Nove.Forms.CustomerArea
{
    public partial class CheckoutPage : PageControl
    {
        private readonly CartService _cart = new CartService();
        private readonly CheckoutService _checkout = new CheckoutService();
        private readonly PaymentMethod[] _methods = PaymentMethod.All();
        private List<CartItem> _items;

        public CheckoutPage() : base(new System.Drawing.Size(1000, 490)) { InitializeComponent(); }

        public override string PageTitle { get { return "Checkout"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                _items = _cart.Get(Me.UserId);
                if (_items.Count == 0) { Ui.Info("Your cart is empty."); Host.Open(new CartPage(), "My Cart"); return; }
                txtName.Text = Me.FullName; txtPhone.Text = Me.Phone ?? ""; txtAddress.Text = Me.Address ?? "";

                var view = new DataTable();
                view.Columns.Add("Item", typeof(string)); view.Columns.Add("Qty", typeof(int)); view.Columns.Add("Total", typeof(decimal));
                foreach (CartItem i in _items) view.Rows.Add(i.ProductName, i.Quantity, i.LineTotal);
                view.Rows.Add("Total payable", _items.Sum(i => i.Quantity), CartService.Total(_items));
                gridSummary.SetData(view, "Total");
                foreach (DataGridViewColumn c in gridSummary.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
                gridSummary.Center("Qty").Weight("Item", 150).Weight("Qty", 30).Weight("Total", 70);
                var last = gridSummary.Rows[gridSummary.Rows.Count - 1];
                last.DefaultCellStyle.BackColor = Theme.RowTotal; last.DefaultCellStyle.Font = Theme.BodyBold;
                gridSummary.ClearSelection();
                lblDeliveryNote.Text = "Delivery: Free";
                SelectMethod(0);
            });
        }

        private PaymentMethod Selected
        {
            get { return rdoCod.Checked ? _methods[0] : rdoBkash.Checked ? _methods[1] : _methods[2]; }
        }

        private void SelectMethod(int index)
        {
            (index == 0 ? rdoCod : index == 1 ? rdoBkash : rdoCard).Checked = true;
            UpdatePaymentFields();
        }

        private void Payment_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked) UpdatePaymentFields();
        }

        private void UpdatePaymentFields()
        {
            PaymentMethod m = Selected;
            lblPayHint.Text = m.Instruction;
            lblNumber.Visible = txtNumber.Visible = m.NeedsNumber;
            lblTxn.Visible = txtTxn.Visible = m.NeedsTransactionId;
            lblNumber.Text = m.NumberLabel;
            txtNumber.Text = m is BkashPayment ? (Me.Phone ?? "") : "";
            txtNumber.MaxLength = m is CardPayment ? 23 : 14;
            txtTxn.Clear();
            Ui.SetError(txtNumber, errNumber, null); Ui.SetError(txtTxn, errTxn, null);
        }

        private void btnPlace_Click(object sender, EventArgs e)
        {
            PaymentMethod m = Selected;
            Ui.SetError(txtAddress, errAddress, null); Ui.SetError(txtNumber, errNumber, null); Ui.SetError(txtTxn, errTxn, null);

            bool ok = true;
            if (!Validator.HasText(txtAddress.Text, 200)) { Ui.SetError(txtAddress, errAddress, "Delivery address is required"); ok = false; }
            try { m.ValidateNumber(txtNumber.Text); }
            catch (NoveException ex) { Ui.SetError(txtNumber, errNumber, ex.Message); ok = false; }
            try { m.ValidateTransactionId(txtTxn.Text); }
            catch (NoveException ex) { Ui.SetError(txtTxn, errTxn, ex.Message); ok = false; }
            if (!ok) return;

            decimal total = CartService.Total(_items);
            if (m.IsOnline)
            {
                using (var gw = new PaymentGatewayDialog(m.Name, total, MaskAccount(m, txtNumber.Text)))
                    if (gw.ShowDialog(FindForm()) != DialogResult.OK) { Ui.Info("Payment was cancelled. Your cart is unchanged."); return; }
            }

            int orderId = 0;
            if (!Ui.Guard(delegate { orderId = _checkout.PlaceOrder(Me.UserId, txtAddress.Text, m, txtNumber.Text, txtTxn.Text); }, "Checkout")) return;
            Host.Open(new InvoicePage(orderId, "My Cart"), "My Cart");
        }

        private static string MaskAccount(PaymentMethod m, string number)
        {
            if (!(m is CardPayment)) return (number ?? "").Trim();
            string digits = new string((number ?? "").Where(char.IsDigit).ToArray());
            return "**** **** **** " + (digits.Length >= 4 ? digits.Substring(digits.Length - 4) : digits);
        }

        private void btnBack_Click(object sender, EventArgs e) { Host.Open(new CartPage(), "My Cart"); }
    }
}
