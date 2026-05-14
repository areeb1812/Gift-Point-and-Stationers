using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class Window5 : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public Window5()
        {
            InitializeComponent();
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            DataTable customers = db.GetAllCustomers();
            customerDataGrid.ItemsSource = customers.DefaultView;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window6 addcustomer= new Window6();
            addcustomer.Show();
        }

        private void SearchCustomerTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string input = SearchCustomerTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(input))
            {
                customerDataGrid.ItemsSource = db.GetCustomersByPhoneNumber(input).DefaultView;
            }
            else
            {
                // Optional: reload all customers if text is cleared
                customerDataGrid.ItemsSource = db.GetAllCustomers().DefaultView;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            // Show or create Window11 first
            var mainWindow = Application.Current.Windows
                               .OfType<Window11>()
                               .FirstOrDefault();

            if (mainWindow == null)
            {
                mainWindow = new Window11();
                mainWindow.Show();
            }
            else
            {
                if (!mainWindow.IsVisible)
                    mainWindow.Show();
                mainWindow.Activate();
            }

            // Then close all other windows
            foreach (Window window in Application.Current.Windows.Cast<Window>().ToList())
            {
                if (!(window is Window11))
                {
                    window.Close();
                }
            }

        }
    }
}
