
using AIOS.DataAccess;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIOS_Project.Forms
{
    public partial class ServiceProviderDashboardForm : Form
    {
        private int providerID;

        public ServiceProviderDashboardForm(int providerID)
        {
            InitializeComponent();

            this.providerID = providerID;

            this.Load += ServiceProviderDashboardForm_Load;

            btnAcceptRequest.Click += btnAcceptRequest_Click;
            btnRejectRequest.Click += btnRejectRequest_Click;
            btnCompleteService.Click += btnCompleteService_Click;
            btnGenerateInvoice.Click += btnGenerateInvoice_Click;

            lblWelcome.Text =
                "Welcome to your Service Provider Dashboard";

            CreateLogoutButton();
        }

        // Create Logout button
        private void CreateLogoutButton()
        {
            Button btnLogout = new Button();

            btnLogout.Name = "btnLogout";
            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(100, 35);

            btnLogout.Location = new Point(
                this.ClientSize.Width - 120, 10);

            btnLogout.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnLogout.Click += (sender, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Do you want to log out of your account?",
                    "Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.None);

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            };

            this.Controls.Add(btnLogout);
            btnLogout.BringToFront();
        }

        private void ServiceProviderDashboardForm_Load(
            object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void LoadRequests()
        {
            try
            {
                ServiceRequestRepository repository =
                    new ServiceRequestRepository();

                DataTable requests =
                    repository.GetProviderRequests(providerID);

                dgvRequests.DataSource = requests;
                dgvRequests.ReadOnly = true;
                dgvRequests.AllowUserToAddRows = false;
                dgvRequests.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dgvRequests.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load requests: " + ex.Message);
            }
        }

        private void btnAcceptRequest_Click(
            object sender, EventArgs e)
        {
            ProcessRequest("Accepted");
        }

        private void btnRejectRequest_Click(
            object sender, EventArgs e)
        {
            ProcessRequest("Rejected");
        }

        private void ProcessRequest(string status)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Please select a request first.");
                return;
            }

            string currentStatus = Convert.ToString(
                dgvRequests.CurrentRow.Cells["Status"].Value);

            if (currentStatus != "Pending")
            {
                MessageBox.Show(
                    "Only pending requests can be accepted or rejected.");
                return;
            }

            try
            {
                int requestID = Convert.ToInt32(
                    dgvRequests.CurrentRow.Cells["RequestID"].Value);

                string action = status == "Accepted"
                    ? "accept"
                    : "reject";

                DialogResult confirmation = MessageBox.Show(
                    "Do you want to " + action +
                    " this service request?",
                    "Confirm Request",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.None);

                if (confirmation != DialogResult.Yes)
                    return;

                ServiceRequestRepository repository =
                    new ServiceRequestRepository();

                bool success = repository.UpdateRequestStatus(
                    requestID, providerID, status);

                if (success)
                {
                    MessageBox.Show(
                        "Request " + status.ToLower() +
                        " successfully.");

                    LoadRequests();
                }
                else
                {
                    MessageBox.Show(
                        "The request could not be updated. " +
                        "It may already have been processed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to process request: " + ex.Message);
            }
        }

        private void btnCompleteService_Click(
            object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Please select a request first.");
                return;
            }

            string currentStatus = Convert.ToString(
                dgvRequests.CurrentRow.Cells["Status"].Value);

            if (currentStatus != "Accepted")
            {
                MessageBox.Show(
                    "Only accepted requests can be marked as completed.");
                return;
            }

            try
            {
                int requestID = Convert.ToInt32(
                    dgvRequests.CurrentRow.Cells["RequestID"].Value);

                DialogResult confirmation = MessageBox.Show(
                    "Have you finished this service?",
                    "Complete Service",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.None);

                if (confirmation != DialogResult.Yes)
                    return;

                ServiceRequestRepository repository =
                    new ServiceRequestRepository();

                bool success = repository.CompleteServiceRequest(
                    requestID, providerID);

                if (success)
                {
                    MessageBox.Show(
                        "Service marked as completed.");

                    LoadRequests();
                }
                else
                {
                    MessageBox.Show(
                        "The service could not be completed. " +
                        "Please check its current status.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to complete service: " + ex.Message);
            }
        }

        private void btnGenerateInvoice_Click(
            object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                MessageBox.Show("Please select a completed request.");
                return;
            }

            string status = Convert.ToString(
                dgvRequests.CurrentRow.Cells["Status"].Value);

            if (status != "Completed")
            {
                MessageBox.Show(
                    "An invoice can only be generated for a completed service.");
                return;
            }

            if (!decimal.TryParse(
                txtInvoiceAmount.Text.Trim(), out decimal amount)
                || amount <= 0)
            {
                MessageBox.Show("Please enter a valid invoice amount.");
                return;
            }

            string description =
                txtInvoiceDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show(
                    "Please enter a service description.");
                return;
            }

            int requestID = Convert.ToInt32(
                dgvRequests.CurrentRow.Cells["RequestID"].Value);

            DialogResult confirmation = MessageBox.Show(
                "Do you want to generate an invoice for P" +
                amount.ToString("0.00") + "?",
                "Generate Invoice",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.None);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                InvoiceRepository repository =
                    new InvoiceRepository();

                bool success = repository.CreateInvoice(
                    requestID,
                    providerID,
                    amount,
                    description);

                if (success)
                {
                    MessageBox.Show(
                        "Invoice generated successfully.");

                    txtInvoiceAmount.Clear();
                    txtInvoiceDescription.Clear();
                }
                else
                {
                    MessageBox.Show(
                        "Invoice could not be generated. " +
                        "Check that the service is completed " +
                        "and does not already have an invoice.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to generate invoice: " + ex.Message);
            }
        }
    }
}
