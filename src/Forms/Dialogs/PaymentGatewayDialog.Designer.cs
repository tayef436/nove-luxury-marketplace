namespace Nove.Forms.Dialogs
{
    partial class PaymentGatewayDialog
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
            this.lblGateway = new System.Windows.Forms.Label();
            this.lblMerchant = new System.Windows.Forms.Label();
            this.lblNoveMarketplace = new System.Windows.Forms.Label();
            this.lblAccount2 = new System.Windows.Forms.Label();
            this.lblAccount = new System.Windows.Forms.Label();
            this.lblAmount2 = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblThisIsA = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnConfirm = new Nove.Controls.NoveButton();
            this.btnCancel = new Nove.Controls.NoveButton();
            this.pnlHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlHead.Controls.Add(this.lblGateway);
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHead.Location = new System.Drawing.Point(0, 0);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(380, 56);
            this.pnlHead.TabIndex = 0;
            // 
            // lblGateway
            // 
            this.lblGateway.AutoSize = true;
            this.lblGateway.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGateway.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            this.lblGateway.Location = new System.Drawing.Point(18, 14);
            this.lblGateway.Name = "lblGateway";
            this.lblGateway.Size = new System.Drawing.Size(201, 30);
            this.lblGateway.TabIndex = 0;
            this.lblGateway.Text = "Payment Gateway";
            // 
            // lblMerchant
            // 
            this.lblMerchant.AutoEllipsis = true;
            this.lblMerchant.BackColor = System.Drawing.Color.Transparent;
            this.lblMerchant.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMerchant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblMerchant.Location = new System.Drawing.Point(20, 74);
            this.lblMerchant.Name = "lblMerchant";
            this.lblMerchant.Size = new System.Drawing.Size(100, 18);
            this.lblMerchant.TabIndex = 1;
            this.lblMerchant.Text = "Merchant";
            // 
            // lblNoveMarketplace
            // 
            this.lblNoveMarketplace.AutoEllipsis = true;
            this.lblNoveMarketplace.BackColor = System.Drawing.Color.Transparent;
            this.lblNoveMarketplace.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoveMarketplace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblNoveMarketplace.Location = new System.Drawing.Point(140, 74);
            this.lblNoveMarketplace.Name = "lblNoveMarketplace";
            this.lblNoveMarketplace.Size = new System.Drawing.Size(220, 18);
            this.lblNoveMarketplace.TabIndex = 2;
            this.lblNoveMarketplace.Text = "Nove Marketplace";
            // 
            // lblAccount2
            // 
            this.lblAccount2.AutoEllipsis = true;
            this.lblAccount2.BackColor = System.Drawing.Color.Transparent;
            this.lblAccount2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccount2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblAccount2.Location = new System.Drawing.Point(20, 98);
            this.lblAccount2.Name = "lblAccount2";
            this.lblAccount2.Size = new System.Drawing.Size(100, 18);
            this.lblAccount2.TabIndex = 3;
            this.lblAccount2.Text = "Account";
            // 
            // lblAccount
            // 
            this.lblAccount.AutoEllipsis = true;
            this.lblAccount.BackColor = System.Drawing.Color.Transparent;
            this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAccount.Location = new System.Drawing.Point(140, 98);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(220, 18);
            this.lblAccount.TabIndex = 4;
            // 
            // lblAmount2
            // 
            this.lblAmount2.AutoEllipsis = true;
            this.lblAmount2.BackColor = System.Drawing.Color.Transparent;
            this.lblAmount2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblAmount2.Location = new System.Drawing.Point(20, 122);
            this.lblAmount2.Name = "lblAmount2";
            this.lblAmount2.Size = new System.Drawing.Size(100, 18);
            this.lblAmount2.TabIndex = 5;
            this.lblAmount2.Text = "Amount";
            // 
            // lblAmount
            // 
            this.lblAmount.AutoEllipsis = true;
            this.lblAmount.BackColor = System.Drawing.Color.Transparent;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAmount.Location = new System.Drawing.Point(140, 118);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(220, 25);
            this.lblAmount.TabIndex = 6;
            // 
            // lblThisIsA
            // 
            this.lblThisIsA.AutoEllipsis = true;
            this.lblThisIsA.BackColor = System.Drawing.Color.Transparent;
            this.lblThisIsA.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThisIsA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblThisIsA.Location = new System.Drawing.Point(20, 156);
            this.lblThisIsA.Name = "lblThisIsA";
            this.lblThisIsA.Size = new System.Drawing.Size(340, 18);
            this.lblThisIsA.TabIndex = 7;
            this.lblThisIsA.Text = "This is a demonstration page. No real payment is made.";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(20, 184);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(340, 8);
            this.progressBar.TabIndex = 8;
            this.progressBar.Visible = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(79)))));
            this.lblStatus.Location = new System.Drawing.Point(20, 196);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(340, 18);
            this.lblStatus.TabIndex = 9;
            // 
            // btnConfirm
            // 
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.Location = new System.Drawing.Point(20, 222);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(170, 32);
            this.btnConfirm.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "Confirm Payment";
            this.btnConfirm.Click += new System.EventHandler(this.Confirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(200, 222);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // PaymentGatewayDialog
            // 
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(380, 270);
            this.Controls.Add(this.pnlHead);
            this.Controls.Add(this.lblMerchant);
            this.Controls.Add(this.lblNoveMarketplace);
            this.Controls.Add(this.lblAccount2);
            this.Controls.Add(this.lblAccount);
            this.Controls.Add(this.lblAmount2);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblThisIsA);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PaymentGatewayDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Secure payment (demo)";
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblGateway;
        private System.Windows.Forms.Label lblMerchant;
        private System.Windows.Forms.Label lblNoveMarketplace;
        private System.Windows.Forms.Label lblAccount2;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.Label lblAmount2;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblThisIsA;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private Nove.Controls.NoveButton btnConfirm;
        private Nove.Controls.NoveButton btnCancel;
    }
}
