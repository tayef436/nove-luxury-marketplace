using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.SuperAdminArea
{
    partial class ManageBrandsPage
    {
        private TextBox txtSearch;
        private ComboBox cboStatus, cboRating;
        private NoveButton btnSearch, btnClear, btnApprove, btnReject, btnSuspend, btnCommission, btnDelete;
        private NoveGrid grid;
        private Label lblCount;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "Search brand / owner", 20, 14, 230, Theme.BodyBold);
            txtSearch = Ui.Text(this, 20, 31, 230, false, 100); txtSearch.Height = 28;
            Ui.Label(this, "Status", 260, 14, 130, Theme.BodyBold);
            cboStatus = Ui.Combo(this, 260, 31, 130, "All", "Pending", "Approved", "Rejected", "Suspended");
            Ui.Label(this, "Avg Rating", 400, 14, 150, Theme.BodyBold);
            cboRating = Ui.Combo(this, 400, 31, 150, "All Ratings", "Below 2.5", "2.5 to 3.9", "4.0 and above", "No reviews yet");
            btnSearch = Ui.Button(this, "Search", 560, 31, 80, ButtonStyle.Black, btnSearch_Click);
            btnClear = Ui.Button(this, "Clear", 648, 31, 70, ButtonStyle.Outline, btnClear_Click);
            AcceptButtonHook(txtSearch);
            cboStatus.SelectedIndexChanged += Filter_Changed; cboRating.SelectedIndexChanged += Filter_Changed;

            grid = Ui.Grid(this, 20, 78, 780, 330);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            lblCount = Ui.Label(this, "", 20, 416, 300, Theme.Small, Theme.Muted);
            lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnApprove = Ui.Button(this, "Approve", 20, 440, 100, ButtonStyle.Gold, btnApprove_Click);
            btnReject = Ui.Button(this, "Reject", 130, 440, 100, ButtonStyle.Danger, btnReject_Click);
            btnSuspend = Ui.Button(this, "Suspend", 240, 440, 100, ButtonStyle.Outline, btnSuspend_Click);
            btnCommission = Ui.Button(this, "Set Commission", 350, 440, 130, ButtonStyle.Outline, btnCommission_Click);
            btnDelete = Ui.Button(this, "Delete Brand", 490, 440, 120, ButtonStyle.Danger, btnDelete_Click);
            foreach (NoveButton b in new[] { btnApprove, btnReject, btnSuspend, btnCommission, btnDelete }) b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            Resize += (s, e) => { grid.Width = ClientSize.Width - 40; grid.Height = Math.Max(120, ClientSize.Height - 78 - 110); };
            ResumeLayout(true);
        }

        private void AcceptButtonHook(TextBox box)
        {
            box.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
        }
    }
}
