namespace Nove.Forms.CustomerArea
{
    partial class OrderHistoryPage
    {
        /// <summary>Layout of this page. Visual Studio's designer reads and rewrites this method.</summary>
        private void InitializeComponent()
        {
            this.lblEmpty = new System.Windows.Forms.Label();
            this.grid = new Nove.Controls.NoveGrid();
            this.btnReview = new Nove.Controls.NoveButton();
            this.btnInvoice = new Nove.Controls.NoveButton();
            this.lblYouCanReview = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEmpty
            // 
            this.lblEmpty.Location = new System.Drawing.Point(40, 60);
            this.lblEmpty.BackColor = System.Drawing.Color.Transparent;
            this.lblEmpty.ForeColor = Nove.Helpers.Theme.Muted;
            this.lblEmpty.Text = "You have not placed any orders yet.";
            this.lblEmpty.Visible = false;
            this.lblEmpty.AutoEllipsis = true;
            this.lblEmpty.Font = Nove.Helpers.Theme.Body;
            this.lblEmpty.Size = new System.Drawing.Size(500, 18);
            this.lblEmpty.Name = "lblEmpty";
            // 
            // grid
            // 
            this.grid.Location = new System.Drawing.Point(20, 13);
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grid.Size = new System.Drawing.Size(960, 390);
            this.grid.Name = "grid";
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // btnReview
            // 
            this.btnReview.Location = new System.Drawing.Point(20, 418);
            this.btnReview.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnReview.Text = "Write Review";
            this.btnReview.Size = new System.Drawing.Size(130, 28);
            this.btnReview.Name = "btnReview";
            this.btnReview.Click += new System.EventHandler(this.btnReview_Click);
            // 
            // btnInvoice
            // 
            this.btnInvoice.Location = new System.Drawing.Point(160, 418);
            this.btnInvoice.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnInvoice.Text = "View Invoice";
            this.btnInvoice.Style = Nove.Controls.ButtonStyle.Black;
            this.btnInvoice.Size = new System.Drawing.Size(130, 28);
            this.btnInvoice.Name = "btnInvoice";
            this.btnInvoice.Click += new System.EventHandler(this.btnInvoice_Click);
            // 
            // lblYouCanReview
            // 
            this.lblYouCanReview.Location = new System.Drawing.Point(300, 424);
            this.lblYouCanReview.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblYouCanReview.BackColor = System.Drawing.Color.Transparent;
            this.lblYouCanReview.ForeColor = Nove.Helpers.Theme.Muted;
            this.lblYouCanReview.Text = "You can review an item once it has been Delivered.";
            this.lblYouCanReview.AutoEllipsis = true;
            this.lblYouCanReview.Font = Nove.Helpers.Theme.Small;
            this.lblYouCanReview.Size = new System.Drawing.Size(400, 18);
            this.lblYouCanReview.Name = "lblYouCanReview";
            // 
            // OrderHistoryPage
            // 
            this.Controls.Add(this.lblEmpty);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.btnReview);
            this.Controls.Add(this.btnInvoice);
            this.Controls.Add(this.lblYouCanReview);
            this.BackColor = Nove.Helpers.Theme.Page;
            this.Font = Nove.Helpers.Theme.Body;
            this.Name = "OrderHistoryPage";
            this.Size = new System.Drawing.Size(1000, 490);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblEmpty;
        private Nove.Controls.NoveGrid grid;
        private Nove.Controls.NoveButton btnReview;
        private Nove.Controls.NoveButton btnInvoice;
        private System.Windows.Forms.Label lblYouCanReview;
    }
}