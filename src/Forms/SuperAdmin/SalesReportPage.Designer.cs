namespace Nove.Forms.SuperAdminArea
{
    partial class SalesReportPage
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
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.lblBrand = new System.Windows.Forms.Label();
            this.cboBrand = new System.Windows.Forms.ComboBox();
            this.btnGenerate = new Nove.Controls.NoveButton();
            this.btnExport = new Nove.Controls.NoveButton();
            this.grid = new Nove.Controls.NoveGrid();
            this.cardRevenue = new Nove.Controls.KpiCard();
            this.cardCommission = new Nove.Controls.KpiCard();
            this.cardTop = new Nove.Controls.KpiCard();
            this.SuspendLayout();
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = false;
            this.lblFrom.AutoEllipsis = true;
            this.lblFrom.Location = new System.Drawing.Point(20, 14);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(130, 18);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "From";
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblFrom.BackColor = System.Drawing.Color.Transparent;
            // 
            // dtFrom
            // 
            this.dtFrom.Location = new System.Drawing.Point(20, 31);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(130, 23);
            this.dtFrom.TabIndex = 1;
            this.dtFrom.CustomFormat = "dd MMM yyyy";
            this.dtFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = false;
            this.lblTo.AutoEllipsis = true;
            this.lblTo.Location = new System.Drawing.Point(160, 14);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(130, 18);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "To";
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            // 
            // dtTo
            // 
            this.dtTo.Location = new System.Drawing.Point(160, 31);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(130, 23);
            this.dtTo.TabIndex = 3;
            this.dtTo.CustomFormat = "dd MMM yyyy";
            this.dtTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = false;
            this.lblBrand.AutoEllipsis = true;
            this.lblBrand.Location = new System.Drawing.Point(300, 14);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(170, 18);
            this.lblBrand.TabIndex = 4;
            this.lblBrand.Text = "Brand";
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            // 
            // cboBrand
            // 
            this.cboBrand.Location = new System.Drawing.Point(300, 31);
            this.cboBrand.Name = "cboBrand";
            this.cboBrand.Size = new System.Drawing.Size(170, 23);
            this.cboBrand.TabIndex = 5;
            this.cboBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboBrand.BackColor = System.Drawing.Color.White;
            this.cboBrand.Items.AddRange(new object[] {
                "All Brands"});
            this.cboBrand.SelectedIndex = 0;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(480, 31);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(140, 28);
            this.btnGenerate.TabIndex = 6;
            this.btnGenerate.Text = "Generate Report";
            this.btnGenerate.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(628, 31);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 28);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Export CSV";
            this.btnExport.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
            this.grid.Location = new System.Drawing.Point(20, 78);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(780, 245);
            this.grid.TabIndex = 8;
            // 
            // cardRevenue
            // 
            this.cardRevenue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cardRevenue.Location = new System.Drawing.Point(20, 445);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Width = 250;
            this.cardRevenue.TabIndex = 9;
            this.cardRevenue.Caption = "Total revenue";
            this.cardRevenue.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            // 
            // cardCommission
            // 
            this.cardCommission.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cardCommission.Location = new System.Drawing.Point(285, 445);
            this.cardCommission.Name = "cardCommission";
            this.cardCommission.Width = 250;
            this.cardCommission.TabIndex = 10;
            this.cardCommission.Caption = "Platform commission";
            this.cardCommission.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(79)))));
            // 
            // cardTop
            // 
            this.cardTop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cardTop.Location = new System.Drawing.Point(550, 445);
            this.cardTop.Name = "cardTop";
            this.cardTop.Width = 250;
            this.cardTop.TabIndex = 11;
            this.cardTop.Caption = "Top brand";
            this.cardTop.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            // 
            // SalesReportPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.cboBrand);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.cardRevenue);
            this.Controls.Add(this.cardCommission);
            this.Controls.Add(this.cardTop);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "SalesReportPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.ComboBox cboBrand;
        private Nove.Controls.NoveButton btnGenerate;
        private Nove.Controls.NoveButton btnExport;
        private Nove.Controls.NoveGrid grid;
        private Nove.Controls.KpiCard cardRevenue;
        private Nove.Controls.KpiCard cardCommission;
        private Nove.Controls.KpiCard cardTop;
    }
}
