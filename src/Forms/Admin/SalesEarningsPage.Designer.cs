namespace Nove.Forms.AdminArea
{
    partial class SalesEarningsPage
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
            this.btnGenerate = new Nove.Controls.NoveButton();
            this.btnExport = new Nove.Controls.NoveButton();
            this.grid = new Nove.Controls.NoveGrid();
            this.cardGross = new Nove.Controls.KpiCard();
            this.cardCommission = new Nove.Controls.KpiCard();
            this.cardNet = new Nove.Controls.KpiCard();
            this.SuspendLayout();
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = false;
            this.lblFrom.AutoEllipsis = true;
            this.lblFrom.Location = new System.Drawing.Point(15, 14);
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
            this.dtFrom.Location = new System.Drawing.Point(15, 31);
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
            this.lblTo.Location = new System.Drawing.Point(155, 14);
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
            this.dtTo.Location = new System.Drawing.Point(155, 31);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(130, 23);
            this.dtTo.TabIndex = 3;
            this.dtTo.CustomFormat = "dd MMM yyyy";
            this.dtTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(295, 30);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(120, 28);
            this.btnGenerate.TabIndex = 4;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(423, 30);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 28);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Export CSV";
            this.btnExport.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Location = new System.Drawing.Point(15, 78);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(790, 340);
            this.grid.TabIndex = 6;
            // 
            // cardGross
            // 
            this.cardGross.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cardGross.Location = new System.Drawing.Point(15, 454);
            this.cardGross.Name = "cardGross";
            this.cardGross.Size = new System.Drawing.Size(253, 58);
            this.cardGross.TabIndex = 7;
            this.cardGross.Caption = "Gross sales";
            this.cardGross.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            // 
            // cardCommission
            // 
            this.cardCommission.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cardCommission.Location = new System.Drawing.Point(283, 454);
            this.cardCommission.Name = "cardCommission";
            this.cardCommission.Size = new System.Drawing.Size(253, 58);
            this.cardCommission.TabIndex = 8;
            this.cardCommission.Caption = "Commission";
            this.cardCommission.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            // 
            // cardNet
            // 
            this.cardNet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.cardNet.Location = new System.Drawing.Point(551, 454);
            this.cardNet.Name = "cardNet";
            this.cardNet.Size = new System.Drawing.Size(253, 58);
            this.cardNet.TabIndex = 9;
            this.cardNet.Caption = "Net earnings";
            this.cardNet.Accent = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(79)))));
            // 
            // SalesEarningsPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.cardGross);
            this.Controls.Add(this.cardCommission);
            this.Controls.Add(this.cardNet);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "SalesEarningsPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtTo;
        private Nove.Controls.NoveButton btnGenerate;
        private Nove.Controls.NoveButton btnExport;
        private Nove.Controls.NoveGrid grid;
        private Nove.Controls.KpiCard cardGross;
        private Nove.Controls.KpiCard cardCommission;
        private Nove.Controls.KpiCard cardNet;
    }
}
