using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace Database_Project
{
    public partial class Window9 : Window
    {
        private DatabaseHelper dbHelper = new DatabaseHelper();
        private List<BillItem> cartItems = new List<BillItem>();

        public Window9()
        {
            InitializeComponent();
            LoadProducts();
            UpdateCart();
        }

        private void LoadProducts()
        {
            DataTable products = dbHelper.GetProducts();
            ProductComboBox.ItemsSource = products.DefaultView;
            ProductComboBox.DisplayMemberPath = "Name";
            ProductComboBox.SelectedValuePath = "ProductID";
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductComboBox.SelectedItem == null || string.IsNullOrWhiteSpace(QuantityTextBox.Text))
            {
                MessageBox.Show("Please select a product and enter a quantity.");
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a positive number.");
                return;
            }

            DataRowView selected = ProductComboBox.SelectedItem as DataRowView;
            string name = selected["Name"].ToString();
            decimal price = Convert.ToDecimal(selected["Price"]);
            int productId = Convert.ToInt32(selected["ProductID"]);

            BillItem item = new BillItem
            {
                ProductId = productId,
                Name = name,
                Price = price,
                Quantity = qty,
                Total = qty * price
            };

            cartItems.Add(item);
            UpdateCart();

            QuantityTextBox.Clear();
        }

        private void UpdateCart()
        {
            CartDataGrid.ItemsSource = null;
            CartDataGrid.ItemsSource = cartItems;

            decimal total = 0;
            foreach (var item in cartItems)
            {
                total += item.Total;
            }

            TotalLabel.Content = $"Total: RS. {total:0.00}";
        }

        private void GenerateBillButton_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("No items in the cart to generate a bill.");
                return;
            }

            decimal totalAmount = 0;
            foreach (var item in cartItems)
            {
                totalAmount += item.Total;
            }

            int orderId = dbHelper.CreateOrder(241462, totalAmount); // Aruj's UserID
            foreach (var item in cartItems)
            {
                dbHelper.AddOrderItem(orderId, item.ProductId, item.Quantity, item.Price);

                // ✅ ADD THIS LINE HERE
                dbHelper.DecreaseStock(item.ProductId, item.Quantity);
            }

            MessageBox.Show("Bill generated and saved to the database!");

            cartItems.Clear();
            UpdateCart();
        }



        private class BillItem
        {
            public int ProductId { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public decimal Total { get; set; }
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
    }
}
