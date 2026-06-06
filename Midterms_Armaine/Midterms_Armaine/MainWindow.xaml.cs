using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Midterms_Armaine
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> Products { get; }
        public ObservableCollection<CartItem> AddedCart { get; }

        public MainWindow()
        {
            InitializeComponent();

            Products = new ObservableCollection<Product>();
            AddedCart = new ObservableCollection<CartItem>();

            this.DataContext = this;
        }

        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        public class CartItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            // Fixed validation: Included IdTextBox check
            if (string.IsNullOrWhiteSpace(IdTextBox.Text) ||
                string.IsNullOrWhiteSpace(NameTextBox.Text) ||
                string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(SalaryTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields!");
                return;
            }

            // Safe parsing checks before modifying the collection
            if (!int.TryParse(IdTextBox.Text, out int id) || !decimal.TryParse(SalaryTextBox.Text, out decimal price))
            {
                MessageBox.Show("Please enter valid numeric values for ID and Price!");
                return;
            }

            Products.Add(new Product
            {
                Id = id,
                Name = NameTextBox.Text.Trim(),
                Description = TitleTextBox.Text.Trim(),
                Price = price
            });

            ClearInputFields();
        }

        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selectedProduct)
            {
                Products.Remove(selectedProduct);
                MessageBox.Show("Product removed successfully!");
            }
            else
            {
                MessageBox.Show("Please select a product to remove!");
            }
        }
        private void UpdateBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selectedProduct)
            {
                // Validate inputs before updating the instance data
                if (!int.TryParse(IdTextBox.Text, out int id) || !decimal.TryParse(SalaryTextBox.Text, out decimal price))
                {
                    MessageBox.Show("Please enter valid numeric values to update!");
                    return;
                }

                selectedProduct.Id = id;
                selectedProduct.Name = NameTextBox.Text;
                selectedProduct.Description = TitleTextBox.Text;
                selectedProduct.Price = price;

                // Necessary only for updates within ObservableCollections if INotifyPropertyChanged isn't implemented on the item class
                myDataGrid.Items.Refresh();
                MessageBox.Show("Product updated successfully!");
            }
            else
            {
                MessageBox.Show("Please select a product to update!");
            }
        }

        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
        }

        private void AddtoCartBtn_Click(object sender, RoutedEventArgs e)
        {
            if (myDataGrid.SelectedItem is Product selectedProduct)
            {
                CartItem newItem = new CartItem
                {
                    Id = selectedProduct.Id,
                    Name = selectedProduct.Name,
                    Description = selectedProduct.Description,
                    Price = selectedProduct.Price
                };

                AddedCart.Add(newItem);
                MessageBox.Show("Item added to the Cart successfully!");
            }
            else
            {
                MessageBox.Show("Please select a product to add to the cart!");
            }
        }

        // Helper method to eliminate repeated code
        private void ClearInputFields()
        {
            IdTextBox.Text = "";
            NameTextBox.Text = "";
            TitleTextBox.Text = "";
            SalaryTextBox.Text = "";
        }
    }
}