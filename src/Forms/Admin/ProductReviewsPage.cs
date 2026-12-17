using System;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Repositories;

namespace Nove.Forms.AdminArea
{
    /// <summary>Read-only: a brand owner can see the reviews of own products but cannot delete them (only the Super Admin can).</summary>
    public class ProductReviewsPage : PageControl
    {
        private readonly ReviewRepository _reviews = new ReviewRepository();
        private readonly Nove.Controls.NoveGrid _grid;

        public ProductReviewsPage()
        {
            _grid = Nove.Helpers.Ui.Grid(this, 15, 12, 790, 480);
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        public override string PageTitle { get { return "Product Reviews"; } }

        public override void OnPageShown()
        {
            _grid.SetData(_reviews.ForShop(MyShopId));
            _grid.Center("Rating").Weight("Product", 140).Weight("Rating", 45).Weight("Comment", 280).Weight("ReviewDate", 70).Title("ReviewDate", "Date");
        }
    }
}
