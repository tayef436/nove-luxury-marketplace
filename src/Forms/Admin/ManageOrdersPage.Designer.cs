namespace Nove.Forms.AdminArea
{
    partial class ManageOrdersPage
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblItemsOfYour = new System.Windows.Forms.Label();
            this.grid = new Nove.Controls.NoveGrid();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnShip = new Nove.Controls.NoveButton();
            this.btnDeliver = new Nove.Controls.NoveButton();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = false;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(15, 14);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(160, 18);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Status";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboStatus
            // 
            this.cboStatus.Location = new System.Drawing.Point(15, 31);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(160, 23);
            this.cboStatus.TabIndex = 1;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.BackColor = System.Drawing.Color.White;
            this.cboStatus.Items.AddRange(new object[] {
                "All",
                "Processing",
                "Shipped",
                "Delivered"});
            this.cboStatus.SelectedIndex = 0;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblItemsOfYour
            // 
            this.lblItemsOfYour.AutoSize = false;
            this.lblItemsOfYour.AutoEllipsis = true;
            this.lblItemsOfYour.Location = new System.Drawing.Point(195, 36);
            this.lblItemsOfYour.Name = "lblItemsOfYour";
            this.lblItemsOfYour.Size = new System.Drawing.Size(600, 18);
            this.lblItemsOfYour.TabIndex = 2;
            this.lblItemsOfYour.Text = "Items of your brand only. Status moves forward only: Processing \u2192 Shipped \u2192 Delivered.";
            this.lblItemsOfYour.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemsOfYour.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblItemsOfYour.BackColor = System.Drawing.Color.Transparent;
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(15, 78);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(790, 340);
            this.grid.TabIndex = 3;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.AutoEllipsis = true;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCount.Location = new System.Drawing.Point(15, 426);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(300, 18);
            this.lblCount.TabIndex = 4;
            this.lblCount.Text = "";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnShip
            // 
            this.btnShip.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnShip.Location = new System.Drawing.Point(15, 450);
            this.btnShip.Name = "btnShip";
            this.btnShip.Size = new System.Drawing.Size(150, 28);
            this.btnShip.TabIndex = 5;
            this.btnShip.Text = "Mark as Shipped";
            this.btnShip.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnShip.Click += new System.EventHandler(this.btnShip_Click);
            // 
            // btnDeliver
            // 
            this.btnDeliver.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnDeliver.Location = new System.Drawing.Point(175, 450);
            this.btnDeliver.Name = "btnDeliver";
            this.btnDeliver.Size = new System.Drawing.Size(160, 28);
            this.btnDeliver.TabIndex = 6;
            this.btnDeliver.Text = "Mark as Delivered";
            this.btnDeliver.Style = Nove.Controls.ButtonStyle.Black;
            this.btnDeliver.Click += new System.EventHandler(this.btnDeliver_Click);
            // 
            // ManageOrdersPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.lblItemsOfYour);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnShip);
            this.Controls.Add(this.btnDeliver);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ManageOrdersPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblItemsOfYour;
        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblCount;
        private Nove.Controls.NoveButton btnShip;
        private Nove.Controls.NoveButton btnDeliver;
    }
}
