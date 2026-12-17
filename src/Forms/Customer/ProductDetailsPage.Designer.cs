using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.CustomerArea
{
    // Layout from mock-up "12 Product Details".
    partial class ProductDetailsPage
    {
        private Panel pnlImage;
        private Label lblName, lblMeta, lblPrice, lblWas, lblInfo, lblReviews;
        private NumericUpDown numQty;
        private NoveButton btnAdd, btnBack;
        private NoveGrid gridReviews;

        private void BuildUi()
        {
            SuspendLayout();
            pnlImage = new Panel { Left = 20, Top = 13, Width = 220, Height = 220, BorderStyle = BorderStyle.FixedSingle };
            pnlImage.Paint += pnlImage_Paint;
            Controls.Add(pnlImage);

            lblName = Ui.Label(this, "", 265, 11, 700, new Font("Segoe UI", 16.5f, FontStyle.Bold));
            lblMeta = Ui.Label(this, "", 265, 46, 700, Theme.Body, Theme.Muted);
            lblPrice = Ui.Label(this, "", 265, 70, 400, new Font("Segoe UI", 18f, FontStyle.Bold), Theme.Black);
            lblWas = Ui.Label(this, "", 265, 104, 400, Theme.Small, Theme.Red);
            lblInfo = Ui.Label(this, "", 265, 124, 700, Theme.Body);
            lblInfo.AutoSize = false; lblInfo.Height = 70; lblInfo.AutoEllipsis = false;

            Ui.Label(this, "Quantity", 265, 198, 90, Theme.BodyBold);
            numQty = new NumericUpDown { Left = 265, Top = 215, Width = 90, Minimum = 1, Maximum = 10, Value = 1, Font = Theme.Body };
            Controls.Add(numQty);
            btnAdd = Ui.Button(this, "Add to Cart", 365, 214, 130, ButtonStyle.Gold, btnAdd_Click);
            btnBack = Ui.Button(this, "\u25C0 Back to Browse", 505, 214, 140, ButtonStyle.Outline, btnBack_Click);

            lblReviews = Ui.Label(this, "Customer Reviews", 20, 258, 400, Theme.Heading);
            gridReviews = Ui.Grid(this, 20, 285, 960, 190);
            gridReviews.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ResumeLayout(true);
        }
    }
}
