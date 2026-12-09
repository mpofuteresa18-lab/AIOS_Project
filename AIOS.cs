
using AIOS.DataAccess;

namespace AIOS_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseTest test = new DatabaseTest();

            if (test.TestConnection())
            {
                MessageBox.Show("AIOS Database Connected Successfully!");
            }
            else
            {
                MessageBox.Show("Database Connection Failed!");
            }
        }
    }
}
