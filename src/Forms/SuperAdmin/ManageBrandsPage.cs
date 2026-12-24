using System.Drawing;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Controls;
using Nove.DataAccess;
using Nove.Forms.Dialogs;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.SuperAdminArea
{
    public partial class ManageBrandsPage : PageControl
    {
        private readonly ShopRepository _shops = new ShopRepository();
        private readonly string _initialStatus;
        private readonly bool _initialLowRated;

        public ManageBrandsPage(string initialStatus = null, bool lowRated = false)
        {
            _initialStatus = initialStatus;
            _initialLowRated = lowRated;
            InitializeComponent(); WireUp();
        }

        public override string PageTitle { get { return "Manage Brands"; } }

        public override void OnPageShown()
        {
            if (_initialStatus != null) cboStatus.SelectedItem = _initialStatus;
            if (_initialLowRated) cboRating.SelectedIndex = 1;   // "Below 2.5"
            LoadData();
        }

        private void LoadData()
        {
            string status = cboStatus.SelectedIndex <= 0 ? null : cboStatus.SelectedItem.ToString();
            DataTable dt = _shops.BrandGrid(txtSearch.Text.Trim(), status);
            DataView dv = dt.DefaultView;
            switch (cboRating.SelectedIndex)
            {
                case 1: dv.RowFilter = "AvgRating < 2.5"; break;
                case 2: dv.RowFilter = "AvgRating >= 2.5 AND AvgRating < 4"; break;
                case 3: dv.RowFilter = "AvgRating >= 4"; break;
                case 4: dv.RowFilter = "AvgRating IS NULL"; break;
                default: dv.RowFilter = ""; break;
            }
            grid.SetData(dv.ToTable());
            grid.HideCols("ShopId").Center("Status").Center("Products").Center("AvgRating").Center("Commission %")
                .Title("AvgRating", "Rating").Title("Commission %", "Comm.").Weight("Brand", 190).Weight("Owner", 150).Weight("Products", 70).Weight("AvgRating", 60);
            lblCount.Text = grid.Rows.Count + (grid.Rows.Count == 1 ? " brand" : " brands");
            UpdateButtons();
        }

        private void UpdateButtons()
        {
            string st = grid.SelectedText("Status");
            bool any = st != null;
            btnApprove.Enabled = any && st != "Approved";
            btnReject.Enabled = any && st == "Pending";
            btnSuspend.Enabled = any && st == "Approved";
            btnCommission.Enabled = any;
            btnDelete.Enabled = any;
        }

        private void btnSearch_Click(object sender, EventArgs e) { Run(LoadData); }
        private void Filter_Changed(object sender, EventArgs e) { Run(LoadData); }
        private void grid_SelectionChanged(object sender, EventArgs e) { UpdateButtons(); }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear(); cboStatus.SelectedIndex = 0; cboRating.SelectedIndex = 0;
            Run(LoadData);
        }

        private void ChangeStatus(string newStatus, string verb)
        {
            int id = grid.SelectedInt("ShopId");
            if (id == 0) { Ui.Info("Select a brand first."); return; }
            string name = grid.SelectedText("Brand");
            if (!Ui.Confirm(verb + " \"" + name + "\"?")) return;
            Run(delegate { _shops.SetStatus(id, newStatus); LoadData(); });
        }

        private void btnApprove_Click(object sender, EventArgs e) { ChangeStatus("Approved", "Approve"); }
        private void btnReject_Click(object sender, EventArgs e) { ChangeStatus("Rejected", "Reject"); }
        private void btnSuspend_Click(object sender, EventArgs e) { ChangeStatus("Suspended", "Suspend (its products will be hidden from customers)"); }

        private void btnCommission_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("ShopId");
            if (id == 0) return;
            string current = (grid.SelectedText("Commission %") ?? "10").Replace("%", "");
            decimal start; decimal.TryParse(current, out start);
            using (var d = new NumberPromptDialog("Commission", "Commission rate", "Nove's cut of every sale of \"" + grid.SelectedText("Brand") + "\" (percent, 0 - 100)", 0, 100, start, 2))
            {
                if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
                Run(delegate { _shops.SetCommission(id, d.Value); LoadData(); });
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("ShopId");
            if (id == 0) { Ui.Info("Select a brand first."); return; }
            string name = grid.SelectedText("Brand");
            if (!Ui.Confirm("Delete \"" + name + "\" permanently?\n\nIts products, offers, reviews and the owner account will be removed. This cannot be undone.\n\n(A brand that already has orders can only be suspended.)", "Delete brand")) return;
            Run(delegate { _shops.Delete(id); LoadData(); });
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            AcceptButtonHook(txtSearch);
            Resize += (s, e) => { grid.Width = ClientSize.Width - 40; grid.Height = Math.Max(120, ClientSize.Height - 78 - 110); };
        }

        private void AcceptButtonHook(TextBox box)
        {
            box.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
        }
    }
}
