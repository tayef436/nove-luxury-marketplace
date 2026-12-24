namespace Nove.Forms.Auth
{
    partial class SignUpForm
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
            this.pnlHead = new System.Windows.Forms.Panel();
            this.lblSignUp = new System.Windows.Forms.Label();
            this.lblRegisterAsA = new System.Windows.Forms.Label();
            this.btnBack = new Nove.Controls.NoveButton();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlCard = new Nove.Helpers.BorderPanel();
            this.lblCreateYourAccount = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.errName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.errEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.errPhone = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.errAddress = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.errPass = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.errConfirm = new System.Windows.Forms.Label();
            this.lblRegisterAs = new System.Windows.Forms.Label();
            this.rdoCustomer = new System.Windows.Forms.RadioButton();
            this.rdoBrand = new System.Windows.Forms.RadioButton();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.errBrand = new System.Windows.Forms.Label();
            this.btnClear = new Nove.Controls.NoveButton();
            this.btnRegister = new Nove.Controls.NoveButton();
            this.pnlHead.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(1000, 60);
            this.pnlHead.TabIndex = 1;
            this.pnlHead.BackColor = System.Drawing.Color.White;
            this.pnlHead.Controls.Add(this.lblSignUp);
            this.pnlHead.Controls.Add(this.lblRegisterAsA);
            this.pnlHead.Controls.Add(this.btnBack);
            // 
            // lblSignUp
            // 
            this.lblSignUp.AutoSize = false;
            this.lblSignUp.AutoEllipsis = true;
            this.lblSignUp.Location = new System.Drawing.Point(20, 4);
            this.lblSignUp.Name = "lblSignUp";
            this.lblSignUp.Size = new System.Drawing.Size(400, 32);
            this.lblSignUp.TabIndex = 0;
            this.lblSignUp.Text = "Sign Up";
            this.lblSignUp.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSignUp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblSignUp.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblRegisterAsA
            // 
            this.lblRegisterAsA.AutoSize = false;
            this.lblRegisterAsA.AutoEllipsis = true;
            this.lblRegisterAsA.Location = new System.Drawing.Point(20, 36);
            this.lblRegisterAsA.Name = "lblRegisterAsA";
            this.lblRegisterAsA.Size = new System.Drawing.Size(420, 18);
            this.lblRegisterAsA.TabIndex = 1;
            this.lblRegisterAsA.Text = "Register as a Customer or a Brand Owner";
            this.lblRegisterAsA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegisterAsA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblRegisterAsA.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnBack.Location = new System.Drawing.Point(860, 16);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(120, 28);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "\u25C0 Back to Login";
            this.btnBack.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlBody
            // 
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.TabIndex = 0;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.pnlBody.Controls.Add(this.pnlCard);
            // 
            // pnlCard
            // 
            this.pnlCard.Location = new System.Drawing.Point(150, 42);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(700, 440);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblCreateYourAccount);
            this.pnlCard.Controls.Add(this.lblFullName);
            this.pnlCard.Controls.Add(this.txtName);
            this.pnlCard.Controls.Add(this.errName);
            this.pnlCard.Controls.Add(this.lblEmail);
            this.pnlCard.Controls.Add(this.txtEmail);
            this.pnlCard.Controls.Add(this.errEmail);
            this.pnlCard.Controls.Add(this.lblPhone);
            this.pnlCard.Controls.Add(this.txtPhone);
            this.pnlCard.Controls.Add(this.errPhone);
            this.pnlCard.Controls.Add(this.lblAddress);
            this.pnlCard.Controls.Add(this.txtAddress);
            this.pnlCard.Controls.Add(this.errAddress);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPass);
            this.pnlCard.Controls.Add(this.errPass);
            this.pnlCard.Controls.Add(this.lblConfirmPassword);
            this.pnlCard.Controls.Add(this.txtConfirm);
            this.pnlCard.Controls.Add(this.errConfirm);
            this.pnlCard.Controls.Add(this.lblRegisterAs);
            this.pnlCard.Controls.Add(this.rdoCustomer);
            this.pnlCard.Controls.Add(this.rdoBrand);
            this.pnlCard.Controls.Add(this.lblBrand);
            this.pnlCard.Controls.Add(this.txtBrand);
            this.pnlCard.Controls.Add(this.errBrand);
            this.pnlCard.Controls.Add(this.btnClear);
            this.pnlCard.Controls.Add(this.btnRegister);
            // 
            // lblCreateYourAccount
            // 
            this.lblCreateYourAccount.AutoSize = false;
            this.lblCreateYourAccount.AutoEllipsis = true;
            this.lblCreateYourAccount.Location = new System.Drawing.Point(25, 10);
            this.lblCreateYourAccount.Name = "lblCreateYourAccount";
            this.lblCreateYourAccount.Size = new System.Drawing.Size(400, 25);
            this.lblCreateYourAccount.TabIndex = 0;
            this.lblCreateYourAccount.Text = "Create your account";
            this.lblCreateYourAccount.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateYourAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblCreateYourAccount.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = false;
            this.lblFullName.AutoEllipsis = true;
            this.lblFullName.Location = new System.Drawing.Point(25, 45);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(320, 18);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(25, 62);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(320, 28);
            this.txtName.TabIndex = 2;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.MaxLength = 100;
            // 
            // errName
            // 
            this.errName.AutoSize = false;
            this.errName.AutoEllipsis = true;
            this.errName.Location = new System.Drawing.Point(25, 91);
            this.errName.Name = "errName";
            this.errName.Size = new System.Drawing.Size(320, 18);
            this.errName.TabIndex = 3;
            this.errName.Text = "";
            this.errName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errName.BackColor = System.Drawing.Color.Transparent;
            this.errName.Visible = false;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = false;
            this.lblEmail.AutoEllipsis = true;
            this.lblEmail.Location = new System.Drawing.Point(25, 115);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(320, 18);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email";
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(25, 132);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(320, 28);
            this.txtEmail.TabIndex = 5;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.MaxLength = 100;
            // 
            // errEmail
            // 
            this.errEmail.AutoSize = false;
            this.errEmail.AutoEllipsis = true;
            this.errEmail.Location = new System.Drawing.Point(25, 161);
            this.errEmail.Name = "errEmail";
            this.errEmail.Size = new System.Drawing.Size(320, 18);
            this.errEmail.TabIndex = 6;
            this.errEmail.Text = "";
            this.errEmail.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errEmail.BackColor = System.Drawing.Color.Transparent;
            this.errEmail.Visible = false;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = false;
            this.lblPhone.AutoEllipsis = true;
            this.lblPhone.Location = new System.Drawing.Point(25, 185);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(320, 18);
            this.lblPhone.TabIndex = 7;
            this.lblPhone.Text = "Phone";
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(25, 202);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(320, 28);
            this.txtPhone.TabIndex = 8;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.BackColor = System.Drawing.Color.White;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.MaxLength = 20;
            // 
            // errPhone
            // 
            this.errPhone.AutoSize = false;
            this.errPhone.AutoEllipsis = true;
            this.errPhone.Location = new System.Drawing.Point(25, 231);
            this.errPhone.Name = "errPhone";
            this.errPhone.Size = new System.Drawing.Size(320, 18);
            this.errPhone.TabIndex = 9;
            this.errPhone.Text = "";
            this.errPhone.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errPhone.BackColor = System.Drawing.Color.Transparent;
            this.errPhone.Visible = false;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = false;
            this.lblAddress.AutoEllipsis = true;
            this.lblAddress.Location = new System.Drawing.Point(25, 255);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(320, 18);
            this.lblAddress.TabIndex = 10;
            this.lblAddress.Text = "Address";
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(25, 272);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(320, 28);
            this.txtAddress.TabIndex = 11;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.MaxLength = 200;
            // 
            // errAddress
            // 
            this.errAddress.AutoSize = false;
            this.errAddress.AutoEllipsis = true;
            this.errAddress.Location = new System.Drawing.Point(25, 301);
            this.errAddress.Name = "errAddress";
            this.errAddress.Size = new System.Drawing.Size(320, 18);
            this.errAddress.TabIndex = 12;
            this.errAddress.Text = "";
            this.errAddress.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errAddress.BackColor = System.Drawing.Color.Transparent;
            this.errAddress.Visible = false;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = false;
            this.lblPassword.AutoEllipsis = true;
            this.lblPassword.Location = new System.Drawing.Point(365, 45);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(320, 18);
            this.lblPassword.TabIndex = 13;
            this.lblPassword.Text = "Password";
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtPass
            // 
            this.txtPass.Location = new System.Drawing.Point(365, 62);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(320, 28);
            this.txtPass.TabIndex = 14;
            this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPass.BackColor = System.Drawing.Color.White;
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.MaxLength = 60;
            this.txtPass.UseSystemPasswordChar = true;
            // 
            // errPass
            // 
            this.errPass.AutoSize = false;
            this.errPass.AutoEllipsis = true;
            this.errPass.Location = new System.Drawing.Point(365, 91);
            this.errPass.Name = "errPass";
            this.errPass.Size = new System.Drawing.Size(320, 18);
            this.errPass.TabIndex = 15;
            this.errPass.Text = "";
            this.errPass.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errPass.BackColor = System.Drawing.Color.Transparent;
            this.errPass.Visible = false;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = false;
            this.lblConfirmPassword.AutoEllipsis = true;
            this.lblConfirmPassword.Location = new System.Drawing.Point(365, 115);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(320, 18);
            this.lblConfirmPassword.TabIndex = 16;
            this.lblConfirmPassword.Text = "Confirm Password";
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtConfirm
            // 
            this.txtConfirm.Location = new System.Drawing.Point(365, 132);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(320, 28);
            this.txtConfirm.TabIndex = 17;
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirm.BackColor = System.Drawing.Color.White;
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm.MaxLength = 60;
            this.txtConfirm.UseSystemPasswordChar = true;
            // 
            // errConfirm
            // 
            this.errConfirm.AutoSize = false;
            this.errConfirm.AutoEllipsis = true;
            this.errConfirm.Location = new System.Drawing.Point(365, 161);
            this.errConfirm.Name = "errConfirm";
            this.errConfirm.Size = new System.Drawing.Size(320, 18);
            this.errConfirm.TabIndex = 18;
            this.errConfirm.Text = "";
            this.errConfirm.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errConfirm.BackColor = System.Drawing.Color.Transparent;
            this.errConfirm.Visible = false;
            // 
            // lblRegisterAs
            // 
            this.lblRegisterAs.AutoSize = false;
            this.lblRegisterAs.AutoEllipsis = true;
            this.lblRegisterAs.Location = new System.Drawing.Point(365, 185);
            this.lblRegisterAs.Name = "lblRegisterAs";
            this.lblRegisterAs.Size = new System.Drawing.Size(320, 18);
            this.lblRegisterAs.TabIndex = 19;
            this.lblRegisterAs.Text = "Register as";
            this.lblRegisterAs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegisterAs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblRegisterAs.BackColor = System.Drawing.Color.Transparent;
            // 
            // rdoCustomer
            // 
            this.rdoCustomer.Location = new System.Drawing.Point(365, 204);
            this.rdoCustomer.Name = "rdoCustomer";
            this.rdoCustomer.Size = new System.Drawing.Size(150, 24);
            this.rdoCustomer.TabIndex = 20;
            this.rdoCustomer.Text = "Customer";
            this.rdoCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCustomer.BackColor = System.Drawing.Color.White;
            this.rdoCustomer.CheckedChanged += new System.EventHandler(this.rdoRole_CheckedChanged);
            // 
            // rdoBrand
            // 
            this.rdoBrand.Location = new System.Drawing.Point(520, 204);
            this.rdoBrand.Name = "rdoBrand";
            this.rdoBrand.Size = new System.Drawing.Size(160, 24);
            this.rdoBrand.TabIndex = 21;
            this.rdoBrand.Text = "Brand Owner";
            this.rdoBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoBrand.BackColor = System.Drawing.Color.White;
            this.rdoBrand.CheckedChanged += new System.EventHandler(this.rdoRole_CheckedChanged);
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = false;
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.Location = new System.Drawing.Point(365, 235);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(320, 18);
            this.lblBrand.TabIndex = 22;
            this.lblBrand.Text = "Brand Name (Brand Owner only)";
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(365, 252);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(320, 28);
            this.txtBrand.TabIndex = 23;
            this.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBrand.BackColor = System.Drawing.Color.White;
            this.txtBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrand.MaxLength = 100;
            this.txtBrand.Enabled = false;
            // 
            // errBrand
            // 
            this.errBrand.AutoSize = false;
            this.errBrand.AutoEllipsis = true;
            this.errBrand.Location = new System.Drawing.Point(365, 281);
            this.errBrand.Name = "errBrand";
            this.errBrand.Size = new System.Drawing.Size(320, 18);
            this.errBrand.TabIndex = 24;
            this.errBrand.Text = "";
            this.errBrand.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errBrand.BackColor = System.Drawing.Color.Transparent;
            this.errBrand.Visible = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(425, 385);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 28);
            this.btnClear.TabIndex = 25;
            this.btnClear.Text = "Clear";
            this.btnClear.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(515, 385);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(170, 28);
            this.btnRegister.TabIndex = 26;
            this.btnRegister.Text = "Register";
            this.btnRegister.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // SignUpForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHead);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(1000, 584);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1016, 623);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nove \u2014 Sign Up";
            this.Name = "SignUpForm";
            this.pnlCard.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlHead.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblSignUp;
        private System.Windows.Forms.Label lblRegisterAsA;
        private Nove.Controls.NoveButton btnBack;
        private System.Windows.Forms.Panel pnlBody;
        private Nove.Helpers.BorderPanel pnlCard;
        private System.Windows.Forms.Label lblCreateYourAccount;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label errName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label errEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label errPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label errAddress;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label errPass;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label errConfirm;
        private System.Windows.Forms.Label lblRegisterAs;
        private System.Windows.Forms.RadioButton rdoCustomer;
        private System.Windows.Forms.RadioButton rdoBrand;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label errBrand;
        private Nove.Controls.NoveButton btnClear;
        private Nove.Controls.NoveButton btnRegister;
    }
}
