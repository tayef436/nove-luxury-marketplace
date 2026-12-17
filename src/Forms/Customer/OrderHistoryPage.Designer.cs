using System;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.CustomerArea
{
    partial class OrderHistoryPage
    {
        private NoveGrid grid;
        private NoveButton btnReview, btnInvoice;
        private Label lblEmpty;

        private void BuildUi()
        {
            SuspendLayout();
            grid = Ui.Grid(this, 20, 13, 960, 390);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            grid.CellDoubleClick += grid_CellDoubleClick;
            lblEmpty = Ui.Label(this, "You have not placed any orders yet.", 40, 60, 500, Theme.Body, Theme.Muted);
            lblEmpty.Visible = false; lblEmpty.BringToFront();
            btnReview = Ui.Button(this, "Write Review", 20, 418, 130, ButtonStyle.Gold, btnReview_Click);
            btnInvoice = Ui.Button(this, "View Invoice", 160, 418, 130, ButtonStyle.Black, btnInvoice_Click);
            btnReview.Anchor = btnInvoice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Ui.Label(this, "You can review an item once it has been Delivered.", 300, 424, 400, Theme.Small, Theme.Muted).Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ResumeLayout(true);
        }
    }
}
