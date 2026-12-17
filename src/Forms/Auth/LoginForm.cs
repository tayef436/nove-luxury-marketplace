using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.DataAccess;
using Nove.Helpers;
using Nove.Services;

namespace Nove.Forms.Auth
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public LoginForm()
        {
            BuildUi();
            AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            ClearErrors();
            string email = txtEmail.Text.Trim();
            if (email.Length == 0) { Ui.SetError(txtEmail, lblEmailError, "Enter your email"); txtEmail.Focus(); return; }
            if (txtPassword.Text.Length == 0) { Ui.SetError(txtPassword, lblPassError, "Enter your password"); txtPassword.Focus(); return; }

            try
            {
                SessionContext.CurrentUser = _auth.Login(email, txtPassword.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (NoveException ex)
            {
                bool wrong = ex.Message.StartsWith("Invalid User ID");
                if (wrong) Ui.SetError(txtPassword, lblPassError, "Password does not match this account");
                ShowBanner("\u2716 " + ex.Message, wrong ? Theme.ErrorBanner : Theme.WarnBanner);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                Ui.Guard(delegate { throw ex; }, "Login failed");   // reuse the friendly SQL / generic messages
            }
        }

        private void linkSignUp_Click(object sender, EventArgs e)
        {
            using (var f = new SignUpForm()) f.ShowDialog(this);
        }

        private void ClearErrors()
        {
            Ui.SetError(txtEmail, lblEmailError, null);
            Ui.SetError(txtPassword, lblPassError, null);
            pnlBanner.Visible = false;
            LayoutCard();
        }

        private void ShowBanner(string text, Color fill)
        {
            lblBanner.Text = text;
            pnlBanner.BackColor = fill;
            pnlBanner.Visible = true;
            LayoutCard();
        }
    }
}
