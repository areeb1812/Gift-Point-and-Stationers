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
    /// <summary>
    /// Interaction logic for Window7.xaml
    /// </summary>
    public partial class Window7 : Window
    {
        private DataTable allProducts;
        public Window7()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window8 addItem = new Window8();
            addItem.Show();
        }
        private readonly DatabaseHelper db = new DatabaseHelper();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = db.GetProducts();
                ProductDataGrid.ItemsSource = db.GetProducts().DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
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
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (allProducts == null) return;

            string searchText = SearchTextBox.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                ProductDataGrid.ItemsSource = allProducts.DefaultView;
            }
            else
            {
                DataView view = new DataView(allProducts);
                view.RowFilter = $"Name LIKE '%{searchText.Replace("'", "''")}%'"; // SQL-safe
                ProductDataGrid.ItemsSource = view;
            }
        }

    }
}
