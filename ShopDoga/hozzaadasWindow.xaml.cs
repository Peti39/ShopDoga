using MySql.Data.MySqlClient;
using Mysqlx;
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

namespace ShopDoga
{
	/// <summary>
	/// Interaction logic for hozzaadasWindow.xaml
	/// </summary>
	public partial class hozzaadasWindow : Window
	{
		private string kapcsolatStr;

		public hozzaadasWindow(string kapcsoStr)
		{
			InitializeComponent();
			kapcsolatStr = kapcsoStr;
			LoadComboBox();
		}

		private void LoadComboBox()
		{
			try
			{
				using var kapcsolat = new MySqlConnection(kapcsolatStr);
				kapcsolat.Open();

				string custemerNameLekerdezes = "SELECT `Id`,`Name` FROM `customers`;";
				using var customerAdapter = new MySqlDataAdapter(custemerNameLekerdezes,kapcsolat);
				var customerTabla = new DataTable();
				customerAdapter.Fill(customerTabla);

				custemerNameComboBox.ItemsSource = customerTabla.DefaultView;
				custemerNameComboBox.DisplayMemberPath = "Name";
				custemerNameComboBox.SelectedValuePath = "Id";

				hibaSzoveg.Text = "";
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba: " + ex.Message);
				hibaSzoveg.Text = "Hiba!: " + ex.Message;
			}
		}

		private void addButtonClick(object sender, RoutedEventArgs e)
		{
			if(custemerNameComboBox.SelectedValue == null)
			{
				MessageBox.Show("Válasz ki egy custemert!", "Hiba",
					MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			int customerId = (int)custemerNameComboBox.SelectedValue;
			string pruduct = productText.Text;
			if(!int.TryParse(quantityTextBox.Text, out int quantity))
			{
				MessageBox.Show("A Quantity-nek számnak kell lennie!", "Hiba",
					MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			DateTime dateTime = orderDateDatePicker.SelectedDate ?? DateTime.Now;
			bool complete = completeCheckBox.IsChecked == true;

			if (string.IsNullOrWhiteSpace(pruduct))
			{
				MessageBox.Show("Minden mezőt ki kell tölteni!", "Hiba",
					MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			if (customerId == null)
			{
				MessageBox.Show("Oho O_O. How?", "Hiba",
					MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			try
			{
				using var kapcsolat = new MySqlConnection(kapcsolatStr);
				kapcsolat.Open();

				string feltoltes = "INSERT INTO `orders`(`CustomerId`, `Product`, `Quantity`, `OrderDate`, `Delivered`) VALUES (@custId,@product,@quantity,@orderDate,@delevered)";

				var cmd = new MySqlCommand(feltoltes,kapcsolat);
				cmd.Parameters.AddWithValue("@custId", customerId);
				cmd.Parameters.AddWithValue("@product", pruduct);
				cmd.Parameters.AddWithValue("@quantity", quantity);
				cmd.Parameters.AddWithValue("@orderDate", dateTime);
				cmd.Parameters.AddWithValue("@delevered", complete);
				cmd.ExecuteNonQuery();
				this.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba: " + ex.Message);
				hibaSzoveg.Text = "Hiba!: " + ex.Message;
			}
			
		}
    }
}
