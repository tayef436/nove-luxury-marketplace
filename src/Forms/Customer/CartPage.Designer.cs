namespace Nove.Forms.CustomerArea
{
    partial class CartPage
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
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblProblem = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.btnUpdate = new Nove.Controls.NoveButton();
            this.btnClear = new Nove.Controls.NoveButton();
            this.btnContinue = new Nove.Controls.NoveButton();
            this.pnlSummary = new Nove.Helpers.BorderPanel();
            this.lblOrderSummary = new System.Windows.Forms.Label();
            this.lblItems = new System.Windows.Forms.Label();
            this.lblDelivery = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCheckout = new Nove.Controls.NoveButton();
            this.pnlSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.grid.Location = new System.Drawing.Point(20, 13);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(720, 250);
            this.grid.TabIndex = 1;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            this.grid.ButtonClicked += new System.Action<int, string>(this.grid_ButtonClicked);
            // 
            // lblEmpty
            // 
            this.lblEmpty.AutoSize = false;
            this.lblEmpty.AutoEllipsis = true;
            this.lblEmpty.Location = new System.Drawing.Point(40, 60);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(600, 18);
            this.lblEmpty.TabIndex = 0;
            this.lblEmpty.Text = "Your cart is empty. Browse the collection and add something you love.";
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblEmpty.BackColor = System.Drawing.Color.Transparent;
            this.lblEmpty.Visible = false;
            // 
            // lblProblem
            // 
            this.lblProblem.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblProblem.Location = new System.Drawing.Point(20, 275);
            this.lblProblem.Name = "lblProblem";
            this.lblProblem.Size = new System.Drawing.Size(720, 40);
            this.lblProblem.TabIndex = 2;
            this.lblProblem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(236)))), ((int)(((byte)(235)))));
            this.lblProblem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblProblem.Padding = new System.Windows.Forms.Padding(10, 0, 8, 0);
            this.lblProblem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProblem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProblem.Visible = false;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = false;
            this.lblQuantity.AutoEllipsis = true;
            this.lblQuantity.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblQuantity.Location = new System.Drawing.Point(20, 331);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(70, 18);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblQuantity.BackColor = System.Drawing.Color.Transparent;
            // 
            // numQty
            // 
            this.numQty.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.numQty.Location = new System.Drawing.Point(90, 328);
            this.numQty.Name = "numQty";
            this.numQty.Width = 60;
            this.numQty.TabIndex = 4;
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnUpdate.Location = new System.Drawing.Point(160, 326);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(130, 28);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update Quantity";
            this.btnUpdate.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnClear
            // 
            this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnClear.Location = new System.Drawing.Point(300, 326);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 28);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear Cart";
            this.btnClear.Style = Nove.Controls.ButtonStyle.Danger;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnContinue
            // 
            this.btnContinue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnContinue.Location = new System.Drawing.Point(410, 326);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(150, 28);
            this.btnContinue.TabIndex = 7;
            this.btnContinue.Text = "\u25C0 Continue Shopping";
            this.btnContinue.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // pnlSummary
            // 
            this.pnlSummary.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.pnlSummary.Location = new System.Drawing.Point(750, 13);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(230, 200);
            this.pnlSummary.TabIndex = 8;
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.lblOrderSummary);
            this.pnlSummary.Controls.Add(this.lblItems);
            this.pnlSummary.Controls.Add(this.lblDelivery);
            this.pnlSummary.Controls.Add(this.lblTotal);
            this.pnlSummary.Controls.Add(this.btnCheckout);
            // 
            // lblOrderSummary
            // 
            this.lblOrderSummary.AutoSize = false;
            this.lblOrderSummary.AutoEllipsis = true;
            this.lblOrderSummary.Location = new System.Drawing.Point(12, 8);
            this.lblOrderSummary.Name = "lblOrderSummary";
            this.lblOrderSummary.Size = new System.Drawing.Size(210, 25);
            this.lblOrderSummary.TabIndex = 0;
            this.lblOrderSummary.Text = "Order Summary";
            this.lblOrderSummary.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblOrderSummary.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblItems
            // 
            this.lblItems.AutoSize = false;
            this.lblItems.AutoEllipsis = true;
            this.lblItems.Location = new System.Drawing.Point(12, 50);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(210, 18);
            this.lblItems.TabIndex = 1;
            this.lblItems.Text = "Items: 0";
            this.lblItems.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblItems.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblDelivery
            // 
            this.lblDelivery.AutoSize = false;
            this.lblDelivery.AutoEllipsis = true;
            this.lblDelivery.Location = new System.Drawing.Point(12, 74);
            this.lblDelivery.Name = "lblDelivery";
            this.lblDelivery.Size = new System.Drawing.Size(210, 18);
            this.lblDelivery.TabIndex = 2;
            this.lblDelivery.Text = "Delivery: Free";
            this.lblDelivery.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDelivery.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblDelivery.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = false;
            this.lblTotal.AutoEllipsis = true;
            this.lblTotal.Location = new System.Drawing.Point(12, 110);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(210, 25);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "Total: BDT 0";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            // 
            // btnCheckout
            // 
            this.btnCheckout.Location = new System.Drawing.Point(12, 152);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(206, 32);
            this.btnCheckout.TabIndex = 4;
            this.btnCheckout.Text = "Proceed to Checkout \u25B6";
            this.btnCheckout.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // CartPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblProblem);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.numQty);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnContinue);
            this.Controls.Add(this.pnlSummary);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "CartPage";
            this.Size = new System.Drawing.Size(1000, 490);
            this.pnlSummary.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQty;
        private Nove.Controls.NoveButton btnUpdate;
        private Nove.Controls.NoveButton btnClear;
        private Nove.Controls.NoveButton btnContinue;
        private Nove.Helpers.BorderPanel pnlSummary;
        private System.Windows.Forms.Label lblOrderSummary;
        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.Label lblDelivery;
        private System.Windows.Forms.Label lblTotal;
        private Nove.Controls.NoveButton btnCheckout;
    }
}
