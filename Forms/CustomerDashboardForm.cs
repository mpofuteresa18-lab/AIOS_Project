
using AIOS.DataAccess;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIOS_Project.Forms
{
    public partial class CustomerDashboardForm : Form
    {
        private int customerID;

        // Invoice controls
        private GroupBox grpInvoices;
        private DataGridView dgvInvoices;
        private Button btnPayInvoice;

        public CustomerDashboardForm(int customerID)
        {
            InitializeComponent();

            this.customerID = customerID;

            btnSubmitFeedback.Click += btnSubmitFeedback_Click;

            CreateInvoiceSection();
            LoadCustomerInvoices();
            LoadCompletedRequests();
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

        // Create invoice section
        private void CreateInvoiceSection()
        {
            int lowestBottom = GetLowestControlBottom(this, 0);

            grpInvoices = new GroupBox();
            grpInvoices.Text = "My Invoices";
            grpInvoices.Location = new Point(20, lowestBottom + 20);
            grpInvoices.Size = new Size(
                Math.Max(500, this.ClientSize.Width - 40), 280);

            dgvInvoices = new DataGridView();
            dgvInvoices.Location = new Point(15, 30);
            dgvInvoices.Size = new Size(grpInvoices.Width - 30, 180);
            dgvInvoices.ReadOnly = true;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoices.AutoGenerateColumns = true;

            btnPayInvoice = new Button();
            btnPayInvoice.Text = "Pay Selected Invoice";
            btnPayInvoice.Location = new Point(15, 220);
            btnPayInvoice.Size = new Size(180, 35);
            btnPayInvoice.Click += btnPayInvoice_Click;

            grpInvoices.Controls.Add(dgvInvoices);
            grpInvoices.Controls.Add(btnPayInvoice);

            this.Controls.Add(grpInvoices);

            this.AutoScroll = true;
            this.AutoScrollMinSize =
                new Size(0, grpInvoices.Bottom + 30);
        }

        // Find the lowest existing control
        private int GetLowestControlBottom(
            Control parent, int parentTop)
        {
            int lowest = 0;

            foreach (Control control in parent.Controls)
            {
                int controlBottom = parentTop + control.Bottom;

                if (controlBottom > lowest)
                    lowest = controlBottom;

                int nestedBottom =
                    GetLowestControlBottom(
                        control, parentTop + control.Top);

                if (nestedBottom > lowest)
                    lowest = nestedBottom;
            }

            return lowest;
        }

        // Load customer invoices
        private void LoadCustomerInvoices()
        {
            try
            {
                InvoiceRepository repository =
                    new InvoiceRepository();

                DataTable invoices =
                    repository.GetCustomerInvoices(customerID);

                dgvInvoices.DataSource = invoices;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load invoices: " + ex.Message);
            }
        }

        // Load completed services for feedback
        private void LoadCompletedRequests()
        {
            try
            {
                FeedbackRepository repository =
                    new FeedbackRepository();

                DataTable table =
                    repository.GetCompletedRequests(customerID);

                cmbCompletedRequests.DataSource = null;
                cmbCompletedRequests.DataSource = table;
                cmbCompletedRequests.DisplayMember = "ServiceType";
                cmbCompletedRequests.ValueMember = "RequestID";
                cmbCompletedRequests.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load completed services: " + ex.Message);
            }
        }

        // Search for approved and available providers
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServiceType.Text) ||
                string.IsNullOrWhiteSpace(cmbRegion.Text))
            {
                MessageBox.Show(
                    "Please enter a service and select a region.");
                return;
            }

            ServiceProviderRepository repository =
                new ServiceProviderRepository();

            try
            {
                var results = repository.SearchServiceProviders(
                    txtServiceType.Text.Trim(),
                    cmbRegion.Text.Trim());

                dgvProviders.DataSource = results;

                if (results.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No approved and available providers found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        // Submit a service request
        private void btnRequestService_Click(object sender, EventArgs e)
        {
            if (dgvProviders.CurrentRow == null ||
                dgvProviders.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Please select a service provider first.");
                return;
            }

            try
            {
                DataGridViewRow selectedRow =
                    dgvProviders.CurrentRow;

                int providerID = Convert.ToInt32(
                    selectedRow.Cells["ServiceProviderID"].Value);

                string serviceType = Convert.ToString(
                    selectedRow.Cells["ServiceType"].Value);

                string region = Convert.ToString(
                    selectedRow.Cells["Region"].Value);

                ServiceRequestRepository repository =
                    new ServiceRequestRepository();

                bool success = repository.CreateServiceRequest(
                    customerID,
                    providerID,
                    serviceType,
                    region);

                if (success)
                {
                    MessageBox.Show(
                        "Your service request has been submitted. " +
                        "The provider will respond shortly.");
                }
                else
                {
                    MessageBox.Show(
                        "Unable to submit your service request.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Request failed: " + ex.Message);
            }
        }

        // Pay a selected invoice
        private void btnPayInvoice_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.CurrentRow == null ||
                dgvInvoices.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Please select an invoice first.");
                return;
            }

            try
            {
                DataGridViewRow selectedRow =
                    dgvInvoices.CurrentRow;

                int invoiceID = Convert.ToInt32(
                    selectedRow.Cells["InvoiceID"].Value);

                decimal amount = Convert.ToDecimal(
                    selectedRow.Cells["Amount"].Value);

                string status = Convert.ToString(
                    selectedRow.Cells["Status"].Value);

                if (status != "Pending")
                {
                    MessageBox.Show(
                        "This invoice has already been paid or is not pending.");
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    "Would you like to pay P" +
                    amount.ToString("0.00") + "?",
                    "Confirm Payment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.None);

                if (confirmation != DialogResult.Yes)
                    return;

                InvoiceRepository repository =
                    new InvoiceRepository();

                bool success = repository.PayInvoice(
                    invoiceID,
                    customerID,
                    "Simulated");

                if (success)
                {
                    MessageBox.Show(
                        "Payment successful! Your invoice has been marked as paid.");

                    LoadCustomerInvoices();
                }
                else
                {
                    MessageBox.Show(
                        "Payment could not be completed. " +
                        "Please check the invoice status.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Payment failed: " + ex.Message);
            }
        }

        // Submit customer feedback
        private void btnSubmitFeedback_Click(object sender, EventArgs e)
        {
            if (cmbCompletedRequests.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a completed service.");
                return;
            }

            int requestID = Convert.ToInt32(
                cmbCompletedRequests.SelectedValue);

            int rating = Convert.ToInt32(nudRating.Value);

            string comments = txtFeedbackComments.Text;

            try
            {
                FeedbackRepository repository =
                    new FeedbackRepository();

                bool success = repository.SubmitFeedback(
                    customerID,
                    requestID,
                    rating,
                    comments);

                if (success)
                {
                    MessageBox.Show(
                        "Thank you for sharing your feedback!");

                    txtFeedbackComments.Clear();
                    nudRating.Value = 5;

                    LoadCompletedRequests();
                }
                else
                {
                    MessageBox.Show(
                        "Feedback could not be submitted. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit feedback: " + ex.Message);
            }
        }
    }
}
