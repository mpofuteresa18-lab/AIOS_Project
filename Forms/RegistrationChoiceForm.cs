using System;
using System.Windows.Forms;

namespace AIOS_Project.Forms
{
    public partial class RegistrationChoiceForm : Form
    {
        public RegistrationChoiceForm()
        {
            InitializeComponent();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            CustomerRegistrationForm customerForm =
                new CustomerRegistrationForm();

            this.Hide();
            customerForm.ShowDialog();
            this.Close();
        }

        private void btnServiceProvider_Click(object sender, EventArgs e)
        {
            ServiceProviderRegistrationForm providerForm =
                new ServiceProviderRegistrationForm();

            this.Hide();
            providerForm.ShowDialog();
            this.Close();
        }

        private void lblWelcomeRegister_Click(object sender, EventArgs e)
        {

        }
    }
}