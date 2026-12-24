namespace Nove.Forms.AdminArea
{
    partial class ProductReviewsPage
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
            this.grid = new Nove.Controls.NoveGrid();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(15, 12);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(790, 480);
            this.grid.TabIndex = 0;
            // 
            // ProductReviewsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.grid);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ProductReviewsPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
        }

        #endregion

        private Nove.Controls.NoveGrid grid;
    }
}
