using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;

namespace Nove.Forms.Dialogs
{
    /// <summary>Modal "Write Review" window (mock-up 17). Saves through ReviewRepository, which enforces "delivered + once".</summary>
    public class ReviewDialog : Form
    {
        private readonly int _customerId, _productId;
        private readonly StarRating _stars = new StarRating();
        private readonly TextBox _comment = new TextBox();
        private readonly Label _count, _error;
        private readonly ReviewRepository _reviews = new ReviewRepository();

        public ReviewDialog(int customerId, int productId, string productName, string brand, string orderNo)
        {
            _customerId = customerId; _productId = productId;
            Text = "Write a Review";
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent; ClientSize = new Size(440, 330); BackColor = Color.White; Font = Theme.Body;

            Ui.Label(this, "Write a Review", 20, 14, 400, Theme.Heading);
            Ui.Label(this, productName + "  \u00B7  " + brand + "  \u00B7  " + orderNo, 20, 44, 400, Theme.Body, Theme.Muted);

            Ui.Label(this, "Your rating", 20, 76, 200, Theme.BodyBold);
            _stars.Left = 20; _stars.Top = 94; Controls.Add(_stars);
            _error = Ui.ErrorLabel(this, 20, 130, 400);

            Ui.Label(this, "Your comment (optional)", 20, 152, 300, Theme.BodyBold);
            _comment.Left = 20; _comment.Top = 170; _comment.Width = 400; _comment.Height = 80; _comment.Multiline = true; _comment.MaxLength = 500;
            _comment.BorderStyle = BorderStyle.FixedSingle; _comment.Font = Theme.Body; _comment.ScrollBars = ScrollBars.Vertical;
            Controls.Add(_comment);
            _count = Ui.Label(this, "0 / 500", 350, 252, 70, Theme.Small, Theme.Muted); _count.TextAlign = ContentAlignment.MiddleRight;
            _comment.TextChanged += (s, e) => _count.Text = _comment.TextLength + " / 500";

            var submit = Ui.Button(this, "Submit Review", 20, 282, 150, ButtonStyle.Gold, Submit_Click, 32);
            var cancel = Ui.Button(this, "Cancel", 180, 282, 90, ButtonStyle.Outline, null, 32);
            cancel.DialogResult = DialogResult.Cancel;
            CancelButton = cancel;
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (_stars.Value == 0) { _error.Text = "\u2716 Please choose a rating from 1 to 5 stars"; _error.Visible = true; return; }
            _error.Visible = false;
            bool ok = Ui.Guard(delegate
            {
                _reviews.Add(new Review { CustomerId = _customerId, ProductId = _productId, Rating = _stars.Value, Comment = _comment.Text });
            }, "Write a Review");
            if (ok) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
