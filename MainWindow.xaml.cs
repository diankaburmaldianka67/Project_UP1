using System.Windows;

namespace Project_UP
{
    public partial class MainWindow : Window
    {
        
        private ProductService productService;
        private SupplyService supplyService;
        public MainWindow(string log)
        {
            InitializeComponent();
            txtUser.Text = log;

            productService = new ProductService();
            supplyService = new SupplyService();

            ProductsGrid.ItemsSource = productService.Products;
            SuppliesGrid.ItemsSource = supplyService.Supplies;
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            var win = new ProductWindow();

            if (win.ShowDialog() == true)
                productService.Add(win.Product);
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product p)
            {
                var res = MessageBox.Show(
                    $"Удалить \"{p.Name}\"?",
                    "Подтверждение",
                    MessageBoxButton.YesNo);

                if (res == MessageBoxResult.Yes)
                    productService.Remove(p);
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is Product p)
            {
                var win = new ProductWindow(p);

                if (win.ShowDialog() == true)
                    productService.Add(win.Product);
            }
        }

        private void AddSupply_Click(object sender, RoutedEventArgs e)
        {
            var win = new SupplyWindow();

            if (win.ShowDialog() == true)
                supplyService.Add(win.Supply);
        }

        private void DeleteSupply_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliesGrid.SelectedItem is Supply s)
            {
                var res = MessageBox.Show(
                    $"Удалить поставку?",
                    "Подтверждение",
                    MessageBoxButton.YesNo);

                if (res == MessageBoxResult.Yes)
                    supplyService.Remove(s);
            }
        }

        private void EditSupply_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliesGrid.SelectedItem is Supply s)
            {
                var win = new SupplyWindow(s);

                if (win.ShowDialog() == true)
                    supplyService.Add(win.Supply);
            }
        }
        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            ProductsPanel.Visibility = Visibility.Visible;
            SuppliesPanel.Visibility = Visibility.Collapsed;
        }

        private void btnSupplies_Click(object sender, RoutedEventArgs e)
        {
            ProductsPanel.Visibility = Visibility.Collapsed;
            SuppliesPanel.Visibility = Visibility.Visible;
        }
    }

}

