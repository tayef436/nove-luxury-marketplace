namespace Nove.Forms.CustomerArea
{
    partial class InvoicePage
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
            this.card = new Nove.Helpers.BorderPanel();
            this.lblNove = new System.Windows.Forms.Label();
            this.lblInvoiceNo = new System.Windows.Forms.Label();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.lblBilled = new System.Windows.Forms.Label();
            this.grid = new Nove.Controls.NoveGrid();
            this.btnPrint = new Nove.Controls.NoveButton();
            this.btnHome = new Nove.Controls.NoveButton();
            this.card.SuspendLayout();
            this.SuspendLayout();
            // 
            // card
            // 
            this.card.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.card.Location = new System.Drawing.Point(190, 8);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(620, 460);
            this.card.TabIndex = 0;
            this.card.BackColor = System.Drawing.Color.White;
            this.card.Controls.Add(this.lblNove);
            this.card.Controls.Add(this.lblInvoiceNo);
            this.card.Controls.Add(this.lblOrderNo);
            this.card.Controls.Add(this.lblBilled);
            this.card.Controls.Add(this.grid);
            this.card.Controls.Add(this.btnPrint);
            this.card.Controls.Add(this.btnHome);
            // 
            // lblNove
            // 
            this.lblNove.AutoSize = false;
            this.lblNove.AutoEllipsis = true;
            this.lblNove.Location = new System.Drawing.Point(20, 6);
            this.lblNove.Name = "lblNove";
            this.lblNove.Size = new System.Drawing.Size(250, 36);
            this.lblNove.TabIndex = 0;
            this.lblNove.Text = "Nove";
            this.lblNove.Font = new System.Drawing.Font("Georgia", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(162)))), ((int)(((byte)(75)))));
            this.lblNove.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoSize = false;
            this.lblInvoiceNo.AutoEllipsis = true;
            this.lblInvoiceNo.Location = new System.Drawing.Point(270, 12);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Size = new System.Drawing.Size(330, 18);
            this.lblInvoiceNo.TabIndex = 1;
            this.lblInvoiceNo.Text = "";
            this.lblInvoiceNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvoiceNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblInvoiceNo.BackColor = System.Drawing.Color.Transparent;
            this.lblInvoiceNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOrderNo
            // 
            this.lblOrderNo.AutoSize = false;
            this.lblOrderNo.AutoEllipsis = true;
            this.lblOrderNo.Location = new System.Drawing.Point(270, 34);
            this.lblOrderNo.Name = "lblOrderNo";
            this.lblOrderNo.Size = new System.Drawing.Size(330, 18);
            this.lblOrderNo.TabIndex = 2;
            this.lblOrderNo.Text = "";
            this.lblOrderNo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblOrderNo.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBilled
            // 
            this.lblBilled.Location = new System.Drawing.Point(20, 66);
            this.lblBilled.Name = "lblBilled";
            this.lblBilled.Size = new System.Drawing.Size(580, 42);
            this.lblBilled.TabIndex = 3;
            this.lblBilled.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBilled.BackColor = System.Drawing.Color.White;
            // 
            // grid
            // 
            this.grid.Location = new System.Drawing.Point(20, 116);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(580, 200);
            this.grid.TabIndex = 4;
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(20, 340);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(140, 28);
            this.btnPrint.TabIndex = 5;
            this.btnPrint.Text = "Print Invoice";
            this.btnPrint.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(170, 340);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(150, 28);
            this.btnHome.TabIndex = 6;
            this.btnHome.Text = "Back";
            this.btnHome.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // InvoicePage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.card);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "InvoicePage";
            this.Size = new System.Drawing.Size(1000, 490);
            this.card.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Helpers.BorderPanel card;
        private System.Windows.Forms.Label lblNove;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.Label lblBilled;
        private Nove.Controls.NoveGrid grid;
        private Nove.Controls.NoveButton btnPrint;
        private Nove.Controls.NoveButton btnHome;
    }
}
