namespace Nove.Forms.SuperAdminArea
{
    partial class AllUsersPage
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
            this.lblSearchNameEmail = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cboType = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnSearch = new Nove.Controls.NoveButton();
            this.btnClear = new Nove.Controls.NoveButton();
            this.grid = new Nove.Controls.NoveGrid();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnToggle = new Nove.Controls.NoveButton();
            this.SuspendLayout();
            // 
            // lblSearchNameEmail
            // 
            this.lblSearchNameEmail.AutoSize = false;
            this.lblSearchNameEmail.AutoEllipsis = true;
            this.lblSearchNameEmail.Location = new System.Drawing.Point(20, 14);
            this.lblSearchNameEmail.Name = "lblSearchNameEmail";
            this.lblSearchNameEmail.Size = new System.Drawing.Size(230, 18);
            this.lblSearchNameEmail.TabIndex = 0;
            this.lblSearchNameEmail.Text = "Search name / email";
            this.lblSearchNameEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchNameEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblSearchNameEmail.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(20, 31);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 28);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.MaxLength = 100;
            // 
            // lblType
            // 
            this.lblType.AutoSize = false;
            this.lblType.AutoEllipsis = true;
            this.lblType.Location = new System.Drawing.Point(260, 14);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(130, 18);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type";
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblType.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboType
            // 
            this.cboType.Location = new System.Drawing.Point(260, 31);
            this.cboType.Name = "cboType";
            this.cboType.Size = new System.Drawing.Size(130, 23);
            this.cboType.TabIndex = 3;
            this.cboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboType.BackColor = System.Drawing.Color.White;
            this.cboType.Items.AddRange(new object[] {
                "All",
                "SuperAdmin",
                "Admin",
                "Customer"});
            this.cboType.SelectedIndex = 0;
            this.cboType.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = false;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(400, 14);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(130, 18);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboStatus
            // 
            this.cboStatus.Location = new System.Drawing.Point(400, 31);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(130, 23);
            this.cboStatus.TabIndex = 5;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.BackColor = System.Drawing.Color.White;
            this.cboStatus.Items.AddRange(new object[] {
                "All",
                "Active",
                "Inactive"});
            this.cboStatus.SelectedIndex = 0;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(540, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 28);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.Style = Nove.Controls.ButtonStyle.Black;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(628, 31);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(70, 28);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(20, 78);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(780, 340);
            this.grid.TabIndex = 8;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.AutoEllipsis = true;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCount.Location = new System.Drawing.Point(20, 426);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(300, 18);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnToggle
            // 
            this.btnToggle.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnToggle.Location = new System.Drawing.Point(20, 450);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(150, 28);
            this.btnToggle.TabIndex = 10;
            this.btnToggle.Text = "Deactivate User";
            this.btnToggle.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            // 
            // AllUsersPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblSearchNameEmail);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cboType);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnToggle);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "AllUsersPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSearchNameEmail;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private Nove.Controls.NoveButton btnSearch;
        private Nove.Controls.NoveButton btnClear;
        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblCount;
        private Nove.Controls.NoveButton btnToggle;
    }
}
