using System.Windows;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class AddEditProductWindow : Window
{
    private readonly ProductService _productService = new();
    private readonly int? _productId;
    private readonly List<LookupItem> _suppliers;

    public AddEditProductWindow(int? productId = null)
    {
        _productId = productId;
        InitializeComponent();

        _suppliers = LookupService.GetSuppliers();
        SupplierBox.ItemsSource = _suppliers;

        Loaded += AddEditProductWindow_Loaded;
    }

    private void AddEditProductWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (_productId is null)
        {
            if (_suppliers.Count > 0)
            {
                SupplierBox.SelectedIndex = 0;
            }

            return;
        }

        var product = _productService.GetProductById(_productId.Value);
        if (product is null)
        {
            MessageBox.Show("Товар не найден.", "SportMaster", MessageBoxButton.OK, MessageBoxImage.Warning);
            DialogResult = false;
            Close();
            return;
        }

        NameBox.Text = product.Name;
        DescriptionBox.Text = product.Description;
        PriceBox.Text = product.Price.ToString();
        QuantityBox.Text = product.Quantity.ToString();
        SupplierBox.SelectedValue = product.SupplierId;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            StatusText.Text = "Введите название.";
            return;
        }

        if (!int.TryParse(PriceBox.Text, out var price) || price < 0)
        {
            StatusText.Text = "Цена должна быть числом.";
            return;
        }

        if (!int.TryParse(QuantityBox.Text, out var quantity) || quantity < 0)
        {
            StatusText.Text = "Количество должно быть числом.";
            return;
        }

        if (SupplierBox.SelectedItem is not LookupItem supplier)
        {
            StatusText.Text = "Выберите поставщика.";
            return;
        }

        try
        {
            _productService.SaveProduct(
                _productId,
                NameBox.Text.Trim(),
                DescriptionBox.Text.Trim(),
                price,
                quantity,
                supplier.Id);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            StatusText.Text = ex.Message;
        }
    }
}
