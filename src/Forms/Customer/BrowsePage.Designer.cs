namespace Nove.Forms.CustomerArea
{
    partial class BrowsePage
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
            this.lblSearchByProduct = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new Nove.Controls.NoveButton();
            this.btnClear = new Nove.Controls.NoveButton();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.cboBrand = new System.Windows.Forms.ComboBox();
            this.lblPriceRange = new System.Windows.Forms.Label();
            this.cboPrice = new System.Windows.Forms.ComboBox();
            this.lblMinRating = new System.Windows.Forms.Label();
            this.cboRating = new System.Windows.Forms.ComboBox();
            this.chkInStock = new System.Windows.Forms.CheckBox();
            this.chkOffers = new System.Windows.Forms.CheckBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.grid = new Nove.Controls.NoveGrid();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSearchByProduct
            // 
            this.lblSearchByProduct.AutoSize = false;
            this.lblSearchByProduct.AutoEllipsis = true;
            this.lblSearchByProduct.Location = new System.Drawing.Point(20, 6);
            this.lblSearchByProduct.Name = "lblSearchByProduct";
            this.lblSearchByProduct.Size = new System.Drawing.Size(650, 18);
            this.lblSearchByProduct.TabIndex = 1;
            this.lblSearchByProduct.Text = "Search by product name, brand or keyword";
            this.lblSearchByProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchByProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblSearchByProduct.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(20, 23);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(650, 28);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.MaxLength = 100;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(680, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 28);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.Style = Nove.Controls.ButtonStyle.Black;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(790, 23);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 28);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear Filters";
            this.btnClear.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = false;
            this.lblCategory.AutoEllipsis = true;
            this.lblCategory.Location = new System.Drawing.Point(20, 66);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(225, 18);
            this.lblCategory.TabIndex = 5;
            this.lblCategory.Text = "Category";
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblCategory.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboCategory
            // 
            this.cboCategory.Location = new System.Drawing.Point(20, 83);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(225, 23);
            this.cboCategory.TabIndex = 6;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCategory.BackColor = System.Drawing.Color.White;
            this.cboCategory.Items.AddRange(new object[] {
                "All Categories"});
            this.cboCategory.SelectedIndex = 0;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = false;
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.Location = new System.Drawing.Point(255, 66);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(225, 18);
            this.lblBrand.TabIndex = 7;
            this.lblBrand.Text = "Brand";
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboBrand
            // 
            this.cboBrand.Location = new System.Drawing.Point(255, 83);
            this.cboBrand.Name = "cboBrand";
            this.cboBrand.Size = new System.Drawing.Size(225, 23);
            this.cboBrand.TabIndex = 8;
            this.cboBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboBrand.BackColor = System.Drawing.Color.White;
            this.cboBrand.Items.AddRange(new object[] {
                "All Brands"});
            this.cboBrand.SelectedIndex = 0;
            this.cboBrand.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblPriceRange
            // 
            this.lblPriceRange.AutoSize = false;
            this.lblPriceRange.AutoEllipsis = true;
            this.lblPriceRange.Location = new System.Drawing.Point(490, 66);
            this.lblPriceRange.Name = "lblPriceRange";
            this.lblPriceRange.Size = new System.Drawing.Size(225, 18);
            this.lblPriceRange.TabIndex = 9;
            this.lblPriceRange.Text = "Price Range";
            this.lblPriceRange.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblPriceRange.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboPrice
            // 
            this.cboPrice.Location = new System.Drawing.Point(490, 83);
            this.cboPrice.Name = "cboPrice";
            this.cboPrice.Size = new System.Drawing.Size(225, 23);
            this.cboPrice.TabIndex = 10;
            this.cboPrice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPrice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboPrice.BackColor = System.Drawing.Color.White;
            this.cboPrice.Items.AddRange(new object[] {
                "Any Price",
                "Under 50,000",
                "50,000 - 150,000",
                "150,000 - 300,000",
                "Above 300,000"});
            this.cboPrice.SelectedIndex = 0;
            this.cboPrice.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblMinRating
            // 
            this.lblMinRating.AutoSize = false;
            this.lblMinRating.AutoEllipsis = true;
            this.lblMinRating.Location = new System.Drawing.Point(725, 66);
            this.lblMinRating.Name = "lblMinRating";
            this.lblMinRating.Size = new System.Drawing.Size(225, 18);
            this.lblMinRating.TabIndex = 11;
            this.lblMinRating.Text = "Min. Rating";
            this.lblMinRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblMinRating.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboRating
            // 
            this.cboRating.Location = new System.Drawing.Point(725, 83);
            this.cboRating.Name = "cboRating";
            this.cboRating.Size = new System.Drawing.Size(225, 23);
            this.cboRating.TabIndex = 12;
            this.cboRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboRating.BackColor = System.Drawing.Color.White;
            this.cboRating.Items.AddRange(new object[] {
                "Any Rating",
                "4.0 and above",
                "3.0 and above",
                "2.0 and above"});
            this.cboRating.SelectedIndex = 0;
            this.cboRating.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // chkInStock
            // 
            this.chkInStock.Location = new System.Drawing.Point(20, 114);
            this.chkInStock.Name = "chkInStock";
            this.chkInStock.Width = 120;
            this.chkInStock.TabIndex = 13;
            this.chkInStock.Text = "In stock only";
            this.chkInStock.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkInStock.BackColor = System.Drawing.Color.Transparent;
            this.chkInStock.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // chkOffers
            // 
            this.chkOffers.Location = new System.Drawing.Point(150, 114);
            this.chkOffers.Name = "chkOffers";
            this.chkOffers.Width = 120;
            this.chkOffers.TabIndex = 14;
            this.chkOffers.Text = "Offers only";
            this.chkOffers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOffers.BackColor = System.Drawing.Color.Transparent;
            this.chkOffers.CheckedChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.AutoEllipsis = true;
            this.lblCount.Location = new System.Drawing.Point(780, 118);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(190, 18);
            this.lblCount.TabIndex = 15;
            this.lblCount.Text = "";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(20, 140);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(960, 330);
            this.grid.TabIndex = 16;
            this.grid.ButtonClicked += new System.Action<int, string>(this.grid_ButtonClicked);
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            // 
            // lblEmpty
            // 
            this.lblEmpty.AutoSize = true;
            this.lblEmpty.Location = new System.Drawing.Point(40, 180);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.TabIndex = 0;
            this.lblEmpty.Text = "No products match your filters.";
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblEmpty.BackColor = System.Drawing.Color.Transparent;
            this.lblEmpty.Visible = false;
            // 
            // BrowsePage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.lblSearchByProduct);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.cboCategory);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.cboBrand);
            this.Controls.Add(this.lblPriceRange);
            this.Controls.Add(this.cboPrice);
            this.Controls.Add(this.lblMinRating);
            this.Controls.Add(this.cboRating);
            this.Controls.Add(this.chkInStock);
            this.Controls.Add(this.chkOffers);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.grid);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "BrowsePage";
            this.Size = new System.Drawing.Size(1000, 490);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSearchByProduct;
        private System.Windows.Forms.TextBox txtSearch;
        private Nove.Controls.NoveButton btnSearch;
        private Nove.Controls.NoveButton btnClear;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.ComboBox cboBrand;
        private System.Windows.Forms.Label lblPriceRange;
        private System.Windows.Forms.ComboBox cboPrice;
        private System.Windows.Forms.Label lblMinRating;
        private System.Windows.Forms.ComboBox cboRating;
        private System.Windows.Forms.CheckBox chkInStock;
        private System.Windows.Forms.CheckBox chkOffers;
        private System.Windows.Forms.Label lblCount;
        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblEmpty;
    }
}
