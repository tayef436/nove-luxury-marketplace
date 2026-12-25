using Nove.Controls;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    public partial class ProductManagementPage : PageControl
    {
        private readonly ProductRepository _products = new ProductRepository();
        private readonly CategoryRepository _cats = new CategoryRepository();
        private bool _loading;

        public ProductManagementPage() { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "Product Management"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                _loading = true;
                IList<Category> cats = _cats.GetAll();
                cboCategory.Items.Clear();
                foreach (Category c in cats) cboCategory.Items.Add(c);
                if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
                cboFilter.Items.Clear(); cboFilter.Items.Add("All");
                foreach (Category c in cats) cboFilter.Items.Add(c);
                cboFilter.SelectedIndex = 0;
                _loading = false;
                LoadGrid();
                ClearForm();
            });
        }

        private void LoadGrid()
        {
            if (_loading) return;
            var cat = cboFilter.SelectedItem as Category;
            grid.SetData(_products.ForShop(MyShopId, txtSearch.Text.Trim(), cat == null ? (int?)null : cat.CategoryId), "Price");
            grid.HideCols("ProductId", "CategoryId", "Category", "MinStock", "Description")
                .Center("Stock").Center("Code").Weight("Code", 40).Weight("Name", 170).Weight("Price", 70).Weight("Stock", 45).Weight("AuthCertNo", 130)
                .Title("Code", "ID").Title("Name", "Product").Title("AuthCertNo", "Cert No.");
            lblCount.Text = grid.Rows.Count + (grid.Rows.Count == 1 ? " product" : " products");
            ShowSelected();
        }

        private void ShowSelected()
        {
            int id = grid.SelectedInt("ProductId");
            bool has = id != 0;
            btnUpdate.Enabled = btnDelete.Enabled = has;
            if (!has) return;
            _selectedId = id;
            txtName.Text = grid.SelectedText("Name");
            int cat = grid.SelectedInt("CategoryId");
            foreach (object o in cboCategory.Items) if (((Category)o).CategoryId == cat) cboCategory.SelectedItem = o;
            txtPrice.Text = Convert.ToDecimal(grid.SelectedValue("Price")).ToString("0.##", CultureInfo.InvariantCulture);
            txtStock.Text = grid.SelectedText("Stock");
            txtMin.Text = grid.SelectedText("MinStock");
            txtDesc.Text = grid.SelectedText("Description") ?? "";
            txtCert.Text = grid.SelectedText("AuthCertNo") ?? "";
            ClearErrors();
        }

        private int _selectedId;

       private void ClearErrors()
{
    Ui.SetError(txtName, errName, null); Ui.SetError(txtPrice, errPrice, null);
    Ui.SetError(txtStock, errStock, null); Ui.SetError(txtMin, errStock, null);
}
        private void ClearForm()
        {
            _selectedId = 0;
            txtName.Clear(); txtPrice.Clear(); txtStock.Text = "0"; txtMin.Text = "5"; txtDesc.Clear(); txtCert.Clear();
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            ClearErrors();
            grid.ClearSelection();
            btnUpdate.Enabled = btnDelete.Enabled = false;
            txtName.Focus();
        }

        /// <summary>Reads the form into a Product. The model's property setters do the validation and throw NoveException.</summary>
        private Product ReadForm()
        {
            ClearErrors();
            if (!Validator.HasText(txtName.Text, 150)) { Ui.SetError(txtName, errName, "Product name is required"); throw new NoveException("Enter the product name."); }
            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price <= 0)
            { Ui.SetError(txtPrice, errPrice, "Price must be a positive number"); throw new NoveException("Enter a valid price (a number greater than 0)."); }
            int stock, min;
            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0) { Ui.SetError(txtStock, errStock, "Stock must be 0 or more"); throw new NoveException("Stock must be a whole number, 0 or more."); }
            if (!int.TryParse(txtMin.Text.Trim(), out min) || min < 0) { Ui.SetError(txtMin, errStock, "Min stock must be 0 or more"); throw new NoveException("Minimum stock must be a whole number, 0 or more."); }
            var cat = cboCategory.SelectedItem as Category;
            if (cat == null) throw new NoveException("Choose a category.");

            return new Product
            {
                ProductId = _selectedId, ShopId = MyShopId, CategoryId = cat.CategoryId, Name = txtName.Text, Price = price, Stock = stock,
                MinStock = min, Description = txtDesc.Text, AuthCertNo = txtCert.Text
            };
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                Product p = ReadForm();
                p.ProductId = 0;
                _products.Add(p);
                LoadGrid(); ClearForm();
                Ui.Info("Product added.");
            });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { Ui.Info("Select a product from the list first."); return; }
            Run(delegate
            {
                Product p = ReadForm();
                if (!_products.Update(p)) throw new NoveException("The product could not be updated (it may have been removed).");
                int keep = _selectedId;
                LoadGrid();
                grid.SelectWhere("ProductId", keep);
                Ui.Info("Product updated.");
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) { Ui.Info("Select a product from the list first."); return; }
            if (!Ui.Confirm("Delete \"" + txtName.Text + "\"?\n\nIts offers and reviews will be removed too. A product that already has orders cannot be deleted.", "Delete product")) return;
            Run(delegate { _products.Delete(_selectedId, MyShopId); LoadGrid(); ClearForm(); });
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearForm(); }
        private void btnSearch_Click(object sender, EventArgs e) { Run(LoadGrid); }
        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e) { Run(LoadGrid); }
        private void grid_SelectionChanged(object sender, EventArgs e) { if (!_loading) ShowSelected(); }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
        }
    }
}
