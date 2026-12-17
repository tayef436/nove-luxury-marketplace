using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.CustomerArea
{
    // Layout from mock-up "15 Invoice".
    partial class InvoicePage
    {
        private Panel card;
        private Label lblInvoiceNo, lblOrderNo, lblBilled;
        private NoveGrid grid;
        private NoveButton btnPrint, btnHome;

        private void BuildUi()
        {
            SuspendLayout();
            card = Ui.Card(this, 190, 8, 620, 460);
            Ui.Label(card, "Nove", 20, 6, 250, new Font("Georgia", 22f, FontStyle.Bold), Theme.Gold);
            lblInvoiceNo = Ui.Label(card, "", 270, 12, 330, Theme.BodyBold); lblInvoiceNo.TextAlign = ContentAlignment.MiddleRight;
            lblOrderNo = Ui.Label(card, "", 270, 34, 330, Theme.Small, Theme.Muted); lblOrderNo.TextAlign = ContentAlignment.MiddleRight;
            lblBilled = new Label { Left = 20, Top = 66, Width = 580, Height = 42, Font = Theme.Body, BackColor = Color.White };
            card.Controls.Add(lblBilled);
            grid = Ui.Grid(card, 20, 116, 580, 200);
            btnPrint = Ui.Button(card, "Print Invoice", 20, 340, 140, ButtonStyle.Gold, btnPrint_Click);
            btnHome = Ui.Button(card, "Back", 170, 340, 150, ButtonStyle.Outline, btnHome_Click);
            btnHome.Text = _backHighlight == "Order History" ? "\u25C0 Back to Orders" : "Back to Home";
            card.Anchor = AnchorStyles.Top;
            Resize += (s, e) => card.Left = Math.Max(10, (ClientSize.Width - card.Width) / 2);
            ResumeLayout(true);
            card.Left = Math.Max(10, (ClientSize.Width - card.Width) / 2);
        }
    }
}
