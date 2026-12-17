using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.Auth
{
    // Layout of the login screen (built in code from the UI mock-up "01 Login" / "02 Login - Wrong Password").
    partial class LoginForm
    {
        private Panel pnlBrand, pnlRight, pnlCard, pnlBanner;
        private TextBox txtEmail, txtPassword;
        private Label lblEmailError, lblPassError, lblBanner, linkSignUp, lblNew;
        private NoveButton btnLogin;

        private void BuildUi()
        {
            SuspendLayout();
            Text = "Nove \u2014 Login";
            ClientSize = new Size(1000, 584);
            MinimumSize = new Size(1016, 623);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Page;
            Font = Theme.Body;

            pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Page };
            pnlBrand = new Panel { Dock = DockStyle.Left, Width = 400, BackColor = Theme.Black };
            Controls.Add(pnlRight);
            Controls.Add(pnlBrand);

            // ---- left brand panel ----
            pnlBrand.Controls.Add(new Label { Text = "Nove", Font = new Font("Georgia", 34f, FontStyle.Bold), ForeColor = Theme.Gold, Left = 30, Top = 98, Width = 340, Height = 60 });
            pnlBrand.Controls.Add(new Label { Text = "LUXURY & LIFESTYLE PRODUCT MARKETPLACE", Font = Theme.Body, ForeColor = Theme.GoldLight, Left = 32, Top = 158, Width = 340, Height = 40 });
            pnlBrand.Controls.Add(new Label
            {
                Text = "\u2726  Verified luxury brands only\r\n\r\n\u2726  Secure checkout and invoice",
                Font = Theme.Body, ForeColor = Color.FromArgb(215, 215, 215), Left = 32, Top = 232, Width = 340, Height = 80
            });

            // ---- card ----
            pnlCard = new BorderPanel { Width = 420, Height = 310, BackColor = Color.White };
            pnlRight.Controls.Add(pnlCard);
            pnlRight.Resize += (s, e) => LayoutCard();

            Ui.Label(pnlCard, "Welcome back", 25, 15, 370, Theme.Title);
            Ui.Label(pnlCard, "Sign in with your User ID and password", 25, 52, 370, Theme.Body, Theme.Muted);

            Ui.Label(pnlCard, "User ID / Email", 25, 85, 370, Theme.BodyBold);
            txtEmail = Ui.Text(pnlCard, 25, 102, 370, false, 100); txtEmail.Height = 28;
            lblEmailError = Ui.ErrorLabel(pnlCard, 25, 132, 370);

            Ui.Label(pnlCard, "Password", 25, 155, 370, Theme.BodyBold);
            txtPassword = Ui.Text(pnlCard, 25, 172, 370, true, 60); txtPassword.Height = 28;
            lblPassError = Ui.ErrorLabel(pnlCard, 25, 202, 370);

            pnlBanner = new Panel { Left = 25, Top = 226, Width = 370, Height = 46, Visible = false };
            lblBanner = new Label { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 8, 0), TextAlign = ContentAlignment.MiddleLeft, ForeColor = Theme.Red, Font = Theme.BodyBold };
            pnlBanner.Controls.Add(lblBanner);
            pnlCard.Controls.Add(pnlBanner);

            btnLogin = Ui.Button(pnlCard, "Login", 25, 237, 370, ButtonStyle.Gold, btnLogin_Click, 34);
            lblNew = Ui.Label(pnlCard, "New to Nove?", 25, 281, 0, Theme.Body, Theme.Muted);
            linkSignUp = Ui.Label(pnlCard, "Sign Up", 25 + 88, 281, 0, Theme.BodyBold, Theme.Gold);
            linkSignUp.Cursor = Cursors.Hand;
            linkSignUp.Click += linkSignUp_Click;

            ResumeLayout(true);
            LayoutCard();
        }

        /// <summary>Centres the card and moves the button down when the error banner is visible.</summary>
        private void LayoutCard()
        {
            bool banner = pnlBanner.Visible;
            bool passErr = lblPassError.Visible;
            pnlBanner.Top = passErr ? 226 : 210;
            int y = banner ? pnlBanner.Top + pnlBanner.Height + 10 : (passErr ? 226 : 210) + 11;
            btnLogin.Top = y;
            lblNew.Top = linkSignUp.Top = y + 44;
            pnlCard.Height = y + 44 + 38;
            pnlCard.Left = Math.Max(10, (pnlRight.ClientSize.Width - pnlCard.Width) / 2);
            pnlCard.Top = Math.Max(10, (pnlRight.ClientSize.Height - pnlCard.Height) / 2);
        }
    }
}
