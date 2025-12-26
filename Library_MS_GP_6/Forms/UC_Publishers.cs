using System;
using System.Windows.Forms;
using Library_MS_GP_6.Data;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Forms
{
    public partial class UC_Publishers : UserControl
    {
        private readonly PublisherRepository _publisherRepo = new PublisherRepository();
        private Publisher _selectedPublisher;

        public UC_Publishers()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvPublishers.DataSource = _publisherRepo.GetAll();
                FormatGrid();
                dgvPublishers.ClearSelection();
                _selectedPublisher = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading publishers: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvPublishers.Columns.Count > 0)
            {
                if (dgvPublishers.Columns["PublisherId"] != null) dgvPublishers.Columns["PublisherId"].HeaderText = "ID";
                if (dgvPublishers.Columns["Name"] != null) dgvPublishers.Columns["Name"].HeaderText = "Publisher Name";
                if (dgvPublishers.Columns["Address"] != null) dgvPublishers.Columns["Address"].HeaderText = "Address";
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtAddress.Clear();
            _selectedPublisher = null;
        }

        private void dgvPublishers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPublishers.SelectedRows.Count > 0)
            {
                var row = dgvPublishers.SelectedRows[0];
                _selectedPublisher = _publisherRepo.GetById(Convert.ToInt32(row.Cells["PublisherId"].Value));
                
                if (_selectedPublisher != null)
                {
                    txtName.Text = _selectedPublisher.Name;
                    txtAddress.Text = _selectedPublisher.Address;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the publisher name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var publisher = new Publisher
                {
                    Name = txtName.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
                };

                _publisherRepo.Insert(publisher);
                MessageBox.Show("Publisher added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding publisher: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedPublisher == null)
            {
                MessageBox.Show("Please select a publisher to update.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter the publisher name.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var publisher = new Publisher
                {
                    PublisherId = _selectedPublisher.PublisherId,
                    Name = txtName.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
                };

                _publisherRepo.Update(publisher);
                MessageBox.Show("Publisher updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating publisher: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedPublisher == null)
            {
                MessageBox.Show("Please select a publisher to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{_selectedPublisher.Name}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _publisherRepo.Delete(_selectedPublisher.PublisherId);
                    MessageBox.Show("Publisher deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting publisher: {ex.Message}", "Error",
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
                var publishers = _publisherRepo.GetAll();
                var filtered = publishers.FindAll(p => p.Name.ToLower().Contains(search));
                dgvPublishers.DataSource = filtered;
                FormatGrid();
            }
            catch { }
        }
    }
}

