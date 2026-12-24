namespace Nove.Forms.Auth
{
    partial class LoginForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlCard = new Nove.Helpers.BorderPanel();
            this.btnLogin = new Nove.Controls.NoveButton();
            this.lblWelcomeBack = new System.Windows.Forms.Label();
            this.lblSignInWith = new System.Windows.Forms.Label();
            this.lblUserIDEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmailError = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassError = new System.Windows.Forms.Label();
            this.pnlBanner = new System.Windows.Forms.Panel();
            this.lblBanner = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.linkSignUp = new System.Windows.Forms.Label();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblNove = new System.Windows.Forms.Label();
            this.lblLUXURYLIFESTYLEPRODUCT = new System.Windows.Forms.Label();
            this.lblU2726VerifiedLuxury = new System.Windows.Forms.Label();
            this.pnlRight.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlBanner.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.pnlRight.Controls.Add(this.pnlCard);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(400, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(600, 584);
            this.pnlRight.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.lblWelcomeBack);
            this.pnlCard.Controls.Add(this.lblSignInWith);
            this.pnlCard.Controls.Add(this.lblUserIDEmail);
            this.pnlCard.Controls.Add(this.txtEmail);
            this.pnlCard.Controls.Add(this.lblEmailError);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblPassError);
            this.pnlCard.Controls.Add(this.pnlBanner);
            this.pnlCard.Controls.Add(this.lblNew);
            this.pnlCard.Controls.Add(this.linkSignUp);
            this.pnlCard.Location = new System.Drawing.Point(90, 140);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(420, 303);
            this.pnlCard.TabIndex = 0;
            // 
            // btnLogin
            // 
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(25, 221);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(370, 34);
            this.btnLogin.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnLogin.TabIndex = 9;
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblWelcomeBack
            // 
            this.lblWelcomeBack.AutoEllipsis = true;
            this.lblWelcomeBack.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcomeBack.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblWelcomeBack.Location = new System.Drawing.Point(25, 15);
            this.lblWelcomeBack.Name = "lblWelcomeBack";
            this.lblWelcomeBack.Size = new System.Drawing.Size(370, 32);
            this.lblWelcomeBack.TabIndex = 0;
            this.lblWelcomeBack.Text = "Welcome back";
            // 
            // lblSignInWith
            // 
            this.lblSignInWith.AutoEllipsis = true;
            this.lblSignInWith.BackColor = System.Drawing.Color.Transparent;
            this.lblSignInWith.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignInWith.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblSignInWith.Location = new System.Drawing.Point(25, 52);
            this.lblSignInWith.Name = "lblSignInWith";
            this.lblSignInWith.Size = new System.Drawing.Size(370, 18);
            this.lblSignInWith.TabIndex = 1;
            this.lblSignInWith.Text = "Sign in with your User ID and password";
            // 
            // lblUserIDEmail
            // 
            this.lblUserIDEmail.AutoEllipsis = true;
            this.lblUserIDEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblUserIDEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserIDEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblUserIDEmail.Location = new System.Drawing.Point(25, 85);
            this.lblUserIDEmail.Name = "lblUserIDEmail";
            this.lblUserIDEmail.Size = new System.Drawing.Size(370, 18);
            this.lblUserIDEmail.TabIndex = 2;
            this.lblUserIDEmail.Text = "User ID / Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(25, 102);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(370, 27);
            this.txtEmail.TabIndex = 3;
            // 
            // lblEmailError
            // 
            this.lblEmailError.AutoEllipsis = true;
            this.lblEmailError.BackColor = System.Drawing.Color.Transparent;
            this.lblEmailError.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblEmailError.Location = new System.Drawing.Point(25, 132);
            this.lblEmailError.Name = "lblEmailError";
            this.lblEmailError.Size = new System.Drawing.Size(370, 18);
            this.lblEmailError.TabIndex = 4;
            this.lblEmailError.Visible = false;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoEllipsis = true;
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPassword.Location = new System.Drawing.Point(25, 155);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(370, 18);
            this.lblPassword.TabIndex = 5;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(25, 172);
            this.txtPassword.MaxLength = 60;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(370, 27);
            this.txtPassword.TabIndex = 6;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassError
            // 
            this.lblPassError.AutoEllipsis = true;
            this.lblPassError.BackColor = System.Drawing.Color.Transparent;
            this.lblPassError.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblPassError.Location = new System.Drawing.Point(25, 202);
            this.lblPassError.Name = "lblPassError";
            this.lblPassError.Size = new System.Drawing.Size(370, 18);
            this.lblPassError.TabIndex = 7;
            this.lblPassError.Visible = false;
            // 
            // pnlBanner
            // 
            this.pnlBanner.Controls.Add(this.lblBanner);
            this.pnlBanner.Location = new System.Drawing.Point(25, 226);
            this.pnlBanner.Name = "pnlBanner";
            this.pnlBanner.Size = new System.Drawing.Size(370, 46);
            this.pnlBanner.TabIndex = 8;
            this.pnlBanner.Visible = false;
            // 
            // lblBanner
            // 
            this.lblBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBanner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblBanner.Location = new System.Drawing.Point(0, 0);
            this.lblBanner.Name = "lblBanner";
            this.lblBanner.Padding = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.lblBanner.Size = new System.Drawing.Size(370, 46);
            this.lblBanner.TabIndex = 0;
            this.lblBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.BackColor = System.Drawing.Color.Transparent;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblNew.Location = new System.Drawing.Point(25, 272);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(103, 20);
            this.lblNew.TabIndex = 10;
            this.lblNew.Text = "New to Nove?";
            // 
            // linkSignUp
            // 
            this.linkSignUp.AutoSize = true;
            this.linkSignUp.BackColor = System.Drawing.Color.Transparent;
            this.linkSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.linkSignUp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkSignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            this.linkSignUp.Location = new System.Drawing.Point(124, 272);
            this.linkSignUp.Name = "linkSignUp";
            this.linkSignUp.Size = new System.Drawing.Size(63, 20);
            this.linkSignUp.TabIndex = 11;
            this.linkSignUp.Text = "Sign Up";
            this.linkSignUp.Click += new System.EventHandler(this.linkSignUp_Click);
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlBrand.Controls.Add(this.lblNove);
            this.pnlBrand.Controls.Add(this.lblLUXURYLIFESTYLEPRODUCT);
            this.pnlBrand.Controls.Add(this.lblU2726VerifiedLuxury);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(400, 584);
            this.pnlBrand.TabIndex = 1;
            // 
            // lblNove
            // 
            this.lblNove.Font = new System.Drawing.Font("Georgia", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            this.lblNove.Location = new System.Drawing.Point(30, 98);
            this.lblNove.Name = "lblNove";
            this.lblNove.Size = new System.Drawing.Size(340, 60);
            this.lblNove.TabIndex = 0;
            this.lblNove.Text = "Nove";
            // 
            // lblLUXURYLIFESTYLEPRODUCT
            // 
            this.lblLUXURYLIFESTYLEPRODUCT.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLUXURYLIFESTYLEPRODUCT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(196)))), ((int)(((byte)(118)))));
            this.lblLUXURYLIFESTYLEPRODUCT.Location = new System.Drawing.Point(32, 158);
            this.lblLUXURYLIFESTYLEPRODUCT.Name = "lblLUXURYLIFESTYLEPRODUCT";
            this.lblLUXURYLIFESTYLEPRODUCT.Size = new System.Drawing.Size(340, 40);
            this.lblLUXURYLIFESTYLEPRODUCT.TabIndex = 1;
            this.lblLUXURYLIFESTYLEPRODUCT.Text = "LUXURY & LIFESTYLE PRODUCT MARKETPLACE";
            this.lblLUXURYLIFESTYLEPRODUCT.UseMnemonic = false;
            // 
            // lblU2726VerifiedLuxury
            // 
            this.lblU2726VerifiedLuxury.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblU2726VerifiedLuxury.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(215)))), ((int)(((byte)(215)))));
            this.lblU2726VerifiedLuxury.Location = new System.Drawing.Point(32, 232);
            this.lblU2726VerifiedLuxury.Name = "lblU2726VerifiedLuxury";
            this.lblU2726VerifiedLuxury.Size = new System.Drawing.Size(340, 80);
            this.lblU2726VerifiedLuxury.TabIndex = 2;
            this.lblU2726VerifiedLuxury.Text = "✦  Verified luxury brands only\r\n\r\n✦  Secure checkout and invoice";
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(1000, 584);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1016, 623);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nove — Login";
            this.pnlRight.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlBanner.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblNove;
        private System.Windows.Forms.Label lblLUXURYLIFESTYLEPRODUCT;
        private System.Windows.Forms.Label lblU2726VerifiedLuxury;
        private Nove.Helpers.BorderPanel pnlCard;
        private System.Windows.Forms.Label lblWelcomeBack;
        private System.Windows.Forms.Label lblSignInWith;
        private System.Windows.Forms.Label lblUserIDEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmailError;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassError;
        private System.Windows.Forms.Panel pnlBanner;
        private System.Windows.Forms.Label lblBanner;
        private Nove.Controls.NoveButton btnLogin;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label linkSignUp;
    }
}
