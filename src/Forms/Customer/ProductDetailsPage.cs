using Nove.Controls;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;
using Nove.Services;

namespace Nove.Forms.CustomerArea
{
    public partial class ProductDetailsPage : PageControl
    {
        private readonly int _productId;
        private readonly ProductRepository _products = new ProductRepository();
        private readonly ReviewRepository _reviews = new ReviewRepository();
        private readonly CartService _cart = new CartService();
        private Product _product;

        public ProductDetailsPage(int productId) : base(new Size(1000, 490))
        {
            _productId = productId;
            InitializeComponent();
        }

        public override string PageTitle { get { return _product == null ? "Product Details" : _product.Name; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                _product = _products.GetById(_productId);
                if (_product == null) throw new NoveException("This product is no longer available.");
                lblName.Text = _product.Name;
                string rating = _product.ReviewCount == 0 ? "no reviews yet" : "Rating " + _product.AvgRating.ToString("0.0") + " (" + _product.ReviewCount + (_product.ReviewCount == 1 ? " review)" : " reviews)");
                lblMeta.Text = "by " + _product.ShopName + "   |   Category: " + _product.CategoryName + "   |   " + rating;

                decimal effective = new OfferAwarePricing().UnitPrice(_product.Price, _product.DiscountPercent);
                lblPrice.Text = "BDT " + Money.Format(effective);
                lblWas.Visible = _product.HasOffer;
                lblWas.Text = _product.HasOffer ? "BDT " + Money.Format(_product.Price) + "   (-" + _product.DiscountPercent + "% offer)" : "";

                string avail = _product.Stock == 0 ? "Out of stock" : _product.Stock <= _product.MinStock ? "Low stock - only " + _product.Stock + " left" : "In Stock";
                lblInfo.Text = (string.IsNullOrWhiteSpace(_product.Description) ? "" : _product.Description + "\n") +
                               (string.IsNullOrWhiteSpace(_product.AuthCertNo) ? "" : "Authenticity Cert. No.: " + _product.AuthCertNo + "\n") +
                               "Availability: " + avail;

                int max = Math.Min(_product.Stock, CartService.MaxPerLine);
                numQty.Maximum = Math.Max(1, max); numQty.Value = 1;
                btnAdd.Enabled = _product.Stock > 0;
                pnlImage.Invalidate();

                gridReviews.SetData(_reviews.ForProduct(_productId));
                gridReviews.Center("Rating").Weight("Reviewer", 120).Weight("Rating", 60).Weight("Comment", 480).Weight("ReviewDate", 90).Title("ReviewDate", "Date");
                lblReviews.Text = "Customer Reviews (" + gridReviews.Rows.Count + ")";
            });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                _cart.Add(Me.UserId, _productId, (int)numQty.Value);
                if (Ui.Confirm("Added " + numQty.Value + " x " + _product.Name + " to your cart.\n\nGo to your cart now?", "Added to cart"))
                    Host.Open(new CartPage(), "My Cart");
            });
        }

        private void btnBack_Click(object sender, EventArgs e) { Host.Open(new BrowsePage(), "Home / Browse"); }

        /// <summary>No image upload in this version: a gold placeholder with the product's initial is drawn instead.</summary>
        private void pnlImage_Paint(object sender, PaintEventArgs e)
        {
            Rectangle r = pnlImage.ClientRectangle;
            using (var b = new LinearGradientBrush(r, Color.FromArgb(232, 214, 160), Color.FromArgb(201, 162, 75), 55f)) e.Graphics.FillRectangle(b, r);
            string letter = _product == null || string.IsNullOrEmpty(_product.Name) ? "N" : _product.Name.Substring(0, 1).ToUpperInvariant();
            TextRenderer.DrawText(e.Graphics, letter, new Font("Georgia", 70f, FontStyle.Bold), r, Color.FromArgb(120, 255, 255, 255), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            TextRenderer.DrawText(e.Graphics, "Nove", new Font("Georgia", 10f, FontStyle.Italic), new Rectangle(0, r.Height - 28, r.Width, 22), Color.FromArgb(90, 60, 20), TextFormatFlags.HorizontalCenter);
        }
    }
}
