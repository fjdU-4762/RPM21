using System.Linq;
using System.Windows;
using RPM21.Models;

namespace RPM21
{
    public partial class StockWindow : Window
    {
        private WarehouseDbContext _context = new WarehouseDbContext();
        private Product _product;

        public StockWindow(Product product = null)
        {
            InitializeComponent();
            _product = product;
            LoadStock();
        }

        private void LoadStock()
        {
            try
            {
                if (_product != null)
                {
                    ProductTitle.Text = $"Товар: {_product.Name ?? "Без названия"}";

                    var stock = _context.WarehouseProducts
                        .Where(wp => wp.ProductId == _product.Id)
                        .ToList();

                    var stockView = stock.Select(wp => new
                    {
                        WarehouseId = wp.WarehouseId,
                        Address = wp.Warehouse?.Address ?? "Не указан",
                        Manager = wp.Warehouse?.Manager ?? "Не указан",
                        Quantity = wp.Quantity
                    }).ToList();

                    StockListView.ItemsSource = stockView;
                }
                else
                {
                    ProductTitle.Text = "Все товары на складах";

                    var stock = _context.WarehouseProducts.ToList();

                    var stockView = stock.Select(wp => new
                    {
                        ProductName = wp.Product?.Name ?? "Не указан",
                        WarehouseId = wp.WarehouseId,
                        Address = wp.Warehouse?.Address ?? "Не указан",
                        Manager = wp.Warehouse?.Manager ?? "Не указан",
                        Quantity = wp.Quantity
                    }).ToList();

                    StockListView.ItemsSource = stockView;
                }

                AddStockButton.Visibility = AuthService.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void AddStockButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция в разработке");
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}