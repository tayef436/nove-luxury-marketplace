using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.CustomerArea
{
    // Layout from mock-up "13 Cart".
    partial class CartPage
    {
        private NoveGrid grid;
        private Panel pnlSummary;
        private Label lblItems, lblDelivery, lblTotal, lblProblem, lblEmpty;
        private NumericUpDown numQty;
        private NoveButton btnUpdate, btnClear, btnContinue, btnCheckout;

        private void BuildUi()
        {
            SuspendLayout();
            grid = Ui.Grid(this, 20, 13, 720, 250);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grid.SelectionChanged += grid_SelectionChanged;
            grid.ButtonClicked += grid_ButtonClicked;
            lblEmpty = Ui.Label(this, "Your cart is empty. Browse the collection and add something you love.", 40, 60, 600, Theme.Body, Theme.Muted);
            lblEmpty.Visible = false; lblEmpty.BringToFront();

            lblProblem = new Label { Left = 20, Top = 275, Width = 720, Height = 40, BackColor = Theme.ErrorBanner, ForeColor = Theme.Red, Padding = new Padding(10, 0, 8, 0), TextAlign = ContentAlignment.MiddleLeft, Font = Theme.Body, Visible = false };
            lblProblem.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(lblProblem);

            Ui.Label(this, "Quantity", 20, 331, 70, Theme.BodyBold).Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            numQty = new NumericUpDown { Left = 90, Top = 328, Width = 60, Minimum = 1, Maximum = 10, Value = 1, Font = Theme.Body, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            Controls.Add(numQty);
            btnUpdate = Ui.Button(this, "Update Quantity", 160, 326, 130, ButtonStyle.Outline, btnUpdate_Click);
            btnClear = Ui.Button(this, "Clear Cart", 300, 326, 100, ButtonStyle.Danger, btnClear_Click);
            btnContinue = Ui.Button(this, "\u25C0 Continue Shopping", 410, 326, 150, ButtonStyle.Outline, btnContinue_Click);
            foreach (NoveButton b in new[] { btnUpdate, btnClear, btnContinue }) b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            pnlSummary = Ui.Card(this, 750, 13, 230, 200);
            pnlSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Ui.Label(pnlSummary, "Order Summary", 12, 8, 210, Theme.Heading);
            lblItems = Ui.Label(pnlSummary, "Items: 0", 12, 50, 210, Theme.Body);
            lblDelivery = Ui.Label(pnlSummary, "Delivery: Free", 12, 74, 210, Theme.Body);
            lblTotal = Ui.Label(pnlSummary, "Total: BDT 0", 12, 110, 210, Theme.Heading);
            btnCheckout = Ui.Button(pnlSummary, "Proceed to Checkout \u25B6", 12, 152, 206, ButtonStyle.Gold, btnCheckout_Click, 32);
            ResumeLayout(true);
        }
    }
}
