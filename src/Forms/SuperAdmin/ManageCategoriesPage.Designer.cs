using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.SuperAdminArea
{
    partial class ManageCategoriesPage
    {
        private TextBox txtSearch, txtName;
        private NoveGrid grid;
        private NoveButton btnAdd, btnRename, btnDelete;
        private Label lblCount;
        private Panel pnlEdit;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "Search category", 20, 14, 300, Theme.BodyBold);
            txtSearch = Ui.Text(this, 20, 31, 300, false, 60); txtSearch.Height = 28;
            txtSearch.TextChanged += txtSearch_TextChanged;

            grid = Ui.Grid(this, 20, 78, 440, 380);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grid.SelectionChanged += grid_SelectionChanged;
            lblCount = Ui.Label(this, "", 20, 464, 300, Theme.Small, Theme.Muted); lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            pnlEdit = Ui.Card(this, 490, 78, 310, 220);
            pnlEdit.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Ui.Label(pnlEdit, "Add or edit a category", 15, 12, 280, Theme.Heading);
            Ui.Label(pnlEdit, "Category name", 15, 48, 280, Theme.BodyBold);
            txtName = Ui.Text(pnlEdit, 15, 66, 280, false, 60); txtName.Height = 28;
            btnAdd = Ui.Button(pnlEdit, "Add New", 15, 108, 130, ButtonStyle.Gold, btnAdd_Click);
            btnRename = Ui.Button(pnlEdit, "Rename Selected", 155, 108, 140, ButtonStyle.Black, btnRename_Click);
            btnDelete = Ui.Button(pnlEdit, "Delete Selected", 15, 146, 140, ButtonStyle.Danger, btnDelete_Click);
            Ui.Label(pnlEdit, "A category that still has products cannot be deleted.", 15, 184, 285, Theme.Small, Theme.Muted);
            ResumeLayout(true);
        }
    }
}
