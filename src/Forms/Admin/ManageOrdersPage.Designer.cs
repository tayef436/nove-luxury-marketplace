using System;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.AdminArea
{
    partial class ManageOrdersPage
    {
        private ComboBox cboStatus;
        private NoveGrid grid;
        private NoveButton btnShip, btnDeliver;
        private Label lblCount;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "Status", 15, 14, 160, Theme.BodyBold);
            cboStatus = Ui.Combo(this, 15, 31, 160, "All", "Processing", "Shipped", "Delivered");
            cboStatus.SelectedIndexChanged += Filter_Changed;
            Ui.Label(this, "Items of your brand only. Status moves forward only: Processing \u2192 Shipped \u2192 Delivered.", 195, 36, 600, Theme.Small, Theme.Muted);

            grid = Ui.Grid(this, 15, 78, 790, 340);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            lblCount = Ui.Label(this, "", 15, 426, 300, Theme.Small, Theme.Muted); lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnShip = Ui.Button(this, "Mark as Shipped", 15, 450, 150, ButtonStyle.Gold, btnShip_Click); btnShip.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDeliver = Ui.Button(this, "Mark as Delivered", 175, 450, 160, ButtonStyle.Black, btnDeliver_Click); btnDeliver.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ResumeLayout(true);
        }
    }
}
