using System;
using System.Drawing;
using System.Windows.Forms;
using AIOS.DataAccess;

namespace AIOS_Project.Forms
{
    public partial class AdminDashboard : Form
    {
        private AdminRepository adminRepository =
            new AdminRepository();

        public AdminDashboard()
        {
            InitializeComponent();

            this.Load += AdminDashboard_Load;

            btnApproveProvider.Click += btnApproveProvider_Click;
            btnBlacklistProvider.Click += btnBlacklistProvider_Click;
            btnRefresh.Click += btnRefresh_Click;

            dgvPendingProviders.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPendingProviders.MultiSelect = false;
            dgvPendingProviders.ReadOnly = true;
            dgvPendingProviders.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvFeedback.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvFeedback.MultiSelect = false;
            dgvFeedback.ReadOnly = true;
            dgvFeedback.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTransactions.ReadOnly = true;
            dgvTransactions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            CreateLogoutButton();
        }

        private void CreateLogoutButton()
        {
            Button btnLogout = new Button();

            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(100, 35);
            btnLogout.Location =
                new Point(this.ClientSize.Width - 120, 10);

            btnLogout.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnLogout.Click += (sender, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            };

            this.Controls.Add(btnLogout);
            btnLogout.BringToFront();
        }

        private void AdminDashboard_Load(
            object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                dgvPendingProviders.DataSource =
                    adminRepository.GetPendingProviders();

                dgvFeedback.DataSource =
                    adminRepository.GetFeedbackForAdmin();

                dgvTransactions.DataSource =
                    adminRepository.GetTransactionHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load dashboard information: " +
                    ex.Message);
            }
        }

        private void btnApproveProvider_Click(
            object sender, EventArgs e)
        {
            if (dgvPendingProviders.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a provider to approve.");
                return;
            }

            int providerID = Convert.ToInt32(
                dgvPendingProviders.CurrentRow
                .Cells["ServiceProviderID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to approve this provider?",
                "Confirm Approval",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (adminRepository.ApproveProvider(providerID))
                {
                    MessageBox.Show(
                        "Service provider approved successfully.");

                    LoadDashboardData();
                }
                else
                {
                    MessageBox.Show(
                        "Provider approval was unsuccessful.");
                }
            }
        }

        private void btnBlacklistProvider_Click(
            object sender, EventArgs e)
        {
            if (dgvFeedback.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a provider from the feedback table.");
                return;
            }

            int providerID = Convert.ToInt32(
                dgvFeedback.CurrentRow
                .Cells["ServiceProviderID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to blacklist this provider?",
                "Confirm Blacklisting",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (adminRepository.BlacklistProvider(providerID))
                {
                    MessageBox.Show(
                        "Provider has been blacklisted successfully.");

                    LoadDashboardData();
                }
                else
                {
                    MessageBox.Show(
                        "Could not blacklist this provider.");
                }
            }
        }

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            LoadDashboardData();

            MessageBox.Show(
                "Refreshed.");
        }

        private void btnApproveProvider_Click_1(object sender, EventArgs e)
        {

        }
    }
}