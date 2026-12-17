using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.AdminArea
{
    // Layout from mock-up "08 Admin Product CRUD" (+ Description field).
    partial class ProductManagementPage
    {
        private TextBox txtName, txtPrice, txtStock, txtMin, txtDesc, txtCert, txtSearch;
        private ComboBox cboCategory, cboFilter;
        private Label errName, errPrice, errStock, lblCount;
        private NoveButton btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private NoveGrid grid;
        private Panel card;

        private void BuildUi()
        {
            SuspendLayout();
            card = Ui.Card(this, 15, 12, 255, 480);

            Ui.Label(card, "Product Name", 10, 8, 235, Theme.BodyBold);
            txtName = Ui.Text(card, 10, 25, 235, false, 150); txtName.Height = 28; errName = Ui.ErrorLabel(card, 10, 54, 235);
            Ui.Label(card, "Category", 10, 76, 235, Theme.BodyBold);
            cboCategory = Ui.Combo(card, 10, 93, 235);
            Ui.Label(card, "Price (BDT)", 10, 128, 235, Theme.BodyBold);
            txtPrice = Ui.Text(card, 10, 145, 235, false, 14); txtPrice.Height = 28; errPrice = Ui.ErrorLabel(card, 10, 174, 235);
            Ui.Label(card, "Stock", 10, 198, 112, Theme.BodyBold);
            Ui.Label(card, "Min Stock", 133, 198, 112, Theme.BodyBold);
            txtStock = Ui.Text(card, 10, 215, 112, false, 6); txtStock.Height = 28;
            txtMin = Ui.Text(card, 133, 215, 112, false, 6); txtMin.Height = 28;
            errStock = Ui.ErrorLabel(card, 10, 244, 235);
            Ui.Label(card, "Description", 10, 268, 235, Theme.BodyBold);
            txtDesc = new TextBox { Left = 10, Top = 285, Width = 235, Height = 62, Multiline = true, MaxLength = 500, BorderStyle = BorderStyle.FixedSingle, Font = Theme.Body, ScrollBars = ScrollBars.Vertical };
            card.Controls.Add(txtDesc);
            Ui.Label(card, "Authenticity Cert. No.", 10, 356, 235, Theme.BodyBold);
            txtCert = Ui.Text(card, 10, 373, 235, false, 30); txtCert.Height = 28;

            btnAdd = Ui.Button(card, "Add", 10, 420, 52, ButtonStyle.Gold, btnAdd_Click);
            btnUpdate = Ui.Button(card, "Update", 67, 420, 68, ButtonStyle.Black, btnUpdate_Click);
            btnDelete = Ui.Button(card, "Delete", 140, 420, 56, ButtonStyle.Danger, btnDelete_Click);
            btnClear = Ui.Button(card, "Clear", 201, 420, 44, ButtonStyle.Outline, btnClear_Click);

            Ui.Label(this, "Search products", 285, 12, 250, Theme.BodyBold);
            txtSearch = Ui.Text(this, 285, 29, 250, false, 100); txtSearch.Height = 28;
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
            Ui.Label(this, "Category", 545, 12, 150, Theme.BodyBold);
            cboFilter = Ui.Combo(this, 545, 29, 150);
            btnSearch = Ui.Button(this, "Search", 705, 29, 90, ButtonStyle.Black, btnSearch_Click);
            cboFilter.SelectedIndexChanged += cboFilter_SelectedIndexChanged;

            grid = Ui.Grid(this, 285, 76, 515, 400);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            lblCount = Ui.Label(this, "", 285, 482, 300, Theme.Small, Theme.Muted); lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ResumeLayout(true);
        }
    }
}
