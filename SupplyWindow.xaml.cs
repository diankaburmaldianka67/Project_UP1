using System;
using System.Windows;

namespace Project_UP
{
    /// <summary>
    /// Логика взаимодействия для SupplyWindow.xaml
    /// </summary>
    public partial class SupplyWindow : Window
    {
        public Supply Supply { get; set; }

        public SupplyWindow()
        {
            InitializeComponent();
        }
        public SupplyWindow(Supply s)
        {
            InitializeComponent();

            txtSupplier.Text = s.Supplier;
            txtProduct.Text = s.ProductName;
            txtQuantity.Text = s.Quantity.ToString();
            txtCost.Text = s.Cost.ToString();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtSupplier.Text != null && txtSupplier.Text.Length < 50 && txtProduct.Text != null && txtProduct.Text.Length < 150 && int.Parse(txtQuantity.Text) > 0 && int.Parse(txtQuantity.Text) < 50000 && decimal.Parse(txtCost.Text) < 1000000 && decimal.Parse(txtCost.Text) > 0 && decimal.Parse(txtCost.Text) > int.Parse(txtQuantity.Text))
                {

                    Supply = new Supply
                    {
                        Id = new Random().Next(1, 99999),
                        Supplier = txtSupplier.Text,
                        SupplyDate = dpDate.SelectedDate ?? DateTime.Now,
                        ProductName = txtProduct.Text,
                        Quantity = int.Parse(txtQuantity.Text),
                        Cost = decimal.Parse(txtCost.Text)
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
