using System;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.SuperAdminArea
{
    partial class AllUsersPage
    {
        private TextBox txtSearch;
        private ComboBox cboType, cboStatus;
        private NoveButton btnSearch, btnClear, btnToggle;
        private NoveGrid grid;
        private Label lblCount;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "Search name / email", 20, 14, 230, Theme.BodyBold);
            txtSearch = Ui.Text(this, 20, 31, 230, false, 100); txtSearch.Height = 28;
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
            Ui.Label(this, "Type", 260, 14, 130, Theme.BodyBold);
            cboType = Ui.Combo(this, 260, 31, 130, "All", "SuperAdmin", "Admin", "Customer");
            Ui.Label(this, "Status", 400, 14, 130, Theme.BodyBold);
            cboStatus = Ui.Combo(this, 400, 31, 130, "All", "Active", "Inactive");
            btnSearch = Ui.Button(this, "Search", 540, 31, 80, ButtonStyle.Black, btnSearch_Click);
            btnClear = Ui.Button(this, "Clear", 628, 31, 70, ButtonStyle.Outline, btnClear_Click);
            cboType.SelectedIndexChanged += Filter_Changed; cboStatus.SelectedIndexChanged += Filter_Changed;

            grid = Ui.Grid(this, 20, 78, 780, 340);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            lblCount = Ui.Label(this, "", 20, 426, 300, Theme.Small, Theme.Muted); lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnToggle = Ui.Button(this, "Deactivate User", 20, 450, 150, ButtonStyle.Outline, btnToggle_Click); btnToggle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ResumeLayout(true);
        }
    }
}
