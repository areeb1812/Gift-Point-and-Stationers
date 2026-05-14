using MySql.Data.MySqlClient;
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
    /// <summary>
    /// Interaction logic for Window6.xaml
    /// </summary>
    public partial class Window6 : Window
    {
        private DatabaseHelper db = new DatabaseHelper();
        public Window6()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameTextBox.Text.Trim();
                string contact = ContactTextBox.Text.Trim();
                int points = int.Parse(PointsTextBox.Text.Trim());

                db.AddCustomer(name, contact, points);
                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                // Optionally clear fields
                NameTextBox.Clear();
                ContactTextBox.Clear();
                PointsTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string contact = ContactTextBox.Text.Trim();

                if (string.IsNullOrEmpty(contact))
                {
                    MessageBox.Show("Enter a contact number to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                db.DeleteCustomer(contact);
                MessageBox.Show("Customer deleted successfully!", "Deleted", MessageBoxButton.OK, MessageBoxImage.Information);

                // Optionally clear fields
                NameTextBox.Clear();
                ContactTextBox.Clear();
                PointsTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
    }
}
