using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.CustomerArea
{
    // Layout from mock-up "11 Customer Browse".
    partial class BrowsePage
    {
        private TextBox txtSearch;
        private ComboBox cboCategory, cboBrand, cboPrice, cboRating;
        private CheckBox chkInStock, chkOffers;
        private NoveButton btnSearch, btnClear;
        private NoveGrid grid;
        private Label lblCount, lblEmpty;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "Search by product name, brand or keyword", 20, 6, 650, Theme.BodyBold);
            txtSearch = Ui.Text(this, 20, 23, 650, false, 100); txtSearch.Height = 28;
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
            btnSearch = Ui.Button(this, "Search", 680, 23, 100, ButtonStyle.Black, btnSearch_Click);
            btnClear = Ui.Button(this, "Clear Filters", 790, 23, 120, ButtonStyle.Outline, btnClear_Click);

            Ui.Label(this, "Category", 20, 66, 225, Theme.BodyBold); cboCategory = Ui.Combo(this, 20, 83, 225, "All Categories");
            Ui.Label(this, "Brand", 255, 66, 225, Theme.BodyBold); cboBrand = Ui.Combo(this, 255, 83, 225, "All Brands");
            Ui.Label(this, "Price Range", 490, 66, 225, Theme.BodyBold);
            cboPrice = Ui.Combo(this, 490, 83, 225, "Any Price", "Under 50,000", "50,000 - 150,000", "150,000 - 300,000", "Above 300,000");
            Ui.Label(this, "Min. Rating", 725, 66, 225, Theme.BodyBold);
            cboRating = Ui.Combo(this, 725, 83, 225, "Any Rating", "4.0 and above", "3.0 and above", "2.0 and above");
            foreach (ComboBox c in new[] { cboCategory, cboBrand, cboPrice, cboRating }) c.SelectedIndexChanged += Filter_Changed;

            chkInStock = new CheckBox { Text = "In stock only", Left = 20, Top = 114, Width = 120, Font = Theme.Body, BackColor = Color.Transparent };
            chkOffers = new CheckBox { Text = "Offers only", Left = 150, Top = 114, Width = 120, Font = Theme.Body, BackColor = Color.Transparent };
            chkInStock.CheckedChanged += Filter_Changed; chkOffers.CheckedChanged += Filter_Changed;
            Controls.Add(chkInStock); Controls.Add(chkOffers);
            lblCount = Ui.Label(this, "", 780, 118, 190, Theme.Small, Theme.Muted); lblCount.TextAlign = ContentAlignment.MiddleRight;

            grid = Ui.Grid(this, 20, 140, 960, 330);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.ButtonClicked += grid_ButtonClicked;
            grid.CellDoubleClick += grid_CellDoubleClick;
            lblEmpty = Ui.Label(this, "No products match your filters.", 0, 0, 0, Theme.Body, Theme.Muted);
            lblEmpty.Left = 40; lblEmpty.Top = 180; lblEmpty.Visible = false;
            lblEmpty.BringToFront();
            ResumeLayout(true);
        }
    }
}
