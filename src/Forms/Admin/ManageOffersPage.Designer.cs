namespace Nove.Forms.AdminArea
{
    partial class ManageOffersPage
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
            this.card = new Nove.Helpers.BorderPanel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.numDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.lblPreview = new System.Windows.Forms.Label();
            this.btnAdd = new Nove.Controls.NoveButton();
            this.btnUpdate = new Nove.Controls.NoveButton();
            this.btnDelete = new Nove.Controls.NoveButton();
            this.lblOneProductCannot = new System.Windows.Forms.Label();
            this.grid = new Nove.Controls.NoveGrid();
            this.card.SuspendLayout();
            this.SuspendLayout();
            // 
            // card
            // 
            this.card.Location = new System.Drawing.Point(15, 12);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(255, 330);
            this.card.TabIndex = 0;
            this.card.BackColor = System.Drawing.Color.White;
            this.card.Controls.Add(this.lblProduct);
            this.card.Controls.Add(this.cboProduct);
            this.card.Controls.Add(this.lblDiscount);
            this.card.Controls.Add(this.numDiscount);
            this.card.Controls.Add(this.lblStartDate);
            this.card.Controls.Add(this.lblEndDate);
            this.card.Controls.Add(this.dtStart);
            this.card.Controls.Add(this.dtEnd);
            this.card.Controls.Add(this.lblPreview);
            this.card.Controls.Add(this.btnAdd);
            this.card.Controls.Add(this.btnUpdate);
            this.card.Controls.Add(this.btnDelete);
            this.card.Controls.Add(this.lblOneProductCannot);
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = false;
            this.lblProduct.AutoEllipsis = true;
            this.lblProduct.Location = new System.Drawing.Point(10, 10);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(235, 18);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "Product";
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblProduct.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboProduct
            // 
            this.cboProduct.Location = new System.Drawing.Point(10, 27);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Size = new System.Drawing.Size(235, 23);
            this.cboProduct.TabIndex = 1;
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboProduct.BackColor = System.Drawing.Color.White;
            this.cboProduct.SelectedIndexChanged += new System.EventHandler(this.Preview_Changed);
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = false;
            this.lblDiscount.AutoEllipsis = true;
            this.lblDiscount.Location = new System.Drawing.Point(10, 62);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(235, 18);
            this.lblDiscount.TabIndex = 2;
            this.lblDiscount.Text = "Discount (%)";
            this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblDiscount.BackColor = System.Drawing.Color.Transparent;
            // 
            // numDiscount
            // 
            this.numDiscount.Location = new System.Drawing.Point(10, 79);
            this.numDiscount.Name = "numDiscount";
            this.numDiscount.Width = 100;
            this.numDiscount.TabIndex = 3;
            this.numDiscount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDiscount.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            this.numDiscount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numDiscount.ValueChanged += new System.EventHandler(this.Preview_Changed);
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = false;
            this.lblStartDate.AutoEllipsis = true;
            this.lblStartDate.Location = new System.Drawing.Point(10, 114);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(110, 18);
            this.lblStartDate.TabIndex = 4;
            this.lblStartDate.Text = "Start date";
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblStartDate.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = false;
            this.lblEndDate.AutoEllipsis = true;
            this.lblEndDate.Location = new System.Drawing.Point(135, 114);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(110, 18);
            this.lblEndDate.TabIndex = 5;
            this.lblEndDate.Text = "End date";
            this.lblEndDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblEndDate.BackColor = System.Drawing.Color.Transparent;
            // 
            // dtStart
            // 
            this.dtStart.Location = new System.Drawing.Point(10, 131);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(110, 23);
            this.dtStart.TabIndex = 6;
            this.dtStart.CustomFormat = "dd MMM yyyy";
            this.dtStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // 
            // dtEnd
            // 
            this.dtEnd.Location = new System.Drawing.Point(135, 131);
            this.dtEnd.Name = "dtEnd";
            this.dtEnd.Size = new System.Drawing.Size(110, 23);
            this.dtEnd.TabIndex = 7;
            this.dtEnd.CustomFormat = "dd MMM yyyy";
            this.dtEnd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // 
            // lblPreview
            // 
            this.lblPreview.AutoSize = false;
            this.lblPreview.AutoEllipsis = true;
            this.lblPreview.Location = new System.Drawing.Point(10, 168);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(235, 34);
            this.lblPreview.TabIndex = 8;
            this.lblPreview.Text = "";
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblPreview.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(10, 215);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(110, 28);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Add Offer";
            this.btnAdd.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(128, 215);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 28);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Style = Nove.Controls.ButtonStyle.Black;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(10, 253);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 28);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Style = Nove.Controls.ButtonStyle.Danger;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblOneProductCannot
            // 
            this.lblOneProductCannot.AutoSize = false;
            this.lblOneProductCannot.AutoEllipsis = true;
            this.lblOneProductCannot.Location = new System.Drawing.Point(10, 289);
            this.lblOneProductCannot.Name = "lblOneProductCannot";
            this.lblOneProductCannot.Size = new System.Drawing.Size(235, 32);
            this.lblOneProductCannot.TabIndex = 12;
            this.lblOneProductCannot.Text = "One product cannot have two overlapping offers. The discounted price is used in the customer's cart and invoice.";
            this.lblOneProductCannot.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOneProductCannot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblOneProductCannot.BackColor = System.Drawing.Color.Transparent;
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(285, 12);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(520, 480);
            this.grid.TabIndex = 1;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // ManageOffersPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.card);
            this.Controls.Add(this.grid);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ManageOffersPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.card.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Helpers.BorderPanel card;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.Label lblPreview;
        private Nove.Controls.NoveButton btnAdd;
        private Nove.Controls.NoveButton btnUpdate;
        private Nove.Controls.NoveButton btnDelete;
        private System.Windows.Forms.Label lblOneProductCannot;
        private Nove.Controls.NoveGrid grid;
    }
}
