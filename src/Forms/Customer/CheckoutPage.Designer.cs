using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.CustomerArea
{
    // Layout from mock-up "14 Checkout".
    partial class CheckoutPage
    {
        private TextBox txtName, txtPhone, txtAddress, txtNumber, txtTxn;
        private Label errAddress, errNumber, errTxn, lblNumber, lblTxn, lblPayHint, lblDeliveryNote;
        private RadioButton rdoCod, rdoBkash, rdoCard;
        private NoveGrid gridSummary;
        private NoveButton btnPlace, btnBack;
        private Panel cardForm, cardSummary;

        private void BuildUi()
        {
            SuspendLayout();
            cardForm = Ui.Card(this, 20, 13, 470, 440);
            cardSummary = Ui.Card(this, 510, 13, 470, 300);

            Ui.Label(cardForm, "Delivery & Payment", 12, 7, 300, Theme.Heading);
            Ui.Label(cardForm, "Full Name", 12, 36, 215, Theme.BodyBold);
            txtName = Ui.Text(cardForm, 12, 53, 215); txtName.Height = 28; txtName.ReadOnly = true; txtName.BackColor = Theme.Page;
            Ui.Label(cardForm, "Phone", 237, 36, 220, Theme.BodyBold);
            txtPhone = Ui.Text(cardForm, 237, 53, 220); txtPhone.Height = 28; txtPhone.ReadOnly = true; txtPhone.BackColor = Theme.Page;

            Ui.Label(cardForm, "Delivery Address", 12, 104, 445, Theme.BodyBold);
            txtAddress = Ui.Text(cardForm, 12, 121, 445, false, 200); txtAddress.Height = 28;
            errAddress = Ui.ErrorLabel(cardForm, 12, 150, 445);

            Ui.Label(cardForm, "Payment Method", 12, 172, 418, Theme.BodyBold);
            rdoCod = new RadioButton { Text = "Cash on Delivery", Left = 12, Top = 192, Width = 150, Height = 24, Font = Theme.Body, BackColor = Color.White };
            rdoBkash = new RadioButton { Text = "bKash", Left = 170, Top = 192, Width = 90, Height = 24, Font = Theme.Body, BackColor = Color.White };
            rdoCard = new RadioButton { Text = "Card", Left = 270, Top = 192, Width = 90, Height = 24, Font = Theme.Body, BackColor = Color.White };
            foreach (RadioButton r in new[] { rdoCod, rdoBkash, rdoCard }) { r.CheckedChanged += Payment_CheckedChanged; cardForm.Controls.Add(r); }
            lblPayHint = Ui.Label(cardForm, "", 12, 220, 445, Theme.Small, Theme.Muted);

            lblNumber = Ui.Label(cardForm, "bKash Number", 12, 246, 215, Theme.BodyBold);
            txtNumber = Ui.Text(cardForm, 12, 263, 215, false, 23); txtNumber.Height = 28;
            lblTxn = Ui.Label(cardForm, "Transaction ID", 237, 246, 220, Theme.BodyBold);
            txtTxn = Ui.Text(cardForm, 237, 263, 220, false, 40); txtTxn.Height = 28;
            errNumber = Ui.ErrorLabel(cardForm, 12, 292, 215); errTxn = Ui.ErrorLabel(cardForm, 237, 292, 220);
            errNumber.Height = 32; errTxn.Height = 32;

            btnPlace = Ui.Button(cardForm, "Place Order", 12, 337, 445, ButtonStyle.Gold, btnPlace_Click, 34);
            btnBack = Ui.Button(cardForm, "\u25C0 Back to Cart", 12, 381, 130, ButtonStyle.Outline, btnBack_Click);

            Ui.Label(cardSummary, "Order Summary", 12, 7, 300, Theme.Heading);
            gridSummary = Ui.Grid(cardSummary, 12, 36, 446, 200);
            lblDeliveryNote = Ui.Label(cardSummary, "Delivery: Free", 12, 248, 300, Theme.Body, Theme.Muted);
            ResumeLayout(true);
        }
    }
}
