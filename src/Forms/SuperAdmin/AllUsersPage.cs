using Nove.Controls;
using System;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Helpers;
using Nove.Repositories;
using Nove.Services;

namespace Nove.Forms.SuperAdminArea
{
    public partial class AllUsersPage : PageControl
    {
        private readonly UserRepository _users = new UserRepository();

        public AllUsersPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "All Users"; } }
        public override void OnPageShown() { Run(LoadData); }

        private void LoadData()
        {
            string type = cboType.SelectedIndex <= 0 ? null : cboType.SelectedItem.ToString();
            string status = cboStatus.SelectedIndex <= 0 ? null : cboStatus.SelectedItem.ToString();
            grid.SetData(_users.Search(txtSearch.Text.Trim(), type, status));
            grid.Center("Status").Center("UserType").Weight("UserId", 35).Weight("FullName", 120).Weight("Email", 170).Weight("CreatedAt", 80)
                .Title("UserId", "ID").Title("FullName", "Name").Title("UserType", "Type").Title("CreatedAt", "Joined");
            lblCount.Text = grid.Rows.Count + (grid.Rows.Count == 1 ? " user" : " users");
            UpdateButton();
        }

        private void UpdateButton()
        {
            string st = grid.SelectedText("Status");
            string type = grid.SelectedText("UserType");
            btnToggle.Enabled = st != null && type != "SuperAdmin";
            btnToggle.Text = st == "Inactive" ? "Activate User" : "Deactivate User";
        }

        private void btnSearch_Click(object sender, EventArgs e) { Run(LoadData); }
        private void Filter_Changed(object sender, EventArgs e) { Run(LoadData); }
        private void grid_SelectionChanged(object sender, EventArgs e) { UpdateButton(); }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear(); cboType.SelectedIndex = 0; cboStatus.SelectedIndex = 0;
            Run(LoadData);
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("UserId");
            if (id == 0) return;
            if (id == SessionContext.CurrentUser.UserId) { Ui.Warn("You cannot deactivate your own account."); return; }
            bool activate = grid.SelectedText("Status") == "Inactive";
            string name = grid.SelectedText("FullName");
            if (!Ui.Confirm((activate ? "Activate " : "Deactivate ") + name + "?" + (activate ? "" : "\n\nThey will not be able to log in until you activate the account again."))) return;
            Run(delegate { _users.SetStatus(id, activate ? "Active" : "Inactive"); LoadData(); });
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
        }
    }
}
