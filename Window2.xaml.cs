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
    /// Interaction logic for Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window9 Invoice = new Window9();
            Invoice.Show();
        }

        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            Window8 addItems = new Window8();
            addItems.Show();
        }

        private void Button_Click3(object sender, RoutedEventArgs e)
        {
            Window8 delItems = new Window8();
            delItems.Show();
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            Window6 addCustomer = new Window6();
            addCustomer.Show();
        }
    }
}
