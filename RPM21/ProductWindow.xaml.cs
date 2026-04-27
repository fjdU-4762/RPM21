using RPM21.Models;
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

namespace RPM21
{
    /// <summary>
    /// Логика взаимодействия для ProductWindow.xaml
    /// </summary>
    public partial class ProductWindow : Window
    {
            private WarehouseDbContext _context = new WarehouseDbContext();
            private Product _product;

            public ProductWindow(Product product = null)
            {
                InitializeComponent();
                _product = product;

                if (_product != null)
                {
                    IdBox.Text = _product.Id.ToString();
                    IdBox.IsReadOnly = true;
                    NameBox.Text = _product.Name;
                    CategoryBox.Text = _product.Category;
                    ManufacturerBox.Text = _product.Manufacturer;
                    Title = "Редактирование товара";
                }
                else
                {
                    Title = "Добавление товара";
                }
            }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IdBox.Text) ||
                string.IsNullOrWhiteSpace(NameBox.Text) ||
                string.IsNullOrWhiteSpace(CategoryBox.Text) ||
                string.IsNullOrWhiteSpace(ManufacturerBox.Text))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (!int.TryParse(IdBox.Text, out int id))
            {
                MessageBox.Show("Код должен быть числом");
                return;
            }

            if (_product == null)
            {
                _product = new Product
                {
                    Id = id,
                    Name = NameBox.Text,
                    Category = CategoryBox.Text,
                    Manufacturer = ManufacturerBox.Text,
                    ImagePath = ImagePathBox.Text
                };
                _context.Products.Add(_product);
            }
            else
            {
                _product.Name = NameBox.Text;
                _product.Category = CategoryBox.Text;
                _product.Manufacturer = ManufacturerBox.Text;
                _product.ImagePath = ImagePathBox.Text;
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }


        private void CancelButton_Click(object sender, RoutedEventArgs e)
            {
                DialogResult = false;
                Close();
            }
        }
    }