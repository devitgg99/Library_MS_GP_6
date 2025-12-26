using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Library_MS_GP_6.Data;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Forms
{
    public partial class UC_Circulation : UserControl
    {
        private readonly MemberRepository _memberRepo = new MemberRepository();
        private readonly BookRepository _bookRepo = new BookRepository();
        private readonly BorrowRepository _borrowRepo = new BorrowRepository();

        private Member _selectedMember;
        private Book _selectedBook;
        private Borrow _selectedBorrow;

        private List<Member> _allMembers;
        private List<Book> _allBooks;
        private List<Borrow> _activeBorrows;

        public UC_Circulation()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            dtpBorrowDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(14);
            dtpReturnDate.Value = DateTime.Today;
            
            LoadMembers();
            LoadBooks();
            LoadActiveBorrows();
            LoadReturnMembers();
        }

        private void LoadMembers()
        {
            try
            {
                _allMembers = _memberRepo.GetAll();
                cmbMember.DataSource = null;
                cmbMember.Items.Clear();
                cmbMember.Items.Add("-- Select Member --");
                foreach (var m in _allMembers)
                {
                    cmbMember.Items.Add($"{m.FullName} ({m.Email})");
                }
                cmbMember.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBooks()
        {
            try
            {
                _allBooks = _bookRepo.GetAll();
                cmbBook.DataSource = null;
                cmbBook.Items.Clear();
                cmbBook.Items.Add("-- Select Book --");
                foreach (var b in _allBooks.Where(x => x.AvailableCopies > 0))
                {
                    cmbBook.Items.Add($"{b.Title} (Available: {b.AvailableCopies})");
                }
                cmbBook.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadReturnMembers()
        {
            try
            {
                _activeBorrows = _borrowRepo.GetActiveBorrows();
                cmbReturnMember.DataSource = null;
                cmbReturnMember.Items.Clear();
                cmbReturnMember.Items.Add("-- Select Active Borrow --");
                foreach (var b in _activeBorrows)
                {
                    string status = b.IsOverdue ? "⚠️ OVERDUE" : "✓";
                    cmbReturnMember.Items.Add($"{b.MemberName} - {b.BookTitle} [{status}]");
                }
                cmbReturnMember.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading active borrows: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActiveBorrows()
        {
            try
            {
                dgvActiveBorrows.DataSource = _borrowRepo.GetActiveBorrows();
                FormatBorrowsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading borrows: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatBorrowsGrid()
        {
            if (dgvActiveBorrows.Columns.Count > 0)
            {
                if (dgvActiveBorrows.Columns["BorrowId"] != null) dgvActiveBorrows.Columns["BorrowId"].Visible = false;
                if (dgvActiveBorrows.Columns["BookId"] != null) dgvActiveBorrows.Columns["BookId"].Visible = false;
                if (dgvActiveBorrows.Columns["MemberId"] != null) dgvActiveBorrows.Columns["MemberId"].Visible = false;
                if (dgvActiveBorrows.Columns["ReturnDate"] != null) dgvActiveBorrows.Columns["ReturnDate"].Visible = false;
                if (dgvActiveBorrows.Columns["IsOverdue"] != null) dgvActiveBorrows.Columns["IsOverdue"].Visible = false;
                if (dgvActiveBorrows.Columns["IsReturned"] != null) dgvActiveBorrows.Columns["IsReturned"].Visible = false;
                if (dgvActiveBorrows.Columns["BookBarcode"] != null) dgvActiveBorrows.Columns["BookBarcode"].Visible = false;
                
                if (dgvActiveBorrows.Columns["BookTitle"] != null) dgvActiveBorrows.Columns["BookTitle"].HeaderText = "Book Title";
                if (dgvActiveBorrows.Columns["MemberName"] != null) dgvActiveBorrows.Columns["MemberName"].HeaderText = "Member";
                if (dgvActiveBorrows.Columns["BorrowDate"] != null) dgvActiveBorrows.Columns["BorrowDate"].HeaderText = "Borrowed";
                if (dgvActiveBorrows.Columns["DueDate"] != null) dgvActiveBorrows.Columns["DueDate"].HeaderText = "Due Date";
                if (dgvActiveBorrows.Columns["Status"] != null) dgvActiveBorrows.Columns["Status"].HeaderText = "Status";
            }
        }

        #region Borrow Tab

        private void cmbMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMember.SelectedIndex <= 0)
            {
                _selectedMember = null;
                txtMemberInfo.Clear();
                txtMemberInfo.BackColor = Color.White;
                return;
            }

            int index = cmbMember.SelectedIndex - 1; // Adjust for "-- Select --" item
            if (index >= 0 && index < _allMembers.Count)
            {
                _selectedMember = _allMembers[index];
                txtMemberInfo.Text = _selectedMember.Email ?? "No email";
                txtMemberInfo.BackColor = Color.FromArgb(236, 253, 245);
            }
        }

        private void cmbBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBook.SelectedIndex <= 0)
            {
                _selectedBook = null;
                txtBookInfo.Clear();
                txtBookInfo.BackColor = Color.White;
                lblAvailability.Text = "";
                return;
            }

            // Get available books only
            var availableBooks = _allBooks.Where(x => x.AvailableCopies > 0).ToList();
            int index = cmbBook.SelectedIndex - 1;
            if (index >= 0 && index < availableBooks.Count)
            {
                _selectedBook = availableBooks[index];
                txtBookInfo.Text = $"Publisher: {_selectedBook.PublisherName ?? "N/A"}";
                lblAvailability.Text = $"Available: {_selectedBook.AvailableCopies} / {_selectedBook.TotalCopies}";
                
                txtBookInfo.BackColor = Color.FromArgb(236, 253, 245);
                lblAvailability.ForeColor = Color.FromArgb(16, 185, 129);
            }
        }

        private void btnConfirmBorrow_Click(object sender, EventArgs e)
        {
            if (_selectedMember == null)
            {
                MessageBox.Show("Please select a member first.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedBook == null)
            {
                MessageBox.Show("Please select a book first.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedBook.AvailableCopies <= 0)
            {
                MessageBox.Show("This book is not available for borrowing.", "Not Available", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpDueDate.Value.Date <= dtpBorrowDate.Value.Date)
            {
                MessageBox.Show("Due date must be after borrow date.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var borrow = new Borrow
                {
                    BookId = _selectedBook.BookId,
                    MemberId = _selectedMember.MemberId,
                    BorrowDate = dtpBorrowDate.Value.Date,
                    DueDate = dtpDueDate.Value.Date
                };

                _borrowRepo.Insert(borrow);

                MessageBox.Show(
                    $"Book borrowed successfully!\n\n" +
                    $"Book: {_selectedBook.Title}\n" +
                    $"Member: {_selectedMember.FullName}\n" +
                    $"Due: {dtpDueDate.Value:dd-MM-yyyy}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearBorrowForm();
                LoadBooks(); // Refresh available books
                LoadActiveBorrows();
                LoadReturnMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating borrow record: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearBorrowForm()
        {
            cmbMember.SelectedIndex = 0;
            cmbBook.SelectedIndex = 0;
            txtMemberInfo.Clear();
            txtMemberInfo.BackColor = Color.White;
            txtBookInfo.Clear();
            txtBookInfo.BackColor = Color.White;
            lblAvailability.Text = "";
            dtpBorrowDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(14);
            _selectedMember = null;
            _selectedBook = null;
        }

        #endregion

        #region Return Tab

        private void cmbReturnMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReturnMember.SelectedIndex <= 0)
            {
                ClearReturnDetails();
                return;
            }

            int index = cmbReturnMember.SelectedIndex - 1;
            if (index >= 0 && index < _activeBorrows.Count)
            {
                _selectedBorrow = _activeBorrows[index];
                txtReturnBookTitle.Text = _selectedBorrow.BookTitle;
                txtReturnBorrowDate.Text = _selectedBorrow.BorrowDate.ToString("dd-MM-yyyy");
                txtReturnDueDate.Text = _selectedBorrow.DueDate.ToString("dd-MM-yyyy");

                if (_selectedBorrow.IsOverdue)
                {
                    lblReturnStatus.Text = "⚠️ OVERDUE";
                    lblReturnStatus.ForeColor = Color.FromArgb(239, 68, 68);
                    int daysLate = (DateTime.Today - _selectedBorrow.DueDate).Days;
                    lblDaysInfo.Text = $"{daysLate} days overdue";
                }
                else
                {
                    lblReturnStatus.Text = "✓ On Time";
                    lblReturnStatus.ForeColor = Color.FromArgb(16, 185, 129);
                    int daysRemaining = (_selectedBorrow.DueDate - DateTime.Today).Days;
                    lblDaysInfo.Text = $"{daysRemaining} days remaining";
                }
            }
        }

        private void ClearReturnDetails()
        {
            _selectedBorrow = null;
            txtReturnBookTitle.Clear();
            txtReturnBorrowDate.Clear();
            txtReturnDueDate.Clear();
            lblReturnStatus.Text = "";
            lblDaysInfo.Text = "";
        }

        private void btnConfirmReturn_Click(object sender, EventArgs e)
        {
            if (_selectedBorrow == null)
            {
                MessageBox.Show("Please select an active borrow record first.", "Validation", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _borrowRepo.Return(_selectedBorrow.BorrowId, dtpReturnDate.Value.Date);

                string message = $"Book returned successfully!\n\n" +
                    $"Book: {_selectedBorrow.BookTitle}\n" +
                    $"Member: {_selectedBorrow.MemberName}";

                if (_selectedBorrow.IsOverdue)
                {
                    int daysLate = (DateTime.Today - _selectedBorrow.DueDate).Days;
                    message += $"\n\n⚠️ Returned {daysLate} days late.";
                }

                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearReturnForm();
                LoadBooks(); // Refresh available books
                LoadActiveBorrows();
                LoadReturnMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error returning book: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearReturnForm()
        {
            cmbReturnMember.SelectedIndex = 0;
            ClearReturnDetails();
            dtpReturnDate.Value = DateTime.Today;
        }

        #endregion

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBooks();
            LoadActiveBorrows();
            LoadReturnMembers();
        }
    }
}
