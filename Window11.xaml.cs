using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Database_Project
{
    public partial class Window11 : Window
    {
        public Window11()
        {
            InitializeComponent();
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            OpenLoginWindow("admin");
        }

        private void Employee_Click(object sender, RoutedEventArgs e)
        {
            OpenLoginWindow("employee");
        }

        private void Owner_Click(object sender, RoutedEventArgs e)
        {
            OpenLoginWindow("owner");
        }

        private void OpenLoginWindow(string role)
        {
            MainWindow login = new MainWindow(role); // Pass role to login window
            login.Show();
            this.Close(); // Close the role selection window
        }
    }
}

