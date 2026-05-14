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
    public partial class Window8 : Window
    {
        private readonly DatabaseHelper db = new DatabaseHelper();

        public Window8()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = ItemNameTextBox.Text.Trim();
                string description = ItemTypeTextBox.Text.Trim(); // Using "Item Type" textbox for description
                if (!decimal.TryParse(PriceTextBox.Text, out decimal price))
                {
                    MessageBox.Show("Invalid price.");
                    return;
                }

                if (!int.TryParse(QuantityTextBox.Text, out int stockQty))
                {
                    MessageBox.Show("Invalid quantity.");
                    return;
                }

                db.AddProduct(name, description, stockQty, price);
                MessageBox.Show("Product added successfully.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(ProductIDTextBox.Text, out int productId))
                {
                    MessageBox.Show("Invalid Product ID.");
                    return;
                }

                db.DeleteProduct(productId);
                MessageBox.Show("Product deleted.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}