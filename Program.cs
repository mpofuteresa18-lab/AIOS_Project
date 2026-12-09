
using System;
using System.Windows.Forms;
using AIOS_Project.Forms;

namespace AIOS_Project
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new LoginForm());
        }
    }
}
