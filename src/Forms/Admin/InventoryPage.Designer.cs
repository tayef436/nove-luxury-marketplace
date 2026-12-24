namespace Nove.Forms.AdminArea
{
    partial class InventoryPage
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
            this.cardProducts = new Nove.Controls.KpiCard();
            this.cardSold = new Nove.Controls.KpiCard();
            this.cardStock = new Nove.Controls.KpiCard();
            this.cardLow = new Nove.Controls.KpiCard();
            this.lblBanner = new System.Windows.Forms.Label();
            this.grid = new Nove.Controls.NoveGrid();
            this.btnRestock = new Nove.Controls.NoveButton();
            this.SuspendLayout();
            // 
            // cardProducts
            // 
            this.cardProducts.Location = new System.Drawing.Point(15, 17);
            this.cardProducts.Name = "cardProducts";
            this.cardProducts.Size = new System.Drawing.Size(186, 58);
            this.cardProducts.TabIndex = 0;
            this.cardProducts.Caption = "Products";
            this.cardProducts.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            // 
            // cardSold
            // 
            this.cardSold.Location = new System.Drawing.Point(216, 17);
            this.cardSold.Name = "cardSold";
            this.cardSold.Size = new System.Drawing.Size(186, 58);
            this.cardSold.TabIndex = 1;
            this.cardSold.Caption = "Units sold";
            this.cardSold.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            // 
            // cardStock
            // 
            this.cardStock.Location = new System.Drawing.Point(417, 17);
            this.cardStock.Name = "cardStock";
            this.cardStock.Size = new System.Drawing.Size(186, 58);
            this.cardStock.TabIndex = 2;
            this.cardStock.Caption = "Units in stock";
            this.cardStock.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(79)))));
            // 
            // cardLow
            // 
            this.cardLow.Location = new System.Drawing.Point(618, 17);
            this.cardLow.Name = "cardLow";
            this.cardLow.Size = new System.Drawing.Size(186, 58);
            this.cardLow.TabIndex = 3;
            this.cardLow.Caption = "Low-stock";
            this.cardLow.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            // 
            // lblBanner
            // 
            this.lblBanner.Location = new System.Drawing.Point(15, 90);
            this.lblBanner.Name = "lblBanner";
            this.lblBanner.Size = new System.Drawing.Size(790, 30);
            this.lblBanner.TabIndex = 4;
            this.lblBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBanner.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblBanner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(15, 132);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(790, 330);
            this.grid.TabIndex = 5;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // btnRestock
            // 
            this.btnRestock.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnRestock.Location = new System.Drawing.Point(15, 476);
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Size = new System.Drawing.Size(150, 28);
            this.btnRestock.TabIndex = 6;
            this.btnRestock.Text = "Restock Selected";
            this.btnRestock.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnRestock.Click += new System.EventHandler(this.btnRestock_Click);
            // 
            // InventoryPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.cardProducts);
            this.Controls.Add(this.cardSold);
            this.Controls.Add(this.cardStock);
            this.Controls.Add(this.cardLow);
            this.Controls.Add(this.lblBanner);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.btnRestock);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "InventoryPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Controls.KpiCard cardProducts;
        private Nove.Controls.KpiCard cardSold;
        private Nove.Controls.KpiCard cardStock;
        private Nove.Controls.KpiCard cardLow;
        private System.Windows.Forms.Label lblBanner;
        private Nove.Controls.NoveGrid grid;
        private Nove.Controls.NoveButton btnRestock;
    }
}
