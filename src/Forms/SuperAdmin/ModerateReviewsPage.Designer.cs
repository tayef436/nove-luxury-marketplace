using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.SuperAdminArea
{
    partial class ModerateReviewsPage
    {
        private ComboBox cboBrand, cboStars;
        private NoveGrid grid;
        private TextBox txtComment;
        private NoveButton btnDelete;
        private Label lblCount;

        private void BuildUi()
        {
            SuspendLayout();
            Ui.Label(this, "Brand", 20, 14, 220, Theme.BodyBold);
            cboBrand = Ui.Combo(this, 20, 31, 220, "All Brands");
            Ui.Label(this, "Rating", 250, 14, 160, Theme.BodyBold);
            cboStars = Ui.Combo(this, 250, 31, 160, "All ratings", "1-2 stars", "3 stars", "4-5 stars");
            cboBrand.SelectedIndexChanged += Filter_Changed; cboStars.SelectedIndexChanged += Filter_Changed;

            grid = Ui.Grid(this, 20, 78, 780, 290);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.SelectionChanged += grid_SelectionChanged;
            lblCount = Ui.Label(this, "", 20, 374, 300, Theme.Small, Theme.Muted); lblCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            var lbl = Ui.Label(this, "Full comment", 20, 396, 200, Theme.BodyBold); lbl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtComment = new TextBox { Left = 20, Top = 414, Width = 640, Height = 60, Multiline = true, ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = Theme.Body, ScrollBars = ScrollBars.Vertical };
            txtComment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Controls.Add(txtComment);
            btnDelete = Ui.Button(this, "Delete Review", 670, 414, 130, ButtonStyle.Danger, btnDelete_Click); btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ResumeLayout(true);
        }
    }
}
