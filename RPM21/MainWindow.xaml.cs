using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using RPM21.Models;

namespace RPM21
{
    public partial class MainWindow : Window
    {
        private WarehouseDbContext _context = new WarehouseDbContext();
        private List<Product> _allProducts;

        public MainWindow()
        {
            InitializeComponent();
            try
            {
                SetupUserInterface();
                LoadData();
                LoadFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}");
            }
        }

        private void SetupUserInterface()
        {
            UserInfoText.Text = $"{AuthService.CurrentUser?.FullName} ({AuthService.CurrentUser?.Role})";

            AddButton.Visibility = AuthService.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            EditButton.Visibility = AuthService.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = AuthService.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            StockButton.Visibility = AuthService.CanManageStock ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadData()
        {
            try
            {
                _allProducts = _context.Products.ToList();

                foreach (var product in _allProducts)
                {
                    var quantity = _context.WarehouseProducts
                        .Where(wp => wp.ProductId == product.Id)
                        .Sum(wp => (int?)wp.Quantity) ?? 0;
                }

                ProductListView.ItemsSource = _allProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void LoadFilters()
        {
            try
            {
                var categories = _context.Products
                    .Where(p => p.Category != null)
                    .Select(p => p.Category)
                    .Distinct()
                    .ToList();
                categories.Insert(0, "Все категории");
                CategoryFilter.ItemsSource = categories;
                CategoryFilter.SelectedIndex = 0;

                var manufacturers = _context.Products
                    .Where(p => p.Manufacturer != null)
                    .Select(p => p.Manufacturer)
                    .Distinct()
                    .ToList();
                manufacturers.Insert(0, "Все производители");
                ManufacturerFilter.ItemsSource = manufacturers;
                ManufacturerFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтров: {ex.Message}");
            }
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            CategoryFilter.SelectedIndex = 0;
            ManufacturerFilter.SelectedIndex = 0;
            ProductListView.ItemsSource = _allProducts;
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allProducts == null) return;

            var filtered = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                filtered = filtered.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(search)) ||
                    p.Id.ToString().Contains(search) ||
                    (p.Manufacturer != null && p.Manufacturer.ToLower().Contains(search)));
            }

            if (CategoryFilter.SelectedIndex > 0 && CategoryFilter.SelectedItem != null)
            {
                string category = CategoryFilter.SelectedItem.ToString();
                filtered = filtered.Where(p => p.Category == category);
            }

            if (ManufacturerFilter.SelectedIndex > 0 && ManufacturerFilter.SelectedItem != null)
            {
                string manufacturer = ManufacturerFilter.SelectedItem.ToString();
                filtered = filtered.Where(p => p.Manufacturer == manufacturer);
            }

            ProductListView.ItemsSource = filtered.ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductWindow();
            if (window.ShowDialog() == true)
            {
                LoadData();
                LoadFilters();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductListView.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            var window = new ProductWindow(product);
            if (window.ShowDialog() == true)
            {
                LoadData();
                LoadFilters();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductListView.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            if (MessageBox.Show($"Удалить товар {product.Name}?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var stockItems = _context.WarehouseProducts.Where(wp => wp.ProductId == product.Id);
                _context.WarehouseProducts.RemoveRange(stockItems);
                _context.Products.Remove(product);
                _context.SaveChanges();
                LoadData();
                LoadFilters();
            }
        }

        private void StockButton_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductListView.SelectedItem as Product;
            var window = new StockWindow(product);
            window.ShowDialog();
            LoadData();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            AuthService.Logout();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}