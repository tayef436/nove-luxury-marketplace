using Nove.Controls;
using System.Drawing;
using System;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.Helpers;
using Nove.Repositories;

namespace Nove.Forms.SuperAdminArea
{
    public partial class ModerateReviewsPage : PageControl
    {
        private readonly ReviewRepository _reviews = new ReviewRepository();
        private readonly ShopRepository _shops = new ShopRepository();
        private bool _loading;

        public ModerateReviewsPage() { InitializeComponent(); }

        public override string PageTitle { get { return "Moderate Reviews"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                _loading = true;
                cboBrand.Items.Clear(); cboBrand.Items.Add("All Brands");
                foreach (var s in _shops.GetAll()) cboBrand.Items.Add(s);
                cboBrand.DisplayMember = "ShopName";
                cboBrand.SelectedIndex = 0;
                _loading = false;
                LoadData();
            });
        }

        private void LoadData()
        {
            if (_loading) return;
            int? shop = null;
            var selected = cboBrand.SelectedItem as Nove.Models.Shop;
            if (selected != null) shop = selected.ShopId;
            int lo = 1, hi = 5;
            switch (cboStars.SelectedIndex)
            {
                case 1: lo = 1; hi = 2; break;
                case 2: lo = 3; hi = 3; break;
                case 3: lo = 4; hi = 5; break;
            }
            grid.SetData(_reviews.Moderation(shop, lo, hi));
            grid.HideCols("ReviewId").Center("Rating").Weight("Customer", 100).Weight("Product", 130).Weight("Brand", 110).Weight("Rating", 45).Weight("Comment", 220).Weight("ReviewDate", 80)
                .Title("ReviewDate", "Date");
            lblCount.Text = grid.Rows.Count + (grid.Rows.Count == 1 ? " review" : " reviews");
            ShowComment();
        }

        private void ShowComment()
        {
            string c = grid.SelectedText("Comment");
            txtComment.Text = c == null ? (grid.Rows.Count == 0 ? "No reviews match these filters." : "(no written comment)") : c;
            btnDelete.Enabled = grid.SelectedInt("ReviewId") != 0;
        }

        private void Filter_Changed(object sender, EventArgs e) { Run(LoadData); }
        private void grid_SelectionChanged(object sender, EventArgs e) { ShowComment(); }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = grid.SelectedInt("ReviewId");
            if (id == 0) return;
            if (!Ui.Confirm("Delete this review by " + grid.SelectedText("Customer") + " for \"" + grid.SelectedText("Product") + "\"?\n\nThe brand's average rating will be recalculated.", "Delete review")) return;
            Run(delegate { _reviews.Delete(id); LoadData(); });
        }
    }
}
