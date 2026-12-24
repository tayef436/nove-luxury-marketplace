namespace Nove.Forms.AdminArea
{
    partial class AdminDashboardPage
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
            this.cardSales = new Nove.Controls.KpiCard();
            this.cardCommission = new Nove.Controls.KpiCard();
            this.cardEarnings = new Nove.Controls.KpiCard();
            this.cardLow = new Nove.Controls.KpiCard();
            this.lblRecent = new System.Windows.Forms.Label();
            this.lblAlerts = new System.Windows.Forms.Label();
            this.gridRecent = new Nove.Controls.NoveGrid();
            this.pnlAlerts = new System.Windows.Forms.Panel();
            this.chartPanel = new Nove.Controls.SalesChartPanel();
            this.SuspendLayout();
            // 
            // cardSales
            // 
            this.cardSales.Location = new System.Drawing.Point(20, 17);
            this.cardSales.Name = "cardSales";
            this.cardSales.Size = new System.Drawing.Size(183, 58);
            this.cardSales.TabIndex = 0;
            this.cardSales.Caption = "Total sales";
            this.cardSales.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            // 
            // cardCommission
            // 
            this.cardCommission.Location = new System.Drawing.Point(218, 17);
            this.cardCommission.Name = "cardCommission";
            this.cardCommission.Size = new System.Drawing.Size(183, 58);
            this.cardCommission.TabIndex = 1;
            this.cardCommission.Caption = "Platform commission";
            this.cardCommission.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            // 
            // cardEarnings
            // 
            this.cardEarnings.Location = new System.Drawing.Point(416, 17);
            this.cardEarnings.Name = "cardEarnings";
            this.cardEarnings.Size = new System.Drawing.Size(183, 58);
            this.cardEarnings.TabIndex = 2;
            this.cardEarnings.Caption = "Net earnings";
            this.cardEarnings.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(79)))));
            // 
            // cardLow
            // 
            this.cardLow.Location = new System.Drawing.Point(614, 17);
            this.cardLow.Name = "cardLow";
            this.cardLow.Size = new System.Drawing.Size(183, 58);
            this.cardLow.TabIndex = 3;
            this.cardLow.Caption = "Low-stock items";
            this.cardLow.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(125)))), ((int)(((byte)(10)))));
            // 
            // lblRecent
            // 
            this.lblRecent.AutoSize = false;
            this.lblRecent.AutoEllipsis = true;
            this.lblRecent.Location = new System.Drawing.Point(20, 92);
            this.lblRecent.Name = "lblRecent";
            this.lblRecent.Size = new System.Drawing.Size(300, 18);
            this.lblRecent.TabIndex = 4;
            this.lblRecent.Text = "Recent Sales";
            this.lblRecent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblRecent.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblAlerts
            // 
            this.lblAlerts.AutoSize = false;
            this.lblAlerts.AutoEllipsis = true;
            this.lblAlerts.Location = new System.Drawing.Point(570, 92);
            this.lblAlerts.Name = "lblAlerts";
            this.lblAlerts.Size = new System.Drawing.Size(220, 18);
            this.lblAlerts.TabIndex = 5;
            this.lblAlerts.Text = "Low-Stock Alerts";
            this.lblAlerts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAlerts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAlerts.BackColor = System.Drawing.Color.Transparent;
            // 
            // gridRecent
            // 
            this.gridRecent.Location = new System.Drawing.Point(20, 117);
            this.gridRecent.Name = "gridRecent";
            this.gridRecent.Size = new System.Drawing.Size(535, 192);
            this.gridRecent.TabIndex = 6;
            this.gridRecent.DoubleClick += new System.EventHandler(this.gridRecent_DoubleClick);
            // 
            // pnlAlerts
            // 
            this.pnlAlerts.Location = new System.Drawing.Point(570, 117);
            this.pnlAlerts.Name = "pnlAlerts";
            this.pnlAlerts.Size = new System.Drawing.Size(230, 192);
            this.pnlAlerts.TabIndex = 7;
            this.pnlAlerts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.pnlAlerts.AutoScroll = true;
            // 
            // chartPanel
            // 
            this.chartPanel.Location = new System.Drawing.Point(20, 322);
            this.chartPanel.Name = "chartPanel";
            this.chartPanel.Size = new System.Drawing.Size(780, 188);
            this.chartPanel.TabIndex = 8;
            this.chartPanel.ShowCommission = true;
            // 
            // AdminDashboardPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.cardSales);
            this.Controls.Add(this.cardCommission);
            this.Controls.Add(this.cardEarnings);
            this.Controls.Add(this.cardLow);
            this.Controls.Add(this.lblRecent);
            this.Controls.Add(this.lblAlerts);
            this.Controls.Add(this.gridRecent);
            this.Controls.Add(this.pnlAlerts);
            this.Controls.Add(this.chartPanel);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "AdminDashboardPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Controls.KpiCard cardSales;
        private Nove.Controls.KpiCard cardCommission;
        private Nove.Controls.KpiCard cardEarnings;
        private Nove.Controls.KpiCard cardLow;
        private System.Windows.Forms.Label lblRecent;
        private System.Windows.Forms.Label lblAlerts;
        private Nove.Controls.NoveGrid gridRecent;
        private System.Windows.Forms.Panel pnlAlerts;
        private Nove.Controls.SalesChartPanel chartPanel;
    }
}
