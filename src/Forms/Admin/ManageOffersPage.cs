using Nove.Controls;
using System.Drawing;
using System;
using System.Data;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    public partial class ManageOffersPage : PageControl
    {
        private readonly OfferRepository _offers = new OfferRepository();
        private readonly ProductRepository _products = new ProductRepository();
        private int _selectedOffer;

        public ManageOffersPage() { InitializeComponent(); }

        public override string PageTitle { get { return "Manage Offers"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                cboProduct.Items.Clear();
                foreach (DataRow r in _products.ForShop(MyShopId, "", null).Rows)
                    cboProduct.Items.Add(new ProductChoice { Id = Convert.ToInt32(r["ProductId"]), Name = r["Name"].ToString(), Price = Convert.ToDecimal(r["Price"]) });
                if (cboProduct.Items.Count > 0) cboProduct.SelectedIndex = 0;
                dtStart.Value = DateTime.Today; dtEnd.Value = DateTime.Today.AddDays(14);
                numDiscount.Value = 10;
                LoadData();
            });
        }

        private sealed class ProductChoice
        {
            public int Id; public string Name; public decimal Price;
            public override string ToString() { return Name; }
        }

        private void LoadData()
        {
            grid.SetData(_offers.ForShop(MyShopId), "OfferPrice");
            grid.HideCols("OfferId").Center("Discount %").Center("Status").Weight("Product", 150).Weight("Discount %", 60).Weight("Status", 65).Weight("OfferPrice", 80)
                .Title("OfferPrice", "Offer Price").Title("StartDate", "Start").Title("EndDate", "End");
            ShowSelected();
            UpdatePreview();
        }

        private void ShowSelected()
        {
            _selectedOffer = grid.SelectedInt("OfferId");
            btnUpdate.Enabled = btnDelete.Enabled = _selectedOffer != 0;
            if (_selectedOffer == 0) return;
            string product = grid.SelectedText("Product");
            foreach (object o in cboProduct.Items) if (((ProductChoice)o).Name == product) cboProduct.SelectedItem = o;
            numDiscount.Value = Convert.ToDecimal(grid.SelectedValue("Discount %"));
            dtStart.Value = Convert.ToDateTime(grid.SelectedValue("StartDate"));
            dtEnd.Value = Convert.ToDateTime(grid.SelectedValue("EndDate"));
        }

        private void UpdatePreview()
        {
            var p = cboProduct.SelectedItem as ProductChoice;
            lblPreview.Text = p == null ? "" : "List price BDT " + Money.Format(p.Price) + "  \u2192  offer price BDT " + Money.Format(Math.Round(p.Price * (100 - numDiscount.Value) / 100m, 2));
        }

        private Offer ReadForm()
        {
            var p = cboProduct.SelectedItem as ProductChoice;
            if (p == null) throw new NoveException("You have no products yet. Add a product first.");
            return new Offer { OfferId = _selectedOffer, ProductId = p.Id, DiscountPercent = (int)numDiscount.Value, StartDate = dtStart.Value.Date, EndDate = dtEnd.Value.Date };
        }

        private void grid_SelectionChanged(object sender, EventArgs e) { ShowSelected(); UpdatePreview(); }
        private void Preview_Changed(object sender, EventArgs e) { UpdatePreview(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run(delegate { _offers.AddForShop(ReadForm(), MyShopId); LoadData(); Ui.Info("Offer created."); });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedOffer == 0) { Ui.Info("Select an offer first."); return; }
            Run(delegate
            {
                int keep = _selectedOffer;
                if (!_offers.UpdateForShop(ReadForm(), MyShopId)) throw new NoveException("The offer could not be updated.");
                LoadData(); grid.SelectWhere("OfferId", keep);
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedOffer == 0) { Ui.Info("Select an offer first."); return; }
            if (!Ui.Confirm("Delete this offer?")) return;
            Run(delegate { _offers.DeleteForShop(_selectedOffer, MyShopId); LoadData(); });
        }
    }
}
