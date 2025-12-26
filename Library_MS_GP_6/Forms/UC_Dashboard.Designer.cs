namespace Library_MS_GP_6.Forms
{
    partial class UC_Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.panelStats = new System.Windows.Forms.FlowLayoutPanel();
            this.cardBooks = new System.Windows.Forms.Panel();
            this.lblTotalBooks = new System.Windows.Forms.Label();
            this.lblBooksTitle = new System.Windows.Forms.Label();
            this.cardMembers = new System.Windows.Forms.Panel();
            this.lblTotalMembers = new System.Windows.Forms.Label();
            this.lblMembersTitle = new System.Windows.Forms.Label();
            this.cardBorrows = new System.Windows.Forms.Panel();
            this.lblActiveBorrows = new System.Windows.Forms.Label();
            this.lblBorrowsTitle = new System.Windows.Forms.Label();
            this.cardOverdue = new System.Windows.Forms.Panel();
            this.lblOverdue = new System.Windows.Forms.Label();
            this.lblOverdueTitle = new System.Windows.Forms.Label();
            this.panelStats.SuspendLayout();
            this.cardBooks.SuspendLayout();
            this.cardMembers.SuspendLayout();
            this.cardBorrows.SuspendLayout();
            this.cardOverdue.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelStats
            // 
            this.panelStats.Controls.Add(this.cardBooks);
            this.panelStats.Controls.Add(this.cardMembers);
            this.panelStats.Controls.Add(this.cardBorrows);
            this.panelStats.Controls.Add(this.cardOverdue);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 0);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(10);
            this.panelStats.Size = new System.Drawing.Size(940, 150);
            this.panelStats.TabIndex = 0;
            // 
            // cardBooks
            // 
            this.cardBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.cardBooks.Controls.Add(this.lblTotalBooks);
            this.cardBooks.Controls.Add(this.lblBooksTitle);
            this.cardBooks.Location = new System.Drawing.Point(13, 13);
            this.cardBooks.Margin = new System.Windows.Forms.Padding(3, 3, 15, 3);
            this.cardBooks.Name = "cardBooks";
            this.cardBooks.Size = new System.Drawing.Size(200, 120);
            this.cardBooks.TabIndex = 0;
            // 
            // lblTotalBooks
            // 
            this.lblTotalBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalBooks.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblTotalBooks.ForeColor = System.Drawing.Color.White;
            this.lblTotalBooks.Location = new System.Drawing.Point(0, 35);
            this.lblTotalBooks.Name = "lblTotalBooks";
            this.lblTotalBooks.Size = new System.Drawing.Size(200, 85);
            this.lblTotalBooks.TabIndex = 1;
            this.lblTotalBooks.Text = "0";
            this.lblTotalBooks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBooksTitle
            // 
            this.lblBooksTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBooksTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblBooksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(210)))), ((int)(((byte)(254)))));
            this.lblBooksTitle.Location = new System.Drawing.Point(0, 0);
            this.lblBooksTitle.Name = "lblBooksTitle";
            this.lblBooksTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblBooksTitle.Size = new System.Drawing.Size(200, 35);
            this.lblBooksTitle.TabIndex = 0;
            this.lblBooksTitle.Text = "📚 Total Books";
            this.lblBooksTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardMembers
            // 
            this.cardMembers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.cardMembers.Controls.Add(this.lblTotalMembers);
            this.cardMembers.Controls.Add(this.lblMembersTitle);
            this.cardMembers.Location = new System.Drawing.Point(231, 13);
            this.cardMembers.Margin = new System.Windows.Forms.Padding(3, 3, 15, 3);
            this.cardMembers.Name = "cardMembers";
            this.cardMembers.Size = new System.Drawing.Size(200, 120);
            this.cardMembers.TabIndex = 1;
            // 
            // lblTotalMembers
            // 
            this.lblTotalMembers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalMembers.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblTotalMembers.ForeColor = System.Drawing.Color.White;
            this.lblTotalMembers.Location = new System.Drawing.Point(0, 35);
            this.lblTotalMembers.Name = "lblTotalMembers";
            this.lblTotalMembers.Size = new System.Drawing.Size(200, 85);
            this.lblTotalMembers.TabIndex = 1;
            this.lblTotalMembers.Text = "0";
            this.lblTotalMembers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMembersTitle
            // 
            this.lblMembersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMembersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblMembersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(243)))), ((int)(((byte)(208)))));
            this.lblMembersTitle.Location = new System.Drawing.Point(0, 0);
            this.lblMembersTitle.Name = "lblMembersTitle";
            this.lblMembersTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblMembersTitle.Size = new System.Drawing.Size(200, 35);
            this.lblMembersTitle.TabIndex = 0;
            this.lblMembersTitle.Text = "👥 Total Members";
            this.lblMembersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardBorrows
            // 
            this.cardBorrows.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.cardBorrows.Controls.Add(this.lblActiveBorrows);
            this.cardBorrows.Controls.Add(this.lblBorrowsTitle);
            this.cardBorrows.Location = new System.Drawing.Point(449, 13);
            this.cardBorrows.Margin = new System.Windows.Forms.Padding(3, 3, 15, 3);
            this.cardBorrows.Name = "cardBorrows";
            this.cardBorrows.Size = new System.Drawing.Size(200, 120);
            this.cardBorrows.TabIndex = 2;
            // 
            // lblActiveBorrows
            // 
            this.lblActiveBorrows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveBorrows.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblActiveBorrows.ForeColor = System.Drawing.Color.White;
            this.lblActiveBorrows.Location = new System.Drawing.Point(0, 35);
            this.lblActiveBorrows.Name = "lblActiveBorrows";
            this.lblActiveBorrows.Size = new System.Drawing.Size(200, 85);
            this.lblActiveBorrows.TabIndex = 1;
            this.lblActiveBorrows.Text = "0";
            this.lblActiveBorrows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBorrowsTitle
            // 
            this.lblBorrowsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBorrowsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblBorrowsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lblBorrowsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblBorrowsTitle.Name = "lblBorrowsTitle";
            this.lblBorrowsTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblBorrowsTitle.Size = new System.Drawing.Size(200, 35);
            this.lblBorrowsTitle.TabIndex = 0;
            this.lblBorrowsTitle.Text = "📖 Active Borrows";
            this.lblBorrowsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cardOverdue
            // 
            this.cardOverdue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.cardOverdue.Controls.Add(this.lblOverdue);
            this.cardOverdue.Controls.Add(this.lblOverdueTitle);
            this.cardOverdue.Location = new System.Drawing.Point(667, 13);
            this.cardOverdue.Margin = new System.Windows.Forms.Padding(3, 3, 15, 3);
            this.cardOverdue.Name = "cardOverdue";
            this.cardOverdue.Size = new System.Drawing.Size(200, 120);
            this.cardOverdue.TabIndex = 3;
            // 
            // lblOverdue
            // 
            this.lblOverdue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOverdue.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblOverdue.ForeColor = System.Drawing.Color.White;
            this.lblOverdue.Location = new System.Drawing.Point(0, 35);
            this.lblOverdue.Name = "lblOverdue";
            this.lblOverdue.Size = new System.Drawing.Size(200, 85);
            this.lblOverdue.TabIndex = 1;
            this.lblOverdue.Text = "0";
            this.lblOverdue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOverdueTitle
            // 
            this.lblOverdueTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOverdueTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblOverdueTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.lblOverdueTitle.Location = new System.Drawing.Point(0, 0);
            this.lblOverdueTitle.Name = "lblOverdueTitle";
            this.lblOverdueTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblOverdueTitle.Size = new System.Drawing.Size(200, 35);
            this.lblOverdueTitle.TabIndex = 0;
            this.lblOverdueTitle.Text = "⚠️ Overdue";
            this.lblOverdueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UC_Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.panelStats);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UC_Dashboard";
            this.Size = new System.Drawing.Size(940, 590);
            this.panelStats.ResumeLayout(false);
            this.cardBooks.ResumeLayout(false);
            this.cardMembers.ResumeLayout(false);
            this.cardBorrows.ResumeLayout(false);
            this.cardOverdue.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panelStats;
        private System.Windows.Forms.Panel cardBooks;
        private System.Windows.Forms.Label lblTotalBooks;
        private System.Windows.Forms.Label lblBooksTitle;
        private System.Windows.Forms.Panel cardMembers;
        private System.Windows.Forms.Label lblTotalMembers;
        private System.Windows.Forms.Label lblMembersTitle;
        private System.Windows.Forms.Panel cardBorrows;
        private System.Windows.Forms.Label lblActiveBorrows;
        private System.Windows.Forms.Label lblBorrowsTitle;
        private System.Windows.Forms.Panel cardOverdue;
        private System.Windows.Forms.Label lblOverdue;
        private System.Windows.Forms.Label lblOverdueTitle;
    }
}
