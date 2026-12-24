using Nove.Controls;
using System.Drawing;
using System;
using System.Windows.Forms;
using Nove.AbstractClasses;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Models;
using Nove.Repositories;
using Nove.Services;

namespace Nove.Forms.Shared
{
    /// <summary>My Profile - used by both Admin (brand owner) and Customer. Brand fields only appear for brand owners.</summary>
    public partial class ProfilePage : PageControl
    {
        private readonly UserRepository _users = new UserRepository();
        private readonly ShopRepository _shops = new ShopRepository();
        private readonly AuthService _auth = new AuthService();
        private readonly bool _isBrand;

        public ProfilePage()
        {
            _isBrand = SessionContext.CurrentUser is BrandOwner;
            InitializeComponent(); WireUp();
        }

        public override string PageTitle { get { return "My Profile"; } }

        public override void OnPageShown()
        {
            Run(delegate
            {
                User u = _users.GetById(Me.UserId);
                txtName.Text = u.FullName; txtEmail.Text = u.Email; txtPhone.Text = u.Phone ?? ""; txtAddress.Text = u.Address ?? "";
                if (_isBrand)
                {
                    Shop s = _shops.GetByOwner(u.UserId);
                    txtBrand.Text = s.ShopName; txtBrandAddress.Text = s.Address ?? "";
                    lblBrandInfo.Text = "Status: " + s.Status + "      Commission rate: " + s.CommissionRate.ToString("0.##") + " %  (set by the platform owner)";
                }
                ClearPasswordBoxes();
            });
        }

        private void ClearPasswordBoxes() { txtCurrent.Clear(); txtNew.Clear(); txtConfirm.Clear(); }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                User u = _users.GetById(Me.UserId);
                u.FullName = txtName.Text;          // setters validate and throw NoveException
                u.Phone = txtPhone.Text;
                u.Address = txtAddress.Text;
                if (string.IsNullOrWhiteSpace(u.Phone)) throw new NoveException("Phone number is required.");
                if (!(u is BrandOwner) && string.IsNullOrWhiteSpace(u.Address)) throw new NoveException("Delivery address is required.");
                _users.UpdateProfile(u);

                if (_isBrand)
                {
                    Shop s = _shops.GetByOwner(u.UserId);
                    s.ShopName = txtBrand.Text; s.Address = string.IsNullOrWhiteSpace(txtBrandAddress.Text) ? null : txtBrandAddress.Text.Trim();
                    _shops.Update(s);
                    ((BrandOwner)SessionContext.CurrentUser).ShopName = s.ShopName;
                }
                SessionContext.CurrentUser.FullName = u.FullName;
                SessionContext.CurrentUser.Phone = u.Phone;
                SessionContext.CurrentUser.Address = u.Address;
                if (Host != null) Host.RefreshHeader();
                Ui.Info("Your profile has been saved.");
            });
        }

        private void btnPassword_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                _auth.ChangePassword(Me.UserId, txtCurrent.Text, txtNew.Text, txtConfirm.Text);
                ClearPasswordBoxes();
                Ui.Info("Your password has been changed.");
            });
        }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            if (!_isBrand)
            {
            lblBrandName.Visible = txtBrand.Visible = lblBrandAddress.Visible = txtBrandAddress.Visible = lblBrandInfo.Visible = false;
            lblAddress.Text = "Delivery address";
            btnSave.Top = 274;
            cardDetails.Height = 320;
            }
        }
    }
}
