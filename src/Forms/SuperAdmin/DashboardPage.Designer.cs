namespace Nove.Forms.SuperAdminArea
{
    partial class DashboardPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cardRevenue = new Nove.Controls.KpiCard();
            this.cardCommission = new Nove.Controls.KpiCard();
            this.cardOrders = new Nove.Controls.KpiCard();
            this.cardPending = new Nove.Controls.KpiCard();
            this.lblBrandHead = new System.Windows.Forms.Label();
            this.lblAlertHead = new System.Windows.Forms.Label();
            this.gridBrands = new Nove.Controls.NoveGrid();
            this.pnlAlerts = new System.Windows.Forms.Panel();
            this.btnReview = new Nove.Controls.NoveButton();
            this.btnLow = new Nove.Controls.NoveButton();
            this.chartPanel = new Nove.Controls.SalesChartPanel();
            ((System.ComponentModel.ISupportInitialize)(this.gridBrands)).BeginInit();
            this.pnlAlerts.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardRevenue
            // 
            this.cardRevenue.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            this.cardRevenue.Caption = "Total revenue";
            this.cardRevenue.Location = new System.Drawing.Point(20, 17);
            this.cardRevenue.Name = "cardRevenue";
            this.cardRevenue.Size = new System.Drawing.Size(183, 58);
            this.cardRevenue.TabIndex = 0;
            // 
            // cardCommission
            // 
            this.cardCommission.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(79)))));
            this.cardCommission.Caption = "Commission earned";
            this.cardCommission.Location = new System.Drawing.Point(218, 17);
            this.cardCommission.Name = "cardCommission";
            this.cardCommission.Size = new System.Drawing.Size(183, 58);
            this.cardCommission.TabIndex = 1;
            // 
            // cardOrders
            // 
            this.cardOrders.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            this.cardOrders.Caption = "Total orders";
            this.cardOrders.Location = new System.Drawing.Point(416, 17);
            this.cardOrders.Name = "cardOrders";
            this.cardOrders.Size = new System.Drawing.Size(183, 58);
            this.cardOrders.TabIndex = 2;
            // 
            // cardPending
            // 
            this.cardPending.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(125)))), ((int)(((byte)(10)))));
            this.cardPending.Caption = "Pending brands";
            this.cardPending.Location = new System.Drawing.Point(614, 17);
            this.cardPending.Name = "cardPending";
            this.cardPending.Size = new System.Drawing.Size(183, 58);
            this.cardPending.TabIndex = 3;
            // 
            // lblBrandHead
            // 
            this.lblBrandHead.AutoEllipsis = true;
            this.lblBrandHead.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandHead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblBrandHead.Location = new System.Drawing.Point(20, 92);
            this.lblBrandHead.Name = "lblBrandHead";
            this.lblBrandHead.Size = new System.Drawing.Size(400, 18);
            this.lblBrandHead.TabIndex = 4;
            this.lblBrandHead.Text = "Revenue & Commission by Brand (BDT)";
            this.lblBrandHead.UseMnemonic = false;
            // 
            // lblAlertHead
            // 
            this.lblAlertHead.AutoEllipsis = true;
            this.lblAlertHead.BackColor = System.Drawing.Color.Transparent;
            this.lblAlertHead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlertHead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAlertHead.Location = new System.Drawing.Point(520, 92);
            this.lblAlertHead.Name = "lblAlertHead";
            this.lblAlertHead.Size = new System.Drawing.Size(300, 18);
            this.lblAlertHead.TabIndex = 5;
            this.lblAlertHead.Text = "Alerts";
            // 
            // gridBrands
            // 
            this.gridBrands.AllowUserToAddRows = false;
            this.gridBrands.AllowUserToDeleteRows = false;
            this.gridBrands.AllowUserToResizeRows = false;
            this.gridBrands.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridBrands.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.gridBrands.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridBrands.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridBrands.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.gridBrands.ColumnHeadersHeight = 26;
            this.gridBrands.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(226)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridBrands.DefaultCellStyle = dataGridViewCellStyle6;
            this.gridBrands.EnableHeadersVisualStyles = false;
            this.gridBrands.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gridBrands.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(207)))), ((int)(((byte)(189)))));
            this.gridBrands.Location = new System.Drawing.Point(20, 117);
            this.gridBrands.MultiSelect = false;
            this.gridBrands.Name = "gridBrands";
            this.gridBrands.ReadOnly = true;
            this.gridBrands.RowHeadersVisible = false;
            this.gridBrands.RowHeadersWidth = 51;
            this.gridBrands.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridBrands.Size = new System.Drawing.Size(485, 192);
            this.gridBrands.TabIndex = 6;
            // 
            // pnlAlerts
            // 
            this.pnlAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.pnlAlerts.Controls.Add(this.btnReview);
            this.pnlAlerts.Controls.Add(this.btnLow);
            this.pnlAlerts.Location = new System.Drawing.Point(520, 117);
            this.pnlAlerts.Name = "pnlAlerts";
            this.pnlAlerts.Size = new System.Drawing.Size(280, 192);
            this.pnlAlerts.TabIndex = 7;
            // 
            // btnReview
            // 
            this.btnReview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReview.Location = new System.Drawing.Point(0, 8);
            this.btnReview.Name = "btnReview";
            this.btnReview.Size = new System.Drawing.Size(120, 28);
            this.btnReview.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnReview.TabIndex = 0;
            this.btnReview.Text = "Review Brands";
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            // 
            // btnLow
            // 
            this.btnLow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLow.Location = new System.Drawing.Point(140, 8);
            this.btnLow.Name = "btnLow";
            this.btnLow.Size = new System.Drawing.Size(140, 28);
            this.btnLow.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnLow.TabIndex = 1;
            this.btnLow.Text = "Low-Rated Brands";
            this.btnLow.Click += new System.EventHandler(this.btnLow_Click);
            // 
            // chartPanel
            // 
            this.chartPanel.BackColor = System.Drawing.Color.White;
            this.chartPanel.Location = new System.Drawing.Point(20, 322);
            this.chartPanel.Name = "chartPanel";
            this.chartPanel.ShowCommission = true;
            this.chartPanel.Size = new System.Drawing.Size(780, 188);
            this.chartPanel.TabIndex = 8;
            // 
            // DashboardPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Controls.Add(this.cardRevenue);
            this.Controls.Add(this.cardCommission);
            this.Controls.Add(this.cardOrders);
            this.Controls.Add(this.cardPending);
            this.Controls.Add(this.lblBrandHead);
            this.Controls.Add(this.lblAlertHead);
            this.Controls.Add(this.gridBrands);
            this.Controls.Add(this.pnlAlerts);
            this.Controls.Add(this.chartPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "DashboardPage";
            this.Size = new System.Drawing.Size(1417, 620);
            ((System.ComponentModel.ISupportInitialize)(this.gridBrands)).EndInit();
            this.pnlAlerts.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Nove.Controls.KpiCard cardRevenue;
        private Nove.Controls.KpiCard cardCommission;
        private Nove.Controls.KpiCard cardOrders;
        private Nove.Controls.KpiCard cardPending;
        private System.Windows.Forms.Label lblBrandHead;
        private System.Windows.Forms.Label lblAlertHead;
        private Nove.Controls.NoveGrid gridBrands;
        private System.Windows.Forms.Panel pnlAlerts;
        private Nove.Controls.SalesChartPanel chartPanel;
        private Nove.Controls.NoveButton btnReview;
        private Nove.Controls.NoveButton btnLow;
    }
}
