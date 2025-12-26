using System;
using System.Windows.Forms;
using Library_MS_GP_6.Data;

namespace Library_MS_GP_6.Forms
{
    public partial class UC_Dashboard : UserControl
    {
        private readonly BorrowRepository _borrowRepo = new BorrowRepository();

        public UC_Dashboard()
        {
            InitializeComponent();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                lblTotalBooks.Text = _borrowRepo.GetTotalBooks().ToString();
                lblTotalMembers.Text = _borrowRepo.GetTotalMembers().ToString();
                lblActiveBorrows.Text = _borrowRepo.GetActiveBorrowsCount().ToString();
                lblOverdue.Text = _borrowRepo.GetOverdueCount().ToString();
            }
            catch (Exception ex)
            {
                lblTotalBooks.Text = "0";
                lblTotalMembers.Text = "0";
                lblActiveBorrows.Text = "0";
                lblOverdue.Text = "0";
                MessageBox.Show($"Database connection error:\n{ex.Message}", "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
