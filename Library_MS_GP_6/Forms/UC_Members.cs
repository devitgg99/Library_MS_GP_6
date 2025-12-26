using System;
using System.Windows.Forms;
using Library_MS_GP_6.Data;
using Library_MS_GP_6.Models;

namespace Library_MS_GP_6.Forms
{
    public partial class UC_Members : UserControl
    {
        private readonly MemberRepository _memberRepo = new MemberRepository();
        private Member _selectedMember;

        public UC_Members()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvMembers.DataSource = _memberRepo.GetAll();
                FormatGrid();
                dgvMembers.ClearSelection();
                _selectedMember = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvMembers.Columns.Count > 0)
            {
                if (dgvMembers.Columns["MemberId"] != null) dgvMembers.Columns["MemberId"].HeaderText = "ID";
                if (dgvMembers.Columns["FirstName"] != null) dgvMembers.Columns["FirstName"].HeaderText = "First Name";
                if (dgvMembers.Columns["LastName"] != null) dgvMembers.Columns["LastName"].HeaderText = "Last Name";
                if (dgvMembers.Columns["Email"] != null) dgvMembers.Columns["Email"].HeaderText = "Email";
                if (dgvMembers.Columns["PhoneNumber"] != null) dgvMembers.Columns["PhoneNumber"].HeaderText = "Phone";
                if (dgvMembers.Columns["Address"] != null) dgvMembers.Columns["Address"].Visible = false;
                if (dgvMembers.Columns["RegistrationDate"] != null) dgvMembers.Columns["RegistrationDate"].HeaderText = "Registered";
                if (dgvMembers.Columns["FullName"] != null) dgvMembers.Columns["FullName"].Visible = false;
            }
        }

        private void ClearForm()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            _selectedMember = null;
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                var row = dgvMembers.SelectedRows[0];
                _selectedMember = _memberRepo.GetById(Convert.ToInt32(row.Cells["MemberId"].Value));
                
                if (_selectedMember != null)
                {
                    txtFirstName.Text = _selectedMember.FirstName;
                    txtLastName.Text = _selectedMember.LastName;
                    txtEmail.Text = _selectedMember.Email;
                    txtPhone.Text = _selectedMember.PhoneNumber;
                    txtAddress.Text = _selectedMember.Address;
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
                var member = new Member
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
                };

                _memberRepo.Insert(member);
                MessageBox.Show("Member added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding member: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectedMember == null)
            {
                MessageBox.Show("Please select a member to update.", "Selection Required",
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
                var member = new Member
                {
                    MemberId = _selectedMember.MemberId,
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim(),
                    Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
                };

                _memberRepo.Update(member);
                MessageBox.Show("Member updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating member: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedMember == null)
            {
                MessageBox.Show("Please select a member to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{_selectedMember.FullName}'?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _memberRepo.Delete(_selectedMember.MemberId);
                    MessageBox.Show("Member deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting member: {ex.Message}", "Error",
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
                var members = _memberRepo.Search(search);
                dgvMembers.DataSource = members;
                FormatGrid();
            }
            catch { }
        }
    }
}

