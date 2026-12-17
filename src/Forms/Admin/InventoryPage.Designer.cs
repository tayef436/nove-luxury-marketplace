using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.AdminArea
{
    partial class InventoryPage
    {
        private KpiCard cardProducts, cardSold, cardStock, cardLow;
        private Label lblBanner;
        private NoveGrid grid;
        private NoveButton btnRestock;

        private void BuildUi()
        {
            SuspendLayout();
            cardProducts = new KpiCard("Products", Theme.Gold);
            cardSold = new KpiCard("Units sold", Theme.Gold);
            cardStock = new KpiCard("Units in stock", Theme.Green);
            cardLow = new KpiCard("Low-stock", Theme.Red);
            Controls.Add(cardProducts); Controls.Add(cardSold); Controls.Add(cardStock); Controls.Add(cardLow);

            lblBanner = new Label { Left = 15, Top = 90, Width = 790, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), Font = Theme.Body };
            Controls.Add(lblBanner);

            grid = Ui.Grid(this, 15, 132, 790, 330);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            btnRestock = Ui.Button(this, "Restock Selected", 15, 476, 150, ButtonStyle.Gold, btnRestock_Click);
            btnRestock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            Resize += (s, e) =>
            {
                int w = ClientSize.Width; int cw = (w - 30 - 45) / 4;
                var cards = new Control[] { cardProducts, cardSold, cardStock, cardLow };
                for (int i = 0; i < 4; i++) { cards[i].Left = 15 + i * (cw + 15); cards[i].Top = 17; cards[i].Width = cw; }
                lblBanner.Width = w - 30;
            };
            ResumeLayout(true);
        }
    }
}
