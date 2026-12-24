namespace Nove.Forms.Dialogs
{
    partial class ReviewDialog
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

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.lblWriteAReview = new System.Windows.Forms.Label();
            this.lblProduct = new System.Windows.Forms.Label();
            this.lblYourRating = new System.Windows.Forms.Label();
            this.stars = new Nove.Controls.StarRating();
            this.lblError = new System.Windows.Forms.Label();
            this.lblYourCommentOptional = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnSubmit = new Nove.Controls.NoveButton();
            this.btnCancel = new Nove.Controls.NoveButton();
            this.SuspendLayout();
            // 
            // lblWriteAReview
            // 
            this.lblWriteAReview.AutoEllipsis = true;
            this.lblWriteAReview.BackColor = System.Drawing.Color.Transparent;
            this.lblWriteAReview.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWriteAReview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblWriteAReview.Location = new System.Drawing.Point(20, 14);
            this.lblWriteAReview.Name = "lblWriteAReview";
            this.lblWriteAReview.Size = new System.Drawing.Size(400, 25);
            this.lblWriteAReview.TabIndex = 0;
            this.lblWriteAReview.Text = "Write a Review";
            // 
            // lblProduct
            // 
            this.lblProduct.AutoEllipsis = true;
            this.lblProduct.BackColor = System.Drawing.Color.Transparent;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblProduct.Location = new System.Drawing.Point(20, 44);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(400, 18);
            this.lblProduct.TabIndex = 1;
            // 
            // lblYourRating
            // 
            this.lblYourRating.AutoEllipsis = true;
            this.lblYourRating.BackColor = System.Drawing.Color.Transparent;
            this.lblYourRating.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYourRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblYourRating.Location = new System.Drawing.Point(20, 76);
            this.lblYourRating.Name = "lblYourRating";
            this.lblYourRating.Size = new System.Drawing.Size(200, 18);
            this.lblYourRating.TabIndex = 2;
            this.lblYourRating.Text = "Your rating";
            // 
            // stars
            // 
            this.stars.Cursor = System.Windows.Forms.Cursors.Hand;
            this.stars.Location = new System.Drawing.Point(20, 94);
            this.stars.Name = "stars";
            this.stars.Size = new System.Drawing.Size(190, 34);
            this.stars.TabIndex = 3;
            // 
            // lblError
            // 
            this.lblError.AutoEllipsis = true;
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.lblError.Location = new System.Drawing.Point(20, 130);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(400, 18);
            this.lblError.TabIndex = 4;
            this.lblError.Visible = false;
            // 
            // lblYourCommentOptional
            // 
            this.lblYourCommentOptional.AutoEllipsis = true;
            this.lblYourCommentOptional.BackColor = System.Drawing.Color.Transparent;
            this.lblYourCommentOptional.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYourCommentOptional.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblYourCommentOptional.Location = new System.Drawing.Point(20, 152);
            this.lblYourCommentOptional.Name = "lblYourCommentOptional";
            this.lblYourCommentOptional.Size = new System.Drawing.Size(300, 18);
            this.lblYourCommentOptional.TabIndex = 5;
            this.lblYourCommentOptional.Text = "Your comment (optional)";
            // 
            // txtComment
            // 
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComment.Location = new System.Drawing.Point(20, 170);
            this.txtComment.MaxLength = 500;
            this.txtComment.Multiline = true;
            this.txtComment.Name = "txtComment";
            this.txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComment.Size = new System.Drawing.Size(400, 80);
            this.txtComment.TabIndex = 6;
            // 
            // lblCount
            // 
            this.lblCount.AutoEllipsis = true;
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCount.Location = new System.Drawing.Point(350, 252);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(70, 18);
            this.lblCount.TabIndex = 7;
            this.lblCount.Text = "0 / 500";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.Location = new System.Drawing.Point(20, 282);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(150, 32);
            this.btnSubmit.Style = Nove.Controls.ButtonStyle.Gold;
            this.btnSubmit.TabIndex = 8;
            this.btnSubmit.Text = "Submit Review";
            this.btnSubmit.Click += new System.EventHandler(this.Submit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(180, 282);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.Style = Nove.Controls.ButtonStyle.Outline;
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ReviewDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(440, 330);
            this.Controls.Add(this.lblWriteAReview);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.lblYourRating);
            this.Controls.Add(this.stars);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblYourCommentOptional);
            this.Controls.Add(this.txtComment);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReviewDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Write a Review";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWriteAReview;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.Label lblYourRating;
        private Nove.Controls.StarRating stars;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblYourCommentOptional;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Label lblCount;
        private Nove.Controls.NoveButton btnSubmit;
        private Nove.Controls.NoveButton btnCancel;
    }
}
