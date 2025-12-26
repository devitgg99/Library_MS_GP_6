using System;
using System.Windows.Forms;
using Library_MS_GP_6.Data;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Forms
{
    public partial class UC_Books : UserControl
    {
        private readonly BookRepository _bookRepo = new BookRepository();
        private readonly PublisherRepository _publisherRepo = new PublisherRepository();
        private Book _selectedBook;

        public UC_Books()
        {
            InitializeComponent();
            LoadData();
            LoadPublishers();
        }

        private void LoadData()
        {
            try
            {
                dgvBooks.DataSource = _bookRepo.GetAll();
                FormatGrid();
                dgvBooks.ClearSelection();
                _selectedBook = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading books: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvBooks.Columns.Count > 0)
            {
                // Hide columns safely
                if (dgvBooks.Columns["BookId"] != null) dgvBooks.Columns["BookId"].Visible = false;
                if (dgvBooks.Columns["PublisherId"] != null) dgvBooks.Columns["PublisherId"].Visible = false;
                if (dgvBooks.Columns["Barcode"] != null) dgvBooks.Columns["Barcode"].Visible = false;
                if (dgvBooks.Columns["Authors"] != null) dgvBooks.Columns["Authors"].Visible = false;
                if (dgvBooks.Columns["Categories"] != null) dgvBooks.Columns["Categories"].Visible = false;

                // Set header text safely
                if (dgvBooks.Columns["Title"] != null) dgvBooks.Columns["Title"].HeaderText = "Title";
                if (dgvBooks.Columns["PublicationYear"] != null) dgvBooks.Columns["PublicationYear"].HeaderText = "Year";
                if (dgvBooks.Columns["TotalCopies"] != null) dgvBooks.Columns["TotalCopies"].HeaderText = "Total";
                if (dgvBooks.Columns["AvailableCopies"] != null) dgvBooks.Columns["AvailableCopies"].HeaderText = "Available";
                if (dgvBooks.Columns["PublisherName"] != null) dgvBooks.Columns["PublisherName"].HeaderText = "Publisher";
            }
        }

        private void LoadPublishers()
        {
            try
            {
                cmbPublisher.DataSource = _publisherRepo.GetAll();
                cmbPublisher.DisplayMember = "Name";
                cmbPublisher.ValueMember = "PublisherId";
                cmbPublisher.SelectedIndex = -1;
            }
            catch { }
        }

        private void ClearForm()
        {
            txtTitle.Clear();
            txtYear.Clear();
            txtCopies.Text = "1";
            cmbPublisher.SelectedIndex = -1;
            _selectedBook = null;
        }

        private string GenerateBarcode()
        {
            return $"BK-{DateTime.Now:yyyyMMddHHmmss}";
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                var row = dgvBooks.SelectedRows[0];
                _selectedBook = _bookRepo.GetById(Convert.ToInt32(row.Cells["BookId"].Value));
                
                if (_selectedBook != null)
                {
                    txtTitle.Text = _selectedBook.Title;
                    txtYear.Text = _selectedBook.PublicationYear?.ToString() ?? "";
                    txtCopies.Text = _selectedBook.TotalCopies.ToString();
                    cmbPublisher.SelectedValue = _selectedBook.PublisherId ?? -1;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a book title.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var book = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Barcode = GenerateBarcode(),
                    PublicationYear = int.TryParse(txtYear.Text, out int year) ? year : (int?)null,
                    TotalCopies = int.TryParse(txtCopies.Text, out int copies) ? copies : 1,
                    PublisherId = cmbPublisher.SelectedValue as int?
                };

                _bookRepo.Insert(book);
                MessageBox.Show("Book added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedBook == null)
            {
                MessageBox.Show("Please select a book to update.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a book title.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var book = new Book
                {
                    BookId = _selectedBook.BookId,
                    Title = txtTitle.Text.Trim(),
                    Barcode = _selectedBook.Barcode,
                    PublicationYear = int.TryParse(txtYear.Text, out int year) ? year : (int?)null,
                    TotalCopies = int.TryParse(txtCopies.Text, out int copies) ? copies : 1,
                    PublisherId = cmbPublisher.SelectedValue as int?
                };

                _bookRepo.Update(book);
                MessageBox.Show("Book updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating book: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedBook == null)
            {
                MessageBox.Show("Please select a book to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{_selectedBook.Title}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _bookRepo.Delete(_selectedBook.BookId);
                    MessageBox.Show("Book deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting book: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(search))
            {
                LoadData();
                return;
            }

            try
            {
                var books = _bookRepo.GetAll();
                var filtered = books.FindAll(b =>
                    b.Title.ToLower().Contains(search) ||
                    (b.PublisherName?.ToLower().Contains(search) ?? false));
                dgvBooks.DataSource = filtered;
                FormatGrid();
            }
            catch { }
        }
    }
}

