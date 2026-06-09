using System;
using System.Windows;
using System.Windows.Controls;

namespace Project_UP
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
        public Product Product { get; set; }

        public ProductWindow()
        {
            InitializeComponent();
        }
        public ProductWindow(Product p)
        {
            InitializeComponent();

            txtName.Text = p.Name;
            txtPrice.Text = p.Price.ToString();
            txtQuantity.Text = p.Quantity.ToString();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtName.Text != null && txtName.Text.Length < 100 && int.Parse(txtQuantity.Text) > 0 && decimal.Parse(txtPrice.Text) > 0 && decimal.Parse(txtPrice.Text) < 1000000 && int.Parse(txtQuantity.Text) < 10000 && int.Parse(txtQuantity.Text) < decimal.Parse(txtPrice.Text))
                {
                    Product = new Product
                    {
                        Id = new Random().Next(1, 99999),
                        Name = txtName.Text,
                        Category = ((ComboBoxItem)cbCategory.SelectedItem).Content.ToString(),
                        Size = ((ComboBoxItem)cbSize.SelectedItem).Content.ToString(),
                        Price = decimal.Parse(txtPrice.Text),
                        Quantity = int.Parse(txtQuantity.Text),
                        Season = ((ComboBoxItem)cbSeason.SelectedItem).Content.ToString()
                    };

                    DialogResult = true;

                }
                else
                {
                    MessageBox.Show("Проверьте правильность ввода");
                }
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных");
            }
        }
    }
}
