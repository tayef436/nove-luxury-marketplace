using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.AdminArea
{
    partial class ManageOffersPage
    {
        private ComboBox cboProduct;
        private NumericUpDown numDiscount;
        private DateTimePicker dtStart, dtEnd;
        private Label lblPreview;
        private NoveButton btnAdd, btnUpdate, btnDelete;
        private NoveGrid grid;
        private Panel card;

        private void BuildUi()
        {
            SuspendLayout();
            card = Ui.Card(this, 15, 12, 255, 330);
            Ui.Label(card, "Product", 10, 10, 235, Theme.BodyBold);
            cboProduct = Ui.Combo(card, 10, 27, 235);
            cboProduct.SelectedIndexChanged += Preview_Changed;
            Ui.Label(card, "Discount (%)", 10, 62, 235, Theme.BodyBold);
            numDiscount = new NumericUpDown { Left = 10, Top = 79, Width = 100, Minimum = 1, Maximum = 90, Value = 10, Font = Theme.Body };
            numDiscount.ValueChanged += Preview_Changed;
            card.Controls.Add(numDiscount);
            Ui.Label(card, "Start date", 10, 114, 110, Theme.BodyBold);
            Ui.Label(card, "End date", 135, 114, 110, Theme.BodyBold);
            dtStart = NewDate(card, 10, 131); dtEnd = NewDate(card, 135, 131);
            lblPreview = Ui.Label(card, "", 10, 168, 235, Theme.Small, Theme.Muted); lblPreview.Height = 34; lblPreview.AutoSize = false;
            btnAdd = Ui.Button(card, "Add Offer", 10, 215, 110, ButtonStyle.Gold, btnAdd_Click);
            btnUpdate = Ui.Button(card, "Update", 128, 215, 80, ButtonStyle.Black, btnUpdate_Click);
            btnDelete = Ui.Button(card, "Delete", 10, 253, 110, ButtonStyle.Danger, btnDelete_Click);
            Ui.Label(card, "One product cannot have two overlapping offers. The discounted price is used in the customer's cart and invoice.", 10, 289, 235, Theme.Small, Theme.Muted).Height = 32;

            grid = Ui.Grid(this, 285, 12, 520, 480);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            ResumeLayout(true);
        }

        private static DateTimePicker NewDate(Control parent, int x, int y)
        {
            var d = new DateTimePicker { Left = x, Top = y, Width = 110, Format = DateTimePickerFormat.Custom, CustomFormat = "dd MMM yyyy", Font = Theme.Body };
            parent.Controls.Add(d);
            return d;
        }
    }
}
