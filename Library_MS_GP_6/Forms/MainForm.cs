using System;
using System.Drawing;
using System.Windows.Forms;

namespace Library_MS_GP_6.Forms
{
    public partial class MainForm : Form
    {
        private UserControl _currentControl;
        private Button _activeButton;

        public MainForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Load dashboard by default
            LoadUserControl(new UC_Dashboard());
            SetActiveButton(btnDashboard);
        }

        private void LoadUserControl(UserControl control)
        {
            _currentControl?.Dispose();
            _currentControl = control;
            
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }

        private void SetActiveButton(Button button)
        {
            // Reset previous button
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(31, 41, 55);
                _activeButton.ForeColor = Color.FromArgb(156, 163, 175);
            }

            // Set new active button
            _activeButton = button;
            _activeButton.BackColor = Color.FromArgb(79, 70, 229);
            _activeButton.ForeColor = Color.White;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Dashboard());
            SetActiveButton(btnDashboard);
            lblTitle.Text = "Dashboard";
        }

        private void btnCirculation_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Circulation());
            SetActiveButton(btnCirculation);
            lblTitle.Text = "Circulation Desk";
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Books());
            SetActiveButton(btnBooks);
            lblTitle.Text = "Books Management";
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Members());
            SetActiveButton(btnMembers);
            lblTitle.Text = "Members Management";
        }

        private void btnAuthors_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Authors());
            SetActiveButton(btnAuthors);
            lblTitle.Text = "Authors Management";
        }

        private void btnPublishers_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Publishers());
            SetActiveButton(btnPublishers);
            lblTitle.Text = "Publishers Management";
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Categories());
            SetActiveButton(btnCategories);
            lblTitle.Text = "Categories Management";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

