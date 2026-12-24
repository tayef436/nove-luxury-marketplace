namespace Nove.Forms.CustomerArea
{
    partial class ProductDetailsPage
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
            this.pnlImage = new System.Windows.Forms.Panel();
            this.lblName = new System.Windows.Forms.Label();
            this.lblMeta = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblWas = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new Nove.Controls.NoveButton();
            this.btnBack = new Nove.Controls.NoveButton();
            this.lblReviews = new System.Windows.Forms.Label();
            this.gridReviews = new Nove.Controls.NoveGrid();
            this.SuspendLayout();
            // 
            // pnlImage
            // 
            this.pnlImage.Location = new System.Drawing.Point(20, 13);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(220, 220);
            this.pnlImage.TabIndex = 0;
            this.pnlImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlImage.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlImage_Paint);
            // 
            // lblName
            // 
            this.lblName.AutoSize = false;
            this.lblName.AutoEllipsis = true;
            this.lblName.Location = new System.Drawing.Point(265, 11);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(700, 32);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "";
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblMeta
            // 
            this.lblMeta.AutoSize = false;
            this.lblMeta.AutoEllipsis = true;
            this.lblMeta.Location = new System.Drawing.Point(265, 46);
            this.lblMeta.Name = "lblMeta";
            this.lblMeta.Size = new System.Drawing.Size(700, 18);
            this.lblMeta.TabIndex = 2;
            this.lblMeta.Text = "";
            this.lblMeta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblMeta.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = false;
            this.lblPrice.AutoEllipsis = true;
            this.lblPrice.Location = new System.Drawing.Point(265, 70);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(400, 34);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "";
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblWas
            // 
            this.lblWas.AutoSize = false;
            this.lblWas.AutoEllipsis = true;
            this.lblWas.Location = new System.Drawing.Point(265, 104);
            this.lblWas.Name = "lblWas";
            this.lblWas.Size = new System.Drawing.Size(400, 18);
            this.lblWas.TabIndex = 4;
            this.lblWas.Text = "";
            this.lblWas.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblWas.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = false;
            this.lblInfo.AutoEllipsis = false;
            this.lblInfo.Location = new System.Drawing.Point(265, 124);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(700, 70);
            this.lblInfo.TabIndex = 5;
            this.lblInfo.Text = "";
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = false;
            this.lblQuantity.AutoEllipsis = true;
            this.lblQuantity.Location = new System.Drawing.Point(265, 198);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(90, 18);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblQuantity.BackColor = System.Drawing.Color.Transparent;
            // 
            // numQty
            // 
            this.numQty.Location = new System.Drawing.Point(265, 215);
            this.numQty.Name = "numQty";
            this.numQty.Width = 90;
            this.numQty.TabIndex = 7;
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(365, 214);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 28);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add to Cart";
            this.btnAdd.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(505, 214);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(140, 28);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "\u25C0 Back to Browse";
            this.btnBack.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblReviews
            // 
            this.lblReviews.AutoSize = false;
            this.lblReviews.AutoEllipsis = true;
            this.lblReviews.Location = new System.Drawing.Point(20, 258);
            this.lblReviews.Name = "lblReviews";
            this.lblReviews.Size = new System.Drawing.Size(400, 25);
            this.lblReviews.TabIndex = 10;
            this.lblReviews.Text = "Customer Reviews";
            this.lblReviews.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReviews.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblReviews.BackColor = System.Drawing.Color.Transparent;
            // 
            // gridReviews
            // 
            this.gridReviews.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.gridReviews.Location = new System.Drawing.Point(20, 285);
            this.gridReviews.Name = "gridReviews";
            this.gridReviews.Size = new System.Drawing.Size(960, 190);
            this.gridReviews.TabIndex = 11;
            // 
            // ProductDetailsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlImage);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblMeta);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblWas);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblReviews);
            this.Controls.Add(this.gridReviews);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ProductDetailsPage";
            this.Size = new System.Drawing.Size(1000, 490);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlImage;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblWas;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQty;
        private Nove.Controls.NoveButton btnAdd;
        private Nove.Controls.NoveButton btnBack;
        private System.Windows.Forms.Label lblReviews;
        private Nove.Controls.NoveGrid gridReviews;
    }
}
