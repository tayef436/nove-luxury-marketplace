using System;
using System.Drawing;
using System.Windows.Forms;
using Nove.Controls;
using Nove.Helpers;

namespace Nove.Forms.Auth
{
    // Layout built from the UI mock-up "03 Sign Up".
    partial class SignUpForm
    {
        private TextBox txtName, txtEmail, txtPhone, txtAddress, txtPass, txtConfirm, txtBrand;
        private Label errName, errEmail, errPhone, errAddress, errPass, errConfirm, errBrand, lblBrand;
        private RadioButton rdoCustomer, rdoBrand;
        private NoveButton btnRegister, btnClear, btnBack;
        private Panel pnlCard;

        private void BuildUi()
        {
            SuspendLayout();
            Text = "Nove \u2014 Sign Up";
            ClientSize = new Size(1000, 584);
            MinimumSize = new Size(1016, 623);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Theme.Page;
            Font = Theme.Body;
            ShowInTaskbar = false;

            var head = new Panel { Dock = DockStyle.Top, Width = 1000, Height = 60, BackColor = Color.White };
            head.Paint += (s, e) => { using (var p = new Pen(Theme.Gold, 2)) e.Graphics.DrawLine(p, 0, 59, head.Width, 59); };
            Ui.Label(head, "Sign Up", 20, 4, 400, Theme.Title);
            Ui.Label(head, "Register as a Customer or a Brand Owner", 20, 36, 420, Theme.Body, Theme.Muted);
            btnBack = Ui.Button(head, "\u25C0 Back to Login", 860, 16, 120, ButtonStyle.Outline, btnBack_Click);
            btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            var body = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Page };
            Controls.Add(body);
            Controls.Add(head);

            pnlCard = new BorderPanel { Width = 700, Height = 440, BackColor = Color.White };
            body.Controls.Add(pnlCard);
            body.Resize += (s, e) => { pnlCard.Left = Math.Max(10, (body.ClientSize.Width - pnlCard.Width) / 2); pnlCard.Top = Math.Max(10, (body.ClientSize.Height - pnlCard.Height) / 2); };

            Ui.Label(pnlCard, "Create your account", 25, 10, 400, Theme.Heading);

            const int L = 25, R = 365, W = 320;
            Ui.Label(pnlCard, "Full Name", L, 45, W, Theme.BodyBold);
            txtName = Ui.Text(pnlCard, L, 62, W, false, 100); txtName.Height = 28; errName = Ui.ErrorLabel(pnlCard, L, 91, W);
            Ui.Label(pnlCard, "Email", L, 115, W, Theme.BodyBold);
            txtEmail = Ui.Text(pnlCard, L, 132, W, false, 100); txtEmail.Height = 28; errEmail = Ui.ErrorLabel(pnlCard, L, 161, W);
            Ui.Label(pnlCard, "Phone", L, 185, W, Theme.BodyBold);
            txtPhone = Ui.Text(pnlCard, L, 202, W, false, 20); txtPhone.Height = 28; errPhone = Ui.ErrorLabel(pnlCard, L, 231, W);
            Ui.Label(pnlCard, "Address", L, 255, W, Theme.BodyBold);
            txtAddress = Ui.Text(pnlCard, L, 272, W, false, 200); txtAddress.Height = 28; errAddress = Ui.ErrorLabel(pnlCard, L, 301, W);

            Ui.Label(pnlCard, "Password", R, 45, W, Theme.BodyBold);
            txtPass = Ui.Text(pnlCard, R, 62, W, true, 60); txtPass.Height = 28; errPass = Ui.ErrorLabel(pnlCard, R, 91, W);
            Ui.Label(pnlCard, "Confirm Password", R, 115, W, Theme.BodyBold);
            txtConfirm = Ui.Text(pnlCard, R, 132, W, true, 60); txtConfirm.Height = 28; errConfirm = Ui.ErrorLabel(pnlCard, R, 161, W);

            Ui.Label(pnlCard, "Register as", R, 185, W, Theme.BodyBold);
            rdoCustomer = new RadioButton { Text = "Customer", Left = R, Top = 204, Width = 150, Height = 24, Font = Theme.Body, BackColor = Color.White };
            rdoBrand = new RadioButton { Text = "Brand Owner", Left = R + 155, Top = 204, Width = 160, Height = 24, Font = Theme.Body, BackColor = Color.White };
            rdoCustomer.CheckedChanged += rdoRole_CheckedChanged; rdoBrand.CheckedChanged += rdoRole_CheckedChanged;
            pnlCard.Controls.Add(rdoCustomer); pnlCard.Controls.Add(rdoBrand);

            lblBrand = Ui.Label(pnlCard, "Brand Name (Brand Owner only)", R, 235, W, Theme.BodyBold);
            txtBrand = Ui.Text(pnlCard, R, 252, W, false, 100); txtBrand.Height = 28; txtBrand.Enabled = false; errBrand = Ui.ErrorLabel(pnlCard, R, 281, W);

            btnClear = Ui.Button(pnlCard, "Clear", 425, 385, 80, ButtonStyle.Outline, btnClear_Click);
            btnRegister = Ui.Button(pnlCard, "Register", 515, 385, 170, ButtonStyle.Gold, btnRegister_Click);

            // live checks while typing (only after the user has left the field once)
            Hook(txtName, errName, CheckName); Hook(txtEmail, errEmail, CheckEmail); Hook(txtPhone, errPhone, CheckPhone);
            Hook(txtAddress, errAddress, CheckAddress); Hook(txtPass, errPass, CheckPass); Hook(txtConfirm, errConfirm, CheckConfirm);
            txtPass.TextChanged += (s, e) => { if (txtConfirm.Text.Length > 0) Ui.SetError(txtConfirm, errConfirm, CheckConfirm()); };

            ResumeLayout(true);
            body.PerformLayout();
            pnlCard.Left = Math.Max(10, (body.ClientSize.Width - pnlCard.Width) / 2);
            pnlCard.Top = Math.Max(10, (body.ClientSize.Height - pnlCard.Height) / 2);
        }

        private static void Hook(TextBox box, Label error, Func<string> check)
        {
            box.Leave += (s, e) => Ui.SetError(box, error, check());
            box.TextChanged += (s, e) => { if (error.Visible) Ui.SetError(box, error, check()); };
        }
    }
}
