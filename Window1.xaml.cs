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
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            Window4 totalSales = new Window4();
            totalSales.Show();
        }

        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            Window7 invoManage=new Window7();
            invoManage.Show();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window4 salesOverview=new Window4();        
            salesOverview.Show();
        }

        private void Button_Click4(object sender, RoutedEventArgs e)
        {
            Window5 viewCustomer=new Window5();   
            viewCustomer.Show();
        }

        private void Button_Click3(object sender, RoutedEventArgs e)
        {
            Window4 totalInvoices=new Window4();
            totalInvoices.Show();
        }
    }
}
