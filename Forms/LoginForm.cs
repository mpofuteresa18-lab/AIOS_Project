
using AIOS.DataAccess;
using System;
using System.Windows.Forms;

namespace AIOS_Project.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Please enter your username and password.");
                return;
            }

            UserRepository repository = new UserRepository();

            var user = repository.GetUser(
                txtUsername.Text.Trim(),
                txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            string role = repository.GetUserRole(user.UserID);

            // Customer login
            if (role == "Customer")
            {
                int customerID =
                    repository.GetCustomerID(user.UserID);

                if (customerID == 0)
                {
                    MessageBox.Show("Customer record not found.");
                    return;
                }

                MessageBox.Show(
                    "Login successful! Welcome to AIOS.");

                CustomerDashboardForm dashboard =
                    new CustomerDashboardForm(customerID);

                this.Hide();
                dashboard.ShowDialog();
                this.Show();

                ClearLoginFields();
            }

            // Service Provider login
            else if (role == "ServiceProvider")
            {
                int providerID =
                    repository.GetServiceProviderID(user.UserID);

                if (providerID == 0)
                {
                    MessageBox.Show(
                        "Service provider record not found.");
                    return;
                }

                string providerStatus =
                    repository.GetServiceProviderLoginStatus(
                        user.UserID);

                if (providerStatus == "Pending")
                {
                    MessageBox.Show(
                        "Your account is awaiting administrator approval. " +
                        "You cannot log in yet.");
                    return;
                }

                if (providerStatus == "Blacklisted")
                {
                    MessageBox.Show(
                        "Your account has been suspended. " +
                        "Please contact the administrator.");
                    return;
                }

                if (providerStatus != "Approved")
                {
                    MessageBox.Show(
                        "Your service provider account could not be verified.");
                    return;
                }

                MessageBox.Show(
                    "Login successful! Welcome, Service Provider.");

                ServiceProviderDashboardForm dashboard =
                    new ServiceProviderDashboardForm(providerID);

                this.Hide();
                dashboard.ShowDialog();
                this.Show();

                ClearLoginFields();
            }

            // Admin login
            else if (role == "Admin")
            {
                MessageBox.Show(
                    "Login successful! Welcome, Administrator.");

                AdminDashboard dashboard =
                    new AdminDashboard();

                this.Hide();
                dashboard.ShowDialog();
                this.Show();

                ClearLoginFields();
            }
            else
            {
                MessageBox.Show(
                    "Your account role could not be identified.");
            }
        }

        // Clear login details when returning to Login
        private void ClearLoginFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();

            chkShowPassword.Checked = false;
            txtPassword.PasswordChar = '*';

            txtUsername.Focus();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegistrationChoiceForm choiceForm =
                new RegistrationChoiceForm();

            choiceForm.ShowDialog();

            ClearLoginFields();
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

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
