namespace Nove.Forms.SuperAdminArea
{
    partial class ManageCategoriesPage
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
            this.lblSearchCategory = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.grid = new Nove.Controls.NoveGrid();
            this.lblCount = new System.Windows.Forms.Label();
            this.pnlEdit = new Nove.Helpers.BorderPanel();
            this.lblAddOrEdit = new System.Windows.Forms.Label();
            this.lblCategoryName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnAdd = new Nove.Controls.NoveButton();
            this.btnRename = new Nove.Controls.NoveButton();
            this.btnDelete = new Nove.Controls.NoveButton();
            this.lblACategoryThat = new System.Windows.Forms.Label();
            this.pnlEdit.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSearchCategory
            // 
            this.lblSearchCategory.AutoSize = false;
            this.lblSearchCategory.AutoEllipsis = true;
            this.lblSearchCategory.Location = new System.Drawing.Point(20, 14);
            this.lblSearchCategory.Name = "lblSearchCategory";
            this.lblSearchCategory.Size = new System.Drawing.Size(300, 18);
            this.lblSearchCategory.TabIndex = 0;
            this.lblSearchCategory.Text = "Search category";
            this.lblSearchCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblSearchCategory.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(20, 31);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 28);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.MaxLength = 60;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // grid
            // 
            this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.grid.Location = new System.Drawing.Point(20, 78);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(440, 380);
            this.grid.TabIndex = 2;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = false;
            this.lblCount.AutoEllipsis = true;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCount.Location = new System.Drawing.Point(20, 464);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(300, 18);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            // 
            // pnlEdit
            // 
            this.pnlEdit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.pnlEdit.Location = new System.Drawing.Point(490, 78);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(310, 220);
            this.pnlEdit.TabIndex = 4;
            this.pnlEdit.BackColor = System.Drawing.Color.White;
            this.pnlEdit.Controls.Add(this.lblAddOrEdit);
            this.pnlEdit.Controls.Add(this.lblCategoryName);
            this.pnlEdit.Controls.Add(this.txtName);
            this.pnlEdit.Controls.Add(this.btnAdd);
            this.pnlEdit.Controls.Add(this.btnRename);
            this.pnlEdit.Controls.Add(this.btnDelete);
            this.pnlEdit.Controls.Add(this.lblACategoryThat);
            // 
            // lblAddOrEdit
            // 
            this.lblAddOrEdit.AutoSize = false;
            this.lblAddOrEdit.AutoEllipsis = true;
            this.lblAddOrEdit.Location = new System.Drawing.Point(15, 12);
            this.lblAddOrEdit.Name = "lblAddOrEdit";
            this.lblAddOrEdit.Size = new System.Drawing.Size(280, 25);
            this.lblAddOrEdit.TabIndex = 0;
            this.lblAddOrEdit.Text = "Add or edit a category";
            this.lblAddOrEdit.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddOrEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblAddOrEdit.BackColor = System.Drawing.Color.Transparent;
            // 
            // lblCategoryName
            // 
            this.lblCategoryName.AutoSize = false;
            this.lblCategoryName.AutoEllipsis = true;
            this.lblCategoryName.Location = new System.Drawing.Point(15, 48);
            this.lblCategoryName.Name = "lblCategoryName";
            this.lblCategoryName.Size = new System.Drawing.Size(280, 18);
            this.lblCategoryName.TabIndex = 1;
            this.lblCategoryName.Text = "Category name";
            this.lblCategoryName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoryName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblCategoryName.BackColor = System.Drawing.Color.Transparent;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(15, 66);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(280, 28);
            this.txtName.TabIndex = 2;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.BackColor = System.Drawing.Color.White;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.MaxLength = 60;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(15, 108);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 28);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add New";
            this.btnAdd.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRename
            // 
            this.btnRename.Location = new System.Drawing.Point(155, 108);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(140, 28);
            this.btnRename.TabIndex = 4;
            this.btnRename.Text = "Rename Selected";
            this.btnRename.Style = Nove.Controls.ButtonStyle.Black;
            this.btnRename.Click += new System.EventHandler(this.btnRename_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(15, 146);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(140, 28);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete Selected";
            this.btnDelete.Style = Nove.Controls.ButtonStyle.Danger;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // lblACategoryThat
            // 
            this.lblACategoryThat.AutoSize = false;
            this.lblACategoryThat.AutoEllipsis = true;
            this.lblACategoryThat.Location = new System.Drawing.Point(15, 184);
            this.lblACategoryThat.Name = "lblACategoryThat";
            this.lblACategoryThat.Size = new System.Drawing.Size(285, 18);
            this.lblACategoryThat.TabIndex = 6;
            this.lblACategoryThat.Text = "A category that still has products cannot be deleted.";
            this.lblACategoryThat.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblACategoryThat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblACategoryThat.BackColor = System.Drawing.Color.Transparent;
            // 
            // ManageCategoriesPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.lblSearchCategory);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.pnlEdit);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ManageCategoriesPage";
            this.Size = new System.Drawing.Size(820, 524);
            this.pnlEdit.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblSearchCategory;
        private System.Windows.Forms.TextBox txtSearch;
        private Nove.Controls.NoveGrid grid;
        private System.Windows.Forms.Label lblCount;
        private Nove.Helpers.BorderPanel pnlEdit;
        private System.Windows.Forms.Label lblAddOrEdit;
        private System.Windows.Forms.Label lblCategoryName;
        private System.Windows.Forms.TextBox txtName;
        private Nove.Controls.NoveButton btnAdd;
        private Nove.Controls.NoveButton btnRename;
        private Nove.Controls.NoveButton btnDelete;
        private System.Windows.Forms.Label lblACategoryThat;
    }
}
