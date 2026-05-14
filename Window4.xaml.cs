using MySql.Data.MySqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace Database_Project
{
    public partial class Window4 : Window
    {
        private readonly DatabaseHelper dbHelper;

        public Window4()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            LoadSalesData();
            LoadRecentSales();
            SalesDataGrid.ItemsSource = dbHelper.GetRecentSales().DefaultView;
        }

        private void LoadSalesData()
        {
            try
            {
                var (totalSales, totalInvoices) = dbHelper.GetSalesOverview();
                int totalCustomers = dbHelper.GetTotalCustomers();
                TotalSalesLabel.Content = $"RS.{totalSales:N0}";
                TotalInvoicesLabel.Content = totalInvoices.ToString();
                CustomersLabel.Content = totalCustomers.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading sales data: {ex.Message}");
            }
        }
        private void LoadRecentSales()
        {
            try
            {
                DataTable salesData = dbHelper.GetRecentSales();
                SalesDataGrid.ItemsSource = salesData.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load sales: " + ex.Message);
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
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
        private void SearchInvoiceButtonTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string input = SearchInvoiceButtonTextBox.Text.Trim();
            DatabaseHelper dbHelper = new DatabaseHelper();

            if (string.IsNullOrEmpty(input))
            {
                // If the search bar is empty, show recent sales
                SalesDataGrid.ItemsSource = dbHelper.GetRecentSales().DefaultView;
            }
            else if (int.TryParse(input, out int invoiceId))
            {
                // Show filtered results by Invoice ID
                DataTable filteredResult = dbHelper.GetInvoiceById(invoiceId);
                SalesDataGrid.ItemsSource = filteredResult.DefaultView;
            }
            else
            {
                // If invalid input (non-numeric), optionally clear the grid or show all
                SalesDataGrid.ItemsSource = null;
            }
        }


    }
}

