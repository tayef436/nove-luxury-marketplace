using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.Shared
{
    partial class ProfilePage
    {
        private TextBox txtName, txtEmail, txtPhone, txtAddress, txtBrand, txtBrandAddress, txtCurrent, txtNew, txtConfirm;
        private Label lblBrandInfo;
        private NoveButton btnSave, btnPassword;
        private Panel cardDetails, cardPassword;

        private void BuildUi(bool brand)
        {
            SuspendLayout();
            cardDetails = Ui.Card(this, 15, 12, 430, brand ? 440 : 330);
            Ui.Label(cardDetails, "Account details", 15, 10, 400, Theme.Heading);
            int y = 46;
            Ui.Label(cardDetails, "Full Name", 15, y, 400, Theme.BodyBold); txtName = Ui.Text(cardDetails, 15, y + 17, 400, false, 100); txtName.Height = 28; y += 56;
            Ui.Label(cardDetails, "Email (cannot be changed)", 15, y, 400, Theme.BodyBold); txtEmail = Ui.Text(cardDetails, 15, y + 17, 400); txtEmail.Height = 28; txtEmail.ReadOnly = true; txtEmail.BackColor = Theme.Page; y += 56;
            Ui.Label(cardDetails, "Phone", 15, y, 400, Theme.BodyBold); txtPhone = Ui.Text(cardDetails, 15, y + 17, 400, false, 20); txtPhone.Height = 28; y += 56;
            Ui.Label(cardDetails, brand ? "Owner address" : "Delivery address", 15, y, 400, Theme.BodyBold); txtAddress = Ui.Text(cardDetails, 15, y + 17, 400, false, 200); txtAddress.Height = 28; y += 56;
            if (brand)
            {
                Ui.Label(cardDetails, "Brand name", 15, y, 400, Theme.BodyBold); txtBrand = Ui.Text(cardDetails, 15, y + 17, 400, false, 100); txtBrand.Height = 28; y += 56;
                Ui.Label(cardDetails, "Brand address", 15, y, 400, Theme.BodyBold); txtBrandAddress = Ui.Text(cardDetails, 15, y + 17, 400, false, 200); txtBrandAddress.Height = 28; y += 56;
                lblBrandInfo = Ui.Label(cardDetails, "", 15, y - 4, 400, Theme.Small, Theme.Muted); y += 22;
            }
            btnSave = Ui.Button(cardDetails, "Save Changes", 15, y + 4, 140, ButtonStyle.Gold, btnSave_Click, 30);
            cardDetails.Height = y + 50;

            cardPassword = Ui.Card(this, 460, 12, 340, 270);
            Ui.Label(cardPassword, "Change password", 15, 10, 300, Theme.Heading);
            Ui.Label(cardPassword, "Current password", 15, 46, 310, Theme.BodyBold); txtCurrent = Ui.Text(cardPassword, 15, 63, 310, true, 60); txtCurrent.Height = 28;
            Ui.Label(cardPassword, "New password (min. 6 characters)", 15, 102, 310, Theme.BodyBold); txtNew = Ui.Text(cardPassword, 15, 119, 310, true, 60); txtNew.Height = 28;
            Ui.Label(cardPassword, "Confirm new password", 15, 158, 310, Theme.BodyBold); txtConfirm = Ui.Text(cardPassword, 15, 175, 310, true, 60); txtConfirm.Height = 28;
            btnPassword = Ui.Button(cardPassword, "Change Password", 15, 218, 160, ButtonStyle.Black, btnPassword_Click, 30);
            ResumeLayout(true);
        }
    }
}
