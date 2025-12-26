using System;
using System.Windows.Forms;
using Library_MS_GP_6.Data;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Forms
{
    public partial class UC_Authors : UserControl
    {
        private readonly AuthorRepository _authorRepo = new AuthorRepository();
        private Author _selectedAuthor;

        public UC_Authors()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvAuthors.DataSource = _authorRepo.GetAll();
                FormatGrid();
                dgvAuthors.ClearSelection();
                _selectedAuthor = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading authors: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvAuthors.Columns.Count > 0)
            {
                if (dgvAuthors.Columns["AuthorId"] != null) dgvAuthors.Columns["AuthorId"].HeaderText = "ID";
                if (dgvAuthors.Columns["FirstName"] != null) dgvAuthors.Columns["FirstName"].HeaderText = "First Name";
                if (dgvAuthors.Columns["LastName"] != null) dgvAuthors.Columns["LastName"].HeaderText = "Last Name";
                if (dgvAuthors.Columns["Biography"] != null) dgvAuthors.Columns["Biography"].HeaderText = "Biography";
                if (dgvAuthors.Columns["FullName"] != null) dgvAuthors.Columns["FullName"].Visible = false;
            }
        }

        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtBiography.Clear();
            _selectedAuthor = null;
        }

        private void dgvAuthors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAuthors.SelectedRows.Count > 0)
            {
                var row = dgvAuthors.SelectedRows[0];
                _selectedAuthor = _authorRepo.GetById(Convert.ToInt32(row.Cells["AuthorId"].Value));
                
                if (_selectedAuthor != null)
                {
                    txtFirstName.Text = _selectedAuthor.FirstName;
                    txtLastName.Text = _selectedAuthor.LastName;
                    txtBiography.Text = _selectedAuthor.Biography;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter first and last name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var author = new Author
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Biography = string.IsNullOrWhiteSpace(txtBiography.Text) ? null : txtBiography.Text.Trim()
                };

                _authorRepo.Insert(author);
                MessageBox.Show("Author added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding author: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedAuthor == null)
            {
                MessageBox.Show("Please select an author to update.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please enter first and last name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var author = new Author
                {
                    AuthorId = _selectedAuthor.AuthorId,
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Biography = string.IsNullOrWhiteSpace(txtBiography.Text) ? null : txtBiography.Text.Trim()
                };

                _authorRepo.Update(author);
                MessageBox.Show("Author updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating author: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedAuthor == null)
            {
                MessageBox.Show("Please select an author to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{_selectedAuthor.FullName}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _authorRepo.Delete(_selectedAuthor.AuthorId);
                    MessageBox.Show("Author deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting author: {ex.Message}", "Error",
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
                var authors = _authorRepo.GetAll();
                var filtered = authors.FindAll(a =>
                    a.FirstName.ToLower().Contains(search) ||
                    a.LastName.ToLower().Contains(search));
                dgvAuthors.DataSource = filtered;
                FormatGrid();
            }
            catch { }
        }
    }
}

