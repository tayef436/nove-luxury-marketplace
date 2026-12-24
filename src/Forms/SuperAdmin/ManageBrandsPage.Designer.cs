namespace Nove.Forms.SuperAdminArea
{
    partial class ManageBrandsPage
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
            this.lblSearchBrandOwner = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblAvgRating = new System.Windows.Forms.Label();
            this.cboRating = new System.Windows.Forms.ComboBox();
            this.btnSearch = new Nove.Controls.NoveButton();
            this.btnClear = new Nove.Controls.NoveButton();
            this.grid = new Nove.Controls.NoveGrid();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnApprove = new Nove.Controls.NoveButton();
            this.btnReject = new Nove.Controls.NoveButton();
            this.btnSuspend = new Nove.Controls.NoveButton();
            this.btnCommission = new Nove.Controls.NoveButton();
            this.btnDelete = new Nove.Controls.NoveButton();
            this.SuspendLayout();
            // 
            // lblSearchBrandOwner
            // 
            this.lblSearchBrandOwner.AutoSize = false;
            this.lblSearchBrandOwner.AutoEllipsis = true;
            this.lblSearchBrandOwner.Location = new System.Drawing.Point(20, 14);
            this.lblSearchBrandOwner.Name = "lblSearchBrandOwner";
            this.lblSearchBrandOwner.Size = new System.Drawing.Size(230, 18);
            this.lblSearchBrandOwner.TabIndex = 0;
            this.lblSearchBrandOwner.Text = "Search brand / owner";
            this.lblSearchBrandOwner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBrandOwner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblSearchBrandOwner.BackColor = System.Drawing.Color.Transparent;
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
            // lblStatus
            // 
            this.lblStatus.AutoSize = false;
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Location = new System.Drawing.Point(260, 14);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(130, 18);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboStatus
            // 
            this.cboStatus.Location = new System.Drawing.Point(260, 31);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(130, 23);
            this.cboStatus.TabIndex = 3;
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboStatus.BackColor = System.Drawing.Color.White;
            this.cboStatus.Items.AddRange(new object[] {
                "All",
                "Pending",
                "Approved",
                "Rejected",
                "Suspended"});
            this.cboStatus.SelectedIndex = 0;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // lblAvgRating
            // 
            this.lblAvgRating.AutoSize = false;
            this.lblAvgRating.AutoEllipsis = true;
            this.lblAvgRating.Location = new System.Drawing.Point(400, 14);
            this.lblAvgRating.Name = "lblAvgRating";
            this.lblAvgRating.Size = new System.Drawing.Size(150, 18);
            this.lblAvgRating.TabIndex = 4;
            this.lblAvgRating.Text = "Avg Rating";
            this.lblAvgRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAvgRating.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboRating
            // 
            this.cboRating.Location = new System.Drawing.Point(400, 31);
            this.cboRating.Name = "cboRating";
            this.cboRating.Size = new System.Drawing.Size(150, 23);
            this.cboRating.TabIndex = 5;
            this.cboRating.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboRating.BackColor = System.Drawing.Color.White;
            this.cboRating.Items.AddRange(new object[] {
                "All Ratings",
                "Below 2.5",
                "2.5 to 3.9",
                "4.0 and above",
                "No reviews yet"});
            this.cboRating.SelectedIndex = 0;
            this.cboRating.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(560, 31);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 28);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "Search";
            this.btnSearch.Style = Nove.Controls.ButtonStyle.Black;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(648, 31);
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
            this.grid.Size = new System.Drawing.Size(780, 330);
            this.grid.TabIndex = 8;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.AutoEllipsis = true;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCount.Location = new System.Drawing.Point(20, 416);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(300, 18);
            this.lblCount.TabIndex = 9;
            this.lblCount.Text = "";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnApprove
            // 
            this.btnApprove.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnApprove.Location = new System.Drawing.Point(20, 440);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(100, 28);
            this.btnApprove.TabIndex = 10;
            this.btnApprove.Text = "Approve";
            this.btnApprove.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnReject.Location = new System.Drawing.Point(130, 440);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(100, 28);
            this.btnReject.TabIndex = 11;
            this.btnReject.Text = "Reject";
            this.btnReject.Style = Nove.Controls.ButtonStyle.Danger;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnSuspend
            // 
            this.btnSuspend.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnSuspend.Location = new System.Drawing.Point(240, 440);
            this.btnSuspend.Name = "btnSuspend";
            this.btnSuspend.Size = new System.Drawing.Size(100, 28);
            this.btnSuspend.TabIndex = 12;
            this.btnSuspend.Text = "Suspend";
            this.btnSuspend.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnSuspend.Click += new System.EventHandler(this.btnSuspend_Click);
            // 
            // btnCommission
            // 
            this.btnCommission.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnCommission.Location = new System.Drawing.Point(350, 440);
            this.btnCommission.Name = "btnCommission";
            this.btnCommission.Size = new System.Drawing.Size(130, 28);
            this.btnCommission.TabIndex = 13;
            this.btnCommission.Text = "Set Commission";
            this.btnCommission.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnCommission.Click += new System.EventHandler(this.btnCommission_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnDelete.Location = new System.Drawing.Point(490, 440);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(120, 28);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "Delete Brand";
            this.btnDelete.Style = Nove.Controls.ButtonStyle.Danger;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // ManageBrandsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblSearchBrandOwner);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.lblAvgRating);
            this.Controls.Add(this.cboRating);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnSuspend);
            this.Controls.Add(this.btnCommission);
            this.Controls.Add(this.btnDelete);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ManageBrandsPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSearchBrandOwner;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblAvgRating;
        private System.Windows.Forms.ComboBox cboRating;
        private Nove.Controls.NoveButton btnSearch;
        private Nove.Controls.NoveButton btnClear;
        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblCount;
        private Nove.Controls.NoveButton btnApprove;
        private Nove.Controls.NoveButton btnReject;
        private Nove.Controls.NoveButton btnSuspend;
        private Nove.Controls.NoveButton btnCommission;
        private Nove.Controls.NoveButton btnDelete;
    }
}
