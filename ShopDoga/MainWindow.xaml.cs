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

namespace ShopDoga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

		string kapcsolatStr = "server=localhost;" +
								 "user=root;" +
								 "database=shop;" +
								 "password=;" +
								 "SslMode=none;";
		public MainWindow()
        {
            InitializeComponent();
			LoadData();
        }

		private void LoadData()
		{
			try
			{
				using var kapcs = new MySqlConnection(kapcsolatStr);
				kapcs.Open();
				//SELECT customers.Name, orders.Product, orders.Quantity, orders.OrderDate, orders.Delivered FROM `orders` JOIN customers ON orders.CustomerId = customers.Id;

				string lekerd = "SELECT customers.Name, orders.Product, orders.Quantity, orders.OrderDate, orders.Delivered FROM `orders` JOIN customers ON orders.CustomerId = customers.Id;";
				using var adapter = new MySqlDataAdapter(lekerd, kapcs);
				var tabla = new DataTable();
				adapter.Fill(tabla);
				shopDataGrid.ItemsSource = tabla.DefaultView;

				hibaSzoveg.Text = "";
			}
			catch (Exception ex) {
				MessageBox.Show("Hiba történt az adatbázishoz való kapcsólódással: "+ex.Message);
				hibaSzoveg.Text = "Hiba!: " + ex.Message;
			}
		}

		private void hozzaadButtonClick(object sender, RoutedEventArgs e)
		{
			var windows = new hozzaadasWindow(kapcsolatStr);
			windows.ShowDialog();
			LoadData();
		}
	}
}