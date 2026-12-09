
using System;
using System.Windows.Forms;
using AIOS.DataAccess;
using AIOS.Models;

namespace AIOS_Project.Forms
{
    public partial class CustomerRegistrationForm : Form
    {
        public CustomerRegistrationForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            // Generate Membership ID
            string membershipID = "AIOS" +
                Guid.NewGuid().ToString("N")
                .Substring(0, 8).ToUpper();

            // Create Customer object
            Customer customer = new Customer();

            customer.FullName = txtFullName.Text.Trim();
            customer.Username = txtUsername.Text.Trim();
            customer.Password = txtPassword.Text;
            customer.ContactNumber = txtContact.Text.Trim();
            customer.MembershipID = membershipID;

            // Save customer details
            CustomerRepository repository =
                new CustomerRepository();

            bool success = repository.RegisterCustomer(
                customer, txtPassword.Text);

            if (success)
            {
                MessageBox.Show(
                    "Customer registered successfully!\n\n" +
                    "Your Membership ID is: " + membershipID +
                    "\n\nYou can now log in to AIOS.");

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

        private void lblMembershipID_Click(object sender, EventArgs e)
        {

        }
    }
}
