using Nove.Controls;
using System.Drawing;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Forms.CustomerArea
{
    public partial class BrowsePage : PageControl
    {
        private readonly ProductRepository _products = new ProductRepository();
        private readonly CategoryRepository _cats = new CategoryRepository();
        private readonly ShopRepository _shops = new ShopRepository();
        private bool _loading;

        public BrowsePage() : base(new System.Drawing.Size(1000, 490)) { InitializeComponent(); WireUp(); }

        public override string PageTitle { get { return "Browse Luxury Collections"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                _loading = true;
                cboCategory.Items.Clear(); cboCategory.Items.Add("All Categories");
                foreach (Category c in _cats.GetAll()) cboCategory.Items.Add(c);
                cboCategory.SelectedIndex = 0;
                cboBrand.Items.Clear(); cboBrand.Items.Add("All Brands");
                foreach (Shop s in _shops.GetAll()) if (s.Status == "Approved") cboBrand.Items.Add(s);
                cboBrand.SelectedIndex = 0;
                _loading = false;
                LoadData();
            });
        }

        private ProductFilter ReadFilter()
        {
            var f = new ProductFilter { Keyword = txtSearch.Text.Trim(), InStockOnly = chkInStock.Checked, OffersOnly = chkOffers.Checked };
            var cat = cboCategory.SelectedItem as Category; if (cat != null) f.CategoryId = cat.CategoryId;
            var shop = cboBrand.SelectedItem as Shop; if (shop != null) f.ShopId = shop.ShopId;
            switch (cboPrice.SelectedIndex)
            {
                case 1: f.MaxPrice = 50000; break;
                case 2: f.MinPrice = 50000; f.MaxPrice = 150000; break;
                case 3: f.MinPrice = 150000; f.MaxPrice = 300000; break;
                case 4: f.MinPrice = 300000; break;
            }
            switch (cboRating.SelectedIndex) { case 1: f.MinRating = 4; break; case 2: f.MinRating = 3; break; case 3: f.MinRating = 2; break; }
            return f;
        }

        private void LoadData()
        {
            if (_loading) return;
            DataTable src = _products.Search(ReadFilter());
            var view = new DataTable();
            view.Columns.Add("ProductId", typeof(int)); view.Columns.Add("Product", typeof(string)); view.Columns.Add("Brand", typeof(string));
            view.Columns.Add("Category", typeof(string)); view.Columns.Add("Price (BDT)", typeof(decimal)); view.Columns.Add("Offer", typeof(string));
            view.Columns.Add("Rating", typeof(string)); view.Columns.Add("Stock", typeof(string));
            foreach (DataRow r in src.Rows)
            {
                int disc = Convert.ToInt32(r["DiscountPercent"]); int reviews = Convert.ToInt32(r["ReviewCount"]); int stock = Convert.ToInt32(r["Stock"]);
                view.Rows.Add(r["ProductId"], r["Name"], r["Brand"], r["Category"], r["OfferPrice"], disc > 0 ? "-" + disc + "%" : "",
                    reviews == 0 ? "-" : Convert.ToDecimal(r["AvgRating"]).ToString("0.0"), stock == 0 ? "Out of stock" : stock <= 3 ? "Only " + stock + " left" : "In stock");
            }
            grid.SetData(view, "Price (BDT)");
            grid.AddButton("Details", "[ Details ]", 70);
            grid.HideCols("ProductId").Center("Rating").Center("Offer").Center("Stock").Weight("Product", 190).Weight("Brand", 130).Weight("Category", 90)
                .Weight("Price (BDT)", 90).Weight("Offer", 50).Weight("Rating", 55).Weight("Stock", 90);
            lblCount.Text = grid.Rows.Count + (grid.Rows.Count == 1 ? " product" : " products");
            lblEmpty.Visible = grid.Rows.Count == 0;
        }

        private void OpenSelected()
        {
            int id = grid.SelectedInt("ProductId");
            if (id != 0) Host.Open(new ProductDetailsPage(id), "Home / Browse");
        }

        private void btnSearch_Click(object sender, EventArgs e) { Run(LoadData); }
        private void Filter_Changed(object sender, EventArgs e) { Run(LoadData); }
        private void grid_ButtonClicked(int row, string column) { if (column == "Details") OpenSelected(); }
        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) OpenSelected(); }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _loading = true;
            txtSearch.Clear(); cboCategory.SelectedIndex = 0; cboBrand.SelectedIndex = 0; cboPrice.SelectedIndex = 0; cboRating.SelectedIndex = 0;
            chkInStock.Checked = false; chkOffers.Checked = false;
            _loading = false;
            Run(LoadData);
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch_Click(s, EventArgs.Empty); } };
        }
    }
}
