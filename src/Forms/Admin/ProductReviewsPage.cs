using System;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    /// <summary>Read-only: a brand owner can see the reviews of own products but cannot delete them (only the Super Admin can).</summary>
    public partial class ProductReviewsPage : PageControl
    {
        private readonly ReviewRepository _reviews = new ReviewRepository();

        public ProductReviewsPage()
        {
            InitializeComponent();
        }

        public override string PageTitle { get { return "Product Reviews"; } }

        public override void OnPageShown()
        {
            grid.SetData(_reviews.ForShop(MyShopId));
            grid.Center("Rating").Weight("Product", 140).Weight("Rating", 45).Weight("Comment", 280).Weight("ReviewDate", 70).Title("ReviewDate", "Date");
        }
    }
}
