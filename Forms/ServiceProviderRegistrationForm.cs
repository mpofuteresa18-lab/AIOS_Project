
using System;
using System.Windows.Forms;
using AIOS.DataAccess;
using AIOS.Models;

namespace AIOS_Project.Forms
{
    public partial class ServiceProviderRegistrationForm : Form
    {
        public ServiceProviderRegistrationForm()
        {
            InitializeComponent();
        }

        private void ServiceProviderRegistrationForm_Load(
            object sender, EventArgs e)
        {
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Check that all fields are filled
            if (string.IsNullOrWhiteSpace(txtFullname.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text) ||
                string.IsNullOrWhiteSpace(txtServiceType.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtRegion.Text) ||
                string.IsNullOrWhiteSpace(txtBusinessRegistration.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Create ServiceProvider object
            ServiceProvider provider = new ServiceProvider();

            provider.FullName = txtFullname.Text.Trim();
            provider.Username = txtUsername.Text.Trim();
            provider.ContactNumber = txtContact.Text.Trim();
            provider.ServiceType = txtServiceType.Text.Trim();
            provider.Address = txtAddress.Text.Trim();
            provider.Region = txtRegion.Text.Trim();
            provider.BusinessRegistration =
                txtBusinessRegistration.Text.Trim();

            // Save provider details
            ServiceProviderRepository repository =
                new ServiceProviderRepository();

            bool success = repository.RegisterServiceProvider(
                provider, txtPassword.Text);

            if (success)
            {
                MessageBox.Show(
                    "Registration successful!\n\n" +
                    "Your account is awaiting admin approval.\n\n" +
                    "You can log in once the administrator approves your account.");

                // Close registration and return to Login
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Registration failed. The username may already exist. Please try again.");
            }
        }

        private void chkShowPassword_CheckedChanged(
            object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private void txtServiceType_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
