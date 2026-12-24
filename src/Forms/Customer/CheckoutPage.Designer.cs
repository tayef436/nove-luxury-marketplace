namespace Nove.Forms.CustomerArea
{
    partial class CheckoutPage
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
            this.cardForm = new Nove.Helpers.BorderPanel();
            this.cardSummary = new Nove.Helpers.BorderPanel();
            this.lblDeliveryPayment = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblDeliveryAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.errAddress = new System.Windows.Forms.Label();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.rdoCod = new System.Windows.Forms.RadioButton();
            this.rdoBkash = new System.Windows.Forms.RadioButton();
            this.rdoCard = new System.Windows.Forms.RadioButton();
            this.lblPayHint = new System.Windows.Forms.Label();
            this.lblNumber = new System.Windows.Forms.Label();
            this.txtNumber = new System.Windows.Forms.TextBox();
            this.lblTxn = new System.Windows.Forms.Label();
            this.txtTxn = new System.Windows.Forms.TextBox();
            this.errNumber = new System.Windows.Forms.Label();
            this.errTxn = new System.Windows.Forms.Label();
            this.btnPlace = new Nove.Controls.NoveButton();
            this.btnBack = new Nove.Controls.NoveButton();
            this.lblOrderSummary = new System.Windows.Forms.Label();
            this.gridSummary = new Nove.Controls.NoveGrid();
            this.lblDeliveryNote = new System.Windows.Forms.Label();
            this.cardForm.SuspendLayout();
            this.cardSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardForm
            // 
            this.cardForm.Location = new System.Drawing.Point(20, 13);
            this.cardForm.Name = "cardForm";
            this.cardForm.Size = new System.Drawing.Size(470, 440);
            this.cardForm.TabIndex = 0;
            this.cardForm.BackColor = System.Drawing.Color.White;
            this.cardForm.Controls.Add(this.lblDeliveryPayment);
            this.cardForm.Controls.Add(this.lblFullName);
            this.cardForm.Controls.Add(this.txtName);
            this.cardForm.Controls.Add(this.lblPhone);
            this.cardForm.Controls.Add(this.txtPhone);
            this.cardForm.Controls.Add(this.lblDeliveryAddress);
            this.cardForm.Controls.Add(this.txtAddress);
            this.cardForm.Controls.Add(this.errAddress);
            this.cardForm.Controls.Add(this.lblPaymentMethod);
            this.cardForm.Controls.Add(this.rdoCod);
            this.cardForm.Controls.Add(this.rdoBkash);
            this.cardForm.Controls.Add(this.rdoCard);
            this.cardForm.Controls.Add(this.lblPayHint);
            this.cardForm.Controls.Add(this.lblNumber);
            this.cardForm.Controls.Add(this.txtNumber);
            this.cardForm.Controls.Add(this.lblTxn);
            this.cardForm.Controls.Add(this.txtTxn);
            this.cardForm.Controls.Add(this.errNumber);
            this.cardForm.Controls.Add(this.errTxn);
            this.cardForm.Controls.Add(this.btnPlace);
            this.cardForm.Controls.Add(this.btnBack);
            // 
            // cardSummary
            // 
            this.cardSummary.Location = new System.Drawing.Point(510, 13);
            this.cardSummary.Name = "cardSummary";
            this.cardSummary.Size = new System.Drawing.Size(470, 300);
            this.cardSummary.TabIndex = 1;
            this.cardSummary.BackColor = System.Drawing.Color.White;
            this.cardSummary.Controls.Add(this.lblOrderSummary);
            this.cardSummary.Controls.Add(this.gridSummary);
            this.cardSummary.Controls.Add(this.lblDeliveryNote);
            // 
            // lblDeliveryPayment
            // 
            this.lblDeliveryPayment.AutoSize = false;
            this.lblDeliveryPayment.AutoEllipsis = true;
            this.lblDeliveryPayment.Location = new System.Drawing.Point(12, 7);
            this.lblDeliveryPayment.Name = "lblDeliveryPayment";
            this.lblDeliveryPayment.Size = new System.Drawing.Size(300, 25);
            this.lblDeliveryPayment.TabIndex = 0;
            this.lblDeliveryPayment.Text = "Delivery & Payment";
            this.lblDeliveryPayment.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblDeliveryPayment.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = false;
            this.lblFullName.AutoEllipsis = true;
            this.lblFullName.Location = new System.Drawing.Point(12, 36);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(215, 18);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblFullName.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(12, 53);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(215, 28);
            this.txtName.TabIndex = 2;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.ReadOnly = true;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = false;
            this.lblPhone.AutoEllipsis = true;
            this.lblPhone.Location = new System.Drawing.Point(237, 36);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(220, 18);
            this.lblPhone.TabIndex = 3;
            this.lblPhone.Text = "Phone";
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(237, 53);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(220, 28);
            this.txtPhone.TabIndex = 4;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.ReadOnly = true;
            // 
            // lblDeliveryAddress
            // 
            this.lblDeliveryAddress.AutoSize = false;
            this.lblDeliveryAddress.AutoEllipsis = true;
            this.lblDeliveryAddress.Location = new System.Drawing.Point(12, 104);
            this.lblDeliveryAddress.Name = "lblDeliveryAddress";
            this.lblDeliveryAddress.Size = new System.Drawing.Size(445, 18);
            this.lblDeliveryAddress.TabIndex = 5;
            this.lblDeliveryAddress.Text = "Delivery Address";
            this.lblDeliveryAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblDeliveryAddress.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(12, 121);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(445, 28);
            this.txtAddress.TabIndex = 6;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.MaxLength = 200;
            // 
            // errAddress
            // 
            this.errAddress.AutoSize = false;
            this.errAddress.AutoEllipsis = true;
            this.errAddress.Location = new System.Drawing.Point(12, 150);
            this.errAddress.Name = "errAddress";
            this.errAddress.Size = new System.Drawing.Size(445, 18);
            this.errAddress.TabIndex = 7;
            this.errAddress.Text = "";
            this.errAddress.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errAddress.BackColor = System.Drawing.Color.Transparent;
            this.errAddress.Visible = false;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = false;
            this.lblPaymentMethod.AutoEllipsis = true;
            this.lblPaymentMethod.Location = new System.Drawing.Point(12, 172);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(418, 18);
            this.lblPaymentMethod.TabIndex = 8;
            this.lblPaymentMethod.Text = "Payment Method";
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPaymentMethod.BackColor = System.Drawing.Color.Transparent;
            // 
            // rdoCod
            // 
            this.rdoCod.Location = new System.Drawing.Point(12, 192);
            this.rdoCod.Name = "rdoCod";
            this.rdoCod.Size = new System.Drawing.Size(150, 24);
            this.rdoCod.TabIndex = 9;
            this.rdoCod.Text = "Cash on Delivery";
            this.rdoCod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCod.BackColor = System.Drawing.Color.White;
            this.rdoCod.CheckedChanged += new System.EventHandler(this.Payment_CheckedChanged);
            // 
            // rdoBkash
            // 
            this.rdoBkash.Location = new System.Drawing.Point(170, 192);
            this.rdoBkash.Name = "rdoBkash";
            this.rdoBkash.Size = new System.Drawing.Size(90, 24);
            this.rdoBkash.TabIndex = 10;
            this.rdoBkash.Text = "bKash";
            this.rdoBkash.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoBkash.BackColor = System.Drawing.Color.White;
            this.rdoBkash.CheckedChanged += new System.EventHandler(this.Payment_CheckedChanged);
            // 
            // rdoCard
            // 
            this.rdoCard.Location = new System.Drawing.Point(270, 192);
            this.rdoCard.Name = "rdoCard";
            this.rdoCard.Size = new System.Drawing.Size(90, 24);
            this.rdoCard.TabIndex = 11;
            this.rdoCard.Text = "Card";
            this.rdoCard.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoCard.BackColor = System.Drawing.Color.White;
            this.rdoCard.CheckedChanged += new System.EventHandler(this.Payment_CheckedChanged);
            // 
            // lblPayHint
            // 
            this.lblPayHint.AutoSize = false;
            this.lblPayHint.AutoEllipsis = true;
            this.lblPayHint.Location = new System.Drawing.Point(12, 220);
            this.lblPayHint.Name = "lblPayHint";
            this.lblPayHint.Size = new System.Drawing.Size(445, 18);
            this.lblPayHint.TabIndex = 12;
            this.lblPayHint.Text = "";
            this.lblPayHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPayHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblPayHint.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = false;
            this.lblNumber.AutoEllipsis = true;
            this.lblNumber.Location = new System.Drawing.Point(12, 246);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(215, 18);
            this.lblNumber.TabIndex = 13;
            this.lblNumber.Text = "bKash Number";
            this.lblNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblNumber.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtNumber
            // 
            this.txtNumber.Location = new System.Drawing.Point(12, 263);
            this.txtNumber.Name = "txtNumber";
            this.txtNumber.Size = new System.Drawing.Size(215, 28);
            this.txtNumber.TabIndex = 14;
            this.txtNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumber.BackColor = System.Drawing.Color.White;
            this.txtNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumber.MaxLength = 23;
            // 
            // lblTxn
            // 
            this.lblTxn.AutoSize = false;
            this.lblTxn.AutoEllipsis = true;
            this.lblTxn.Location = new System.Drawing.Point(237, 246);
            this.lblTxn.Name = "lblTxn";
            this.lblTxn.Size = new System.Drawing.Size(220, 18);
            this.lblTxn.TabIndex = 15;
            this.lblTxn.Text = "Transaction ID";
            this.lblTxn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTxn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblTxn.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtTxn
            // 
            this.txtTxn.Location = new System.Drawing.Point(237, 263);
            this.txtTxn.Name = "txtTxn";
            this.txtTxn.Size = new System.Drawing.Size(220, 28);
            this.txtTxn.TabIndex = 16;
            this.txtTxn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTxn.BackColor = System.Drawing.Color.White;
            this.txtTxn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTxn.MaxLength = 40;
            // 
            // errNumber
            // 
            this.errNumber.AutoSize = false;
            this.errNumber.AutoEllipsis = true;
            this.errNumber.Location = new System.Drawing.Point(12, 292);
            this.errNumber.Name = "errNumber";
            this.errNumber.Size = new System.Drawing.Size(215, 32);
            this.errNumber.TabIndex = 17;
            this.errNumber.Text = "";
            this.errNumber.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errNumber.BackColor = System.Drawing.Color.Transparent;
            this.errNumber.Visible = false;
            // 
            // errTxn
            // 
            this.errTxn.AutoSize = false;
            this.errTxn.AutoEllipsis = true;
            this.errTxn.Location = new System.Drawing.Point(237, 292);
            this.errTxn.Name = "errTxn";
            this.errTxn.Size = new System.Drawing.Size(220, 32);
            this.errTxn.TabIndex = 18;
            this.errTxn.Text = "";
            this.errTxn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errTxn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.errTxn.BackColor = System.Drawing.Color.Transparent;
            this.errTxn.Visible = false;
            // 
            // btnPlace
            // 
            this.btnPlace.Location = new System.Drawing.Point(12, 337);
            this.btnPlace.Name = "btnPlace";
            this.btnPlace.Size = new System.Drawing.Size(445, 34);
            this.btnPlace.TabIndex = 19;
            this.btnPlace.Text = "Place Order";
            this.btnPlace.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnPlace.Click += new System.EventHandler(this.btnPlace_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(12, 381);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 28);
            this.btnBack.TabIndex = 20;
            this.btnBack.Text = "\u25C0 Back to Cart";
            this.btnBack.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblOrderSummary
            // 
            this.lblOrderSummary.AutoSize = false;
            this.lblOrderSummary.AutoEllipsis = true;
            this.lblOrderSummary.Location = new System.Drawing.Point(12, 7);
            this.lblOrderSummary.Name = "lblOrderSummary";
            this.lblOrderSummary.Size = new System.Drawing.Size(300, 25);
            this.lblOrderSummary.TabIndex = 0;
            this.lblOrderSummary.Text = "Order Summary";
            this.lblOrderSummary.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblOrderSummary.BackColor = System.Drawing.Color.Transparent;
            // 
            // gridSummary
            // 
            this.gridSummary.Location = new System.Drawing.Point(12, 36);
            this.gridSummary.Name = "gridSummary";
            this.gridSummary.Size = new System.Drawing.Size(446, 200);
            this.gridSummary.TabIndex = 1;
            // 
            // lblDeliveryNote
            // 
            this.lblDeliveryNote.AutoSize = false;
            this.lblDeliveryNote.AutoEllipsis = true;
            this.lblDeliveryNote.Location = new System.Drawing.Point(12, 248);
            this.lblDeliveryNote.Name = "lblDeliveryNote";
            this.lblDeliveryNote.Size = new System.Drawing.Size(300, 18);
            this.lblDeliveryNote.TabIndex = 2;
            this.lblDeliveryNote.Text = "Delivery: Free";
            this.lblDeliveryNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblDeliveryNote.BackColor = System.Drawing.Color.Transparent;
            // 
            // CheckoutPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.cardForm);
            this.Controls.Add(this.cardSummary);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "CheckoutPage";
            this.Size = new System.Drawing.Size(1000, 490);
            this.cardSummary.ResumeLayout(false);
            this.cardForm.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Helpers.BorderPanel cardForm;
        private Nove.Helpers.BorderPanel cardSummary;
        private System.Windows.Forms.Label lblDeliveryPayment;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblDeliveryAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label errAddress;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.RadioButton rdoCod;
        private System.Windows.Forms.RadioButton rdoBkash;
        private System.Windows.Forms.RadioButton rdoCard;
        private System.Windows.Forms.Label lblPayHint;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.TextBox txtNumber;
        private System.Windows.Forms.Label lblTxn;
        private System.Windows.Forms.TextBox txtTxn;
        private System.Windows.Forms.Label errNumber;
        private System.Windows.Forms.Label errTxn;
        private Nove.Controls.NoveButton btnPlace;
        private Nove.Controls.NoveButton btnBack;
        private System.Windows.Forms.Label lblOrderSummary;
        private Nove.Controls.NoveGrid gridSummary;
        private System.Windows.Forms.Label lblDeliveryNote;
    }
}
