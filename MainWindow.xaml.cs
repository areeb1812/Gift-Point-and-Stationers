using MySql.Data.MySqlClient;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace Database_Project
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string selectedRole;

        public MainWindow(string role)
        {
            InitializeComponent();
            selectedRole = role;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string userId = UserIDBox.Text;
            string name = UsernameBox.Text;
            string password = PasswordBox.Password;

            if (AuthenticateUser(userId, name, password, selectedRole))
            {
                OpenDashboard(selectedRole);
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid credentials.");
            }
        }



        private bool AuthenticateUser(string userIdText, string name, string password, string role)
        {
            var db = new DatabaseHelper();
            var dt = db.GetUsers();

            // Convert UserID from string to int
            if (!int.TryParse(userIdText, out int userId))
            {
                MessageBox.Show("User ID must be a valid number.");
                return false;
            }

            var user = dt.AsEnumerable().FirstOrDefault(row =>
                row.Field<int>("UserID") == userId &&
                row.Field<string>("Name") == name &&
                row.Field<string>("Password") == password &&
                row.Field<string>("Role") == role
            );

            return user != null;
        }



        private void OpenDashboard(string role)
        {
            Window dashboard = role.ToLower() switch
            {
                "admin" => new Window3(),
                "employee" => new Window2(),
                "owner" => new Window1(),
                _ => null
            };

            if (dashboard != null)
            {
                dashboard.Show();
            }
            else
            {
                MessageBox.Show($"No dashboard found for role: {role}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dashboard?.Show();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Window11 roleSelectionWindow = new Window11();
            roleSelectionWindow.Show();
            this.Close();

        }

    }
}
