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
    public partial class ReviewDialog : Form
    {
        private readonly int _customerId, _productId;
        private readonly ReviewRepository _reviews = new ReviewRepository();

        public ReviewDialog(int customerId, int productId, string productName, string brand, string orderNo)
        {
            _customerId = customerId; _productId = productId;
            InitializeComponent();
            lblProduct.Text = productName + "  \u00B7  " + brand + "  \u00B7  " + orderNo;
            txtComment.TextChanged += (s, e) => lblCount.Text = txtComment.TextLength + " / 500";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;   
            Close();
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (stars.Value == 0) { lblError.Text = "\u2716 Please choose a rating from 1 to 5 stars"; lblError.Visible = true; return; }
            lblError.Visible = false;
            bool ok = Ui.Guard(delegate
            {
                _reviews.Add(new Review { CustomerId = _customerId, ProductId = _productId, Rating = stars.Value, Comment = txtComment.Text });
            }, "Write a Review");
            if (ok) { DialogResult = DialogResult.OK; Close(); }
        }
    }
}
