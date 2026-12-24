using Nove.Controls;
using System.Drawing;
using System;
using System.Windows.Forms;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Services;

namespace Nove.Forms.Auth
{
    public partial class SignUpForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public SignUpForm()
        {
            InitializeComponent(); WireUp();
            rdoCustomer.Checked = true;
            AcceptButton = btnRegister;
            CancelButton = btnBack;
        }

        private void rdoRole_CheckedChanged(object sender, EventArgs e)
        {
            bool brand = rdoBrand.Checked;
            txtBrand.Enabled = brand;
            lblBrand.ForeColor = brand ? System.Drawing.Color.FromArgb(31, 31, 31) : Theme.Muted;
            if (!brand) { txtBrand.Clear(); Ui.SetError(txtBrand, errBrand, null); }
        }

        // ---------- live validation (red field + message, like the mock-up) ----------
        private string CheckName() { return Validator.HasText(txtName.Text, 100) ? null : "Full name is required"; }
        private string CheckEmail() { return Validator.IsEmail(txtEmail.Text) ? null : "Invalid email format"; }
        private string CheckPhone() { return Validator.IsPhone(txtPhone.Text) ? null : "Phone must be 11 digits (01XXXXXXXXX)"; }
        private string CheckPass() { return Validator.IsPassword(txtPass.Text) ? null : "Minimum 6 characters"; }
        private string CheckConfirm() { return txtConfirm.Text == txtPass.Text && txtConfirm.Text.Length > 0 ? null : "Passwords do not match"; }
        private string CheckAddress() { return Validator.HasText(txtAddress.Text, 200) ? null : "Address is required (max 200 characters)"; }
        private string CheckBrand() { return !rdoBrand.Checked || Validator.HasText(txtBrand.Text, 100) ? null : "Brand name is required"; }

        private bool ValidateAll()
        {
            string[] r =
            {
                CheckName(), CheckEmail(), CheckPhone(), CheckAddress(), CheckPass(), CheckConfirm(), CheckBrand()
            };
            Ui.SetError(txtName, errName, r[0]); Ui.SetError(txtEmail, errEmail, r[1]); Ui.SetError(txtPhone, errPhone, r[2]);
            Ui.SetError(txtAddress, errAddress, r[3]); Ui.SetError(txtPass, errPass, r[4]); Ui.SetError(txtConfirm, errConfirm, r[5]);
            Ui.SetError(txtBrand, errBrand, r[6]);
            foreach (string s in r) if (s != null) return false;
            return true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateAll()) return;
            bool brand = rdoBrand.Checked;
            bool ok = Ui.Guard(delegate
            {
                if (brand) _auth.RegisterBrand(txtName.Text, txtEmail.Text, txtPhone.Text, txtAddress.Text, txtPass.Text, txtConfirm.Text, txtBrand.Text);
                else _auth.RegisterCustomer(txtName.Text, txtEmail.Text, txtPhone.Text, txtAddress.Text, txtPass.Text, txtConfirm.Text);
            }, "Sign up");
            if (!ok) return;

            if (brand) Ui.Info("Your brand registration was received.\n\nThe Super Admin must approve \"" + txtBrand.Text.Trim() + "\" before you can log in.", "Registration complete");
            else Ui.Info("Your account has been created. You can log in now.", "Registration complete");
            Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (TextBox t in new[] { txtName, txtEmail, txtPhone, txtAddress, txtPass, txtConfirm, txtBrand }) t.Clear();
            rdoCustomer.Checked = true;
            ValidateClear();
            txtName.Focus();
        }

        private void ValidateClear()
        {
            Ui.SetError(txtName, errName, null); Ui.SetError(txtEmail, errEmail, null); Ui.SetError(txtPhone, errPhone, null);
            Ui.SetError(txtAddress, errAddress, null); Ui.SetError(txtPass, errPass, null); Ui.SetError(txtConfirm, errConfirm, null);
            Ui.SetError(txtBrand, errBrand, null);
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }

        /// <summary>Behaviour hooked up after InitializeComponent (lambdas, runtime layout).</summary>
        private void WireUp()
        {
            pnlHead.Paint += (s, e) => { using (var p = new Pen(Theme.Gold, 2)) e.Graphics.DrawLine(p, 0, 59, pnlHead.Width, 59); };
            pnlBody.Resize += (s, e) => { pnlCard.Left = Math.Max(10, (pnlBody.ClientSize.Width - pnlCard.Width) / 2); pnlCard.Top = Math.Max(10, (pnlBody.ClientSize.Height - pnlCard.Height) / 2); };
            Hook(txtName, errName, CheckName);
            Hook(txtEmail, errEmail, CheckEmail);
            Hook(txtPhone, errPhone, CheckPhone);
            Hook(txtAddress, errAddress, CheckAddress);
            Hook(txtPass, errPass, CheckPass);
            Hook(txtConfirm, errConfirm, CheckConfirm);
            txtPass.TextChanged += (s, e) => { if (txtConfirm.Text.Length > 0) Ui.SetError(txtConfirm, errConfirm, CheckConfirm()); };
            pnlCard.Left = Math.Max(10, (pnlBody.ClientSize.Width - pnlCard.Width) / 2);
            pnlCard.Top = Math.Max(10, (pnlBody.ClientSize.Height - pnlCard.Height) / 2);
        }

        private static void Hook(TextBox box, Label error, Func<string> check)
        {
            box.Leave += (s, e) => Ui.SetError(box, error, check());
            box.TextChanged += (s, e) => { if (error.Visible) Ui.SetError(box, error, check()); };
        }
    }
}
