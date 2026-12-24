namespace Nove.Forms.SuperAdminArea
{
    partial class ModerateReviewsPage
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
            this.lblBrand = new System.Windows.Forms.Label();
            this.cboBrand = new System.Windows.Forms.ComboBox();
            this.lblRating = new System.Windows.Forms.Label();
            this.cboStars = new System.Windows.Forms.ComboBox();
            this.grid = new Nove.Controls.NoveGrid();
            this.lblCount = new System.Windows.Forms.Label();
            this.lblLbl = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.btnDelete = new Nove.Controls.NoveButton();
            this.SuspendLayout();
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = false;
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.Location = new System.Drawing.Point(20, 14);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(220, 18);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "Brand";
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboBrand
            // 
            this.cboBrand.Location = new System.Drawing.Point(20, 31);
            this.cboBrand.Name = "cboBrand";
            this.cboBrand.Size = new System.Drawing.Size(220, 23);
            this.cboBrand.TabIndex = 1;
            this.cboBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboBrand.BackColor = System.Drawing.Color.White;
            this.cboBrand.Items.AddRange(new object[] {
                "All Brands"});
            this.cboBrand.SelectedIndex = 0;
            this.cboBrand.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = false;
            this.lblRating.AutoEllipsis = true;
            this.lblRating.Location = new System.Drawing.Point(250, 14);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(160, 18);
            this.lblRating.TabIndex = 2;
            this.lblRating.Text = "Rating";
            this.lblRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblRating.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboStars
            // 
            this.cboStars.Location = new System.Drawing.Point(250, 31);
            this.cboStars.Name = "cboStars";
            this.cboStars.Size = new System.Drawing.Size(160, 23);
            this.cboStars.TabIndex = 3;
            this.cboStars.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStars.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStars.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStars.BackColor = System.Drawing.Color.White;
            this.cboStars.Items.AddRange(new object[] {
                "All ratings",
                "1-2 stars",
                "3 stars",
                "4-5 stars"});
            this.cboStars.SelectedIndex = 0;
            this.cboStars.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(20, 78);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(780, 290);
            this.grid.TabIndex = 4;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.AutoEllipsis = true;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCount.Location = new System.Drawing.Point(20, 374);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(300, 18);
            this.lblCount.TabIndex = 5;
            this.lblCount.Text = "";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblLbl
            // 
            this.lblLbl.AutoSize = false;
            this.lblLbl.AutoEllipsis = true;
            this.lblLbl.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblLbl.Location = new System.Drawing.Point(20, 396);
            this.lblLbl.Name = "lblLbl";
            this.lblLbl.Size = new System.Drawing.Size(200, 18);
            this.lblLbl.TabIndex = 6;
            this.lblLbl.Text = "Full comment";
            this.lblLbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblLbl.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtComment
            // 
            this.txtComment.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtComment.Location = new System.Drawing.Point(20, 414);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(640, 60);
            this.txtComment.TabIndex = 7;
            this.txtComment.Multiline = true;
            this.txtComment.ReadOnly = true;
            this.txtComment.BackColor = System.Drawing.Color.White;
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnDelete.Location = new System.Drawing.Point(670, 414);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(130, 28);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Delete Review";
            this.btnDelete.Style = Nove.Controls.ButtonStyle.Danger;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // ModerateReviewsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.cboBrand);
            this.Controls.Add(this.lblRating);
            this.Controls.Add(this.cboStars);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblLbl);
            this.Controls.Add(this.txtComment);
            this.Controls.Add(this.btnDelete);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ModerateReviewsPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.ComboBox cboBrand;
        private System.Windows.Forms.Label lblRating;
        private System.Windows.Forms.ComboBox cboStars;
        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblLbl;
        private System.Windows.Forms.TextBox txtComment;
        private Nove.Controls.NoveButton btnDelete;
    }
}
