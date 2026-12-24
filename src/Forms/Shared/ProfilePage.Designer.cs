namespace Nove.Forms.Shared
{
    partial class ProfilePage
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

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.cardDetails = new Nove.Helpers.BorderPanel();
            this.lblAccountDetails = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmailCannotBe = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblBrandAddress = new System.Windows.Forms.Label();
            this.txtBrandAddress = new System.Windows.Forms.TextBox();
            this.lblBrandInfo = new System.Windows.Forms.Label();
            this.btnSave = new Nove.Controls.NoveButton();
            this.cardPassword = new Nove.Helpers.BorderPanel();
            this.lblChangePassword = new System.Windows.Forms.Label();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.txtCurrent = new System.Windows.Forms.TextBox();
            this.lblNewPasswordMin = new System.Windows.Forms.Label();
            this.txtNew = new System.Windows.Forms.TextBox();
            this.lblConfirmNewPassword = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.btnPassword = new Nove.Controls.NoveButton();
            this.cardDetails.SuspendLayout();
            this.cardPassword.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardDetails
            // 
            this.cardDetails.Location = new System.Drawing.Point(15, 12);
            this.cardDetails.Name = "cardDetails";
            this.cardDetails.Size = new System.Drawing.Size(430, 454);
            this.cardDetails.TabIndex = 0;
            this.cardDetails.BackColor = System.Drawing.Color.White;
            this.cardDetails.Controls.Add(this.lblAccountDetails);
            this.cardDetails.Controls.Add(this.lblFullName);
            this.cardDetails.Controls.Add(this.txtName);
            this.cardDetails.Controls.Add(this.lblEmailCannotBe);
            this.cardDetails.Controls.Add(this.txtEmail);
            this.cardDetails.Controls.Add(this.lblPhone);
            this.cardDetails.Controls.Add(this.txtPhone);
            this.cardDetails.Controls.Add(this.lblAddress);
            this.cardDetails.Controls.Add(this.txtAddress);
            this.cardDetails.Controls.Add(this.lblBrandName);
            this.cardDetails.Controls.Add(this.txtBrand);
            this.cardDetails.Controls.Add(this.lblBrandAddress);
            this.cardDetails.Controls.Add(this.txtBrandAddress);
            this.cardDetails.Controls.Add(this.lblBrandInfo);
            this.cardDetails.Controls.Add(this.btnSave);
            // 
            // lblAccountDetails
            // 
            this.lblAccountDetails.AutoSize = false;
            this.lblAccountDetails.AutoEllipsis = true;
            this.lblAccountDetails.Location = new System.Drawing.Point(15, 10);
            this.lblAccountDetails.Name = "lblAccountDetails";
            this.lblAccountDetails.Size = new System.Drawing.Size(400, 25);
            this.lblAccountDetails.TabIndex = 0;
            this.lblAccountDetails.Text = "Account details";
            this.lblAccountDetails.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAccountDetails.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = false;
            this.lblFullName.AutoEllipsis = true;
            this.lblFullName.Location = new System.Drawing.Point(15, 46);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(400, 18);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(15, 63);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(400, 28);
            this.txtName.TabIndex = 2;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.MaxLength = 100;
            // 
            // lblEmailCannotBe
            // 
            this.lblEmailCannotBe.AutoSize = false;
            this.lblEmailCannotBe.AutoEllipsis = true;
            this.lblEmailCannotBe.Location = new System.Drawing.Point(15, 102);
            this.lblEmailCannotBe.Name = "lblEmailCannotBe";
            this.lblEmailCannotBe.Size = new System.Drawing.Size(400, 18);
            this.lblEmailCannotBe.TabIndex = 3;
            this.lblEmailCannotBe.Text = "Email (cannot be changed)";
            this.lblEmailCannotBe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailCannotBe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblEmailCannotBe.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(15, 119);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(400, 28);
            this.txtEmail.TabIndex = 4;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.ReadOnly = true;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = false;
            this.lblPhone.AutoEllipsis = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 158);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(400, 18);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Phone";
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(15, 175);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(400, 28);
            this.txtPhone.TabIndex = 6;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.BackColor = System.Drawing.Color.White;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.MaxLength = 20;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = false;
            this.lblAddress.AutoEllipsis = true;
            this.lblAddress.Location = new System.Drawing.Point(15, 214);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(400, 18);
            this.lblAddress.TabIndex = 7;
            this.lblAddress.Text = "Owner address";
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(15, 231);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(400, 28);
            this.txtAddress.TabIndex = 8;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.MaxLength = 200;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = false;
            this.lblBrandName.AutoEllipsis = true;
            this.lblBrandName.Location = new System.Drawing.Point(15, 270);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(400, 18);
            this.lblBrandName.TabIndex = 9;
            this.lblBrandName.Text = "Brand name";
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrandName.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(15, 287);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(400, 28);
            this.txtBrand.TabIndex = 10;
            this.txtBrand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBrand.BackColor = System.Drawing.Color.White;
            this.txtBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrand.MaxLength = 100;
            // 
            // lblBrandAddress
            // 
            this.lblBrandAddress.AutoSize = false;
            this.lblBrandAddress.AutoEllipsis = true;
            this.lblBrandAddress.Location = new System.Drawing.Point(15, 326);
            this.lblBrandAddress.Name = "lblBrandAddress";
            this.lblBrandAddress.Size = new System.Drawing.Size(400, 18);
            this.lblBrandAddress.TabIndex = 11;
            this.lblBrandAddress.Text = "Brand address";
            this.lblBrandAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrandAddress.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtBrandAddress
            // 
            this.txtBrandAddress.Location = new System.Drawing.Point(15, 343);
            this.txtBrandAddress.Name = "txtBrandAddress";
            this.txtBrandAddress.Size = new System.Drawing.Size(400, 28);
            this.txtBrandAddress.TabIndex = 12;
            this.txtBrandAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBrandAddress.BackColor = System.Drawing.Color.White;
            this.txtBrandAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBrandAddress.MaxLength = 200;
            // 
            // lblBrandInfo
            // 
            this.lblBrandInfo.AutoSize = false;
            this.lblBrandInfo.AutoEllipsis = true;
            this.lblBrandInfo.Location = new System.Drawing.Point(15, 378);
            this.lblBrandInfo.Name = "lblBrandInfo";
            this.lblBrandInfo.Size = new System.Drawing.Size(400, 18);
            this.lblBrandInfo.TabIndex = 13;
            this.lblBrandInfo.Text = "";
            this.lblBrandInfo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblBrandInfo.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(15, 408);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 30);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save Changes";
            this.btnSave.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cardPassword
            // 
            this.cardPassword.Location = new System.Drawing.Point(460, 12);
            this.cardPassword.Name = "cardPassword";
            this.cardPassword.Size = new System.Drawing.Size(340, 270);
            this.cardPassword.TabIndex = 1;
            this.cardPassword.BackColor = System.Drawing.Color.White;
            this.cardPassword.Controls.Add(this.lblChangePassword);
            this.cardPassword.Controls.Add(this.lblCurrentPassword);
            this.cardPassword.Controls.Add(this.txtCurrent);
            this.cardPassword.Controls.Add(this.lblNewPasswordMin);
            this.cardPassword.Controls.Add(this.txtNew);
            this.cardPassword.Controls.Add(this.lblConfirmNewPassword);
            this.cardPassword.Controls.Add(this.txtConfirm);
            this.cardPassword.Controls.Add(this.btnPassword);
            // 
            // lblChangePassword
            // 
            this.lblChangePassword.AutoSize = false;
            this.lblChangePassword.AutoEllipsis = true;
            this.lblChangePassword.Location = new System.Drawing.Point(15, 10);
            this.lblChangePassword.Name = "lblChangePassword";
            this.lblChangePassword.Size = new System.Drawing.Size(300, 25);
            this.lblChangePassword.TabIndex = 0;
            this.lblChangePassword.Text = "Change password";
            this.lblChangePassword.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblChangePassword.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = false;
            this.lblCurrentPassword.AutoEllipsis = true;
            this.lblCurrentPassword.Location = new System.Drawing.Point(15, 46);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(310, 18);
            this.lblCurrentPassword.TabIndex = 1;
            this.lblCurrentPassword.Text = "Current password";
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblCurrentPassword.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtCurrent
            // 
            this.txtCurrent.Location = new System.Drawing.Point(15, 63);
            this.txtCurrent.Name = "txtCurrent";
            this.txtCurrent.Size = new System.Drawing.Size(310, 28);
            this.txtCurrent.TabIndex = 2;
            this.txtCurrent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurrent.BackColor = System.Drawing.Color.White;
            this.txtCurrent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrent.MaxLength = 60;
            this.txtCurrent.UseSystemPasswordChar = true;
            // 
            // lblNewPasswordMin
            // 
            this.lblNewPasswordMin.AutoSize = false;
            this.lblNewPasswordMin.AutoEllipsis = true;
            this.lblNewPasswordMin.Location = new System.Drawing.Point(15, 102);
            this.lblNewPasswordMin.Name = "lblNewPasswordMin";
            this.lblNewPasswordMin.Size = new System.Drawing.Size(310, 18);
            this.lblNewPasswordMin.TabIndex = 3;
            this.lblNewPasswordMin.Text = "New password (min. 6 characters)";
            this.lblNewPasswordMin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPasswordMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblNewPasswordMin.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtNew
            // 
            this.txtNew.Location = new System.Drawing.Point(15, 119);
            this.txtNew.Name = "txtNew";
            this.txtNew.Size = new System.Drawing.Size(310, 28);
            this.txtNew.TabIndex = 4;
            this.txtNew.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNew.BackColor = System.Drawing.Color.White;
            this.txtNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNew.MaxLength = 60;
            this.txtNew.UseSystemPasswordChar = true;
            // 
            // lblConfirmNewPassword
            // 
            this.lblConfirmNewPassword.AutoSize = false;
            this.lblConfirmNewPassword.AutoEllipsis = true;
            this.lblConfirmNewPassword.Location = new System.Drawing.Point(15, 158);
            this.lblConfirmNewPassword.Name = "lblConfirmNewPassword";
            this.lblConfirmNewPassword.Size = new System.Drawing.Size(310, 18);
            this.lblConfirmNewPassword.TabIndex = 5;
            this.lblConfirmNewPassword.Text = "Confirm new password";
            this.lblConfirmNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblConfirmNewPassword.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtConfirm
            // 
            this.txtConfirm.Location = new System.Drawing.Point(15, 175);
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.Size = new System.Drawing.Size(310, 28);
            this.txtConfirm.TabIndex = 6;
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirm.BackColor = System.Drawing.Color.White;
            this.txtConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirm.MaxLength = 60;
            this.txtConfirm.UseSystemPasswordChar = true;
            // 
            // btnPassword
            // 
            this.btnPassword.Location = new System.Drawing.Point(15, 218);
            this.btnPassword.Name = "btnPassword";
            this.btnPassword.Size = new System.Drawing.Size(160, 30);
            this.btnPassword.TabIndex = 7;
            this.btnPassword.Text = "Change Password";
            this.btnPassword.Style = Nove.Controls.ButtonStyle.Black;
            this.btnPassword.Click += new System.EventHandler(this.btnPassword_Click);
            // 
            // ProfilePage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.cardDetails);
            this.Controls.Add(this.cardPassword);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ProfilePage";
            this.Size = new System.Drawing.Size(820, 524);
            this.cardPassword.ResumeLayout(false);
            this.cardDetails.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Helpers.BorderPanel cardDetails;
        private System.Windows.Forms.Label lblAccountDetails;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmailCannotBe;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblBrandAddress;
        private System.Windows.Forms.TextBox txtBrandAddress;
        private System.Windows.Forms.Label lblBrandInfo;
        private Nove.Controls.NoveButton btnSave;
        private Nove.Helpers.BorderPanel cardPassword;
        private System.Windows.Forms.Label lblChangePassword;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.TextBox txtCurrent;
        private System.Windows.Forms.Label lblNewPasswordMin;
        private System.Windows.Forms.TextBox txtNew;
        private System.Windows.Forms.Label lblConfirmNewPassword;
        private System.Windows.Forms.TextBox txtConfirm;
        private Nove.Controls.NoveButton btnPassword;
    }
}
