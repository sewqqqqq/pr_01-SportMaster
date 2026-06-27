using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class AdminPage : Page
{
    private sealed record SortOption(string Key, string Name);

    private readonly AppUser _user;
    private readonly ProductService _productService = new();
    private readonly ObservableCollection<ProductListItem> _products = [];

    public AdminPage(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Loaded += AdminPage_Loaded;
    }

    private void AdminPage_Loaded(object sender, RoutedEventArgs e)
    {
        SortBox.ItemsSource = new[]
        {
            new SortOption(string.Empty, "Без сортировки"),
            new SortOption("qty_asc", "По возрастанию"),
            new SortOption("qty_desc", "По убыванию")
        };
        SortBox.SelectedIndex = 0;

        var supplierItems = new List<LookupItem> { new() { Id = 0, Name = "Все поставщики" } };
        supplierItems.AddRange(LookupService.GetSuppliers());
        SupplierBox.ItemsSource = supplierItems;
        SupplierBox.SelectedIndex = 0;

        ProductsList.ItemsSource = _products;
        ReloadProducts();
    }

    private void ReloadProducts()
    {
        int? supplierId = SupplierBox.SelectedItem is LookupItem supplier && supplier.Id != 0 ? supplier.Id : null;
        var sortKey = SortBox.SelectedValue as string ?? string.Empty;
        var items = _productService.GetProducts(SearchBox.Text.Trim(), supplierId, sortKey);
        _products.Clear();
        foreach (var item in items)
        {
            _products.Add(item);
        }
    }

    private void Filters_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
        {
            ReloadProducts();
        }
    }

    private void Filters_Changed(object sender, TextChangedEventArgs e)
    {
        ReloadProducts();
    }

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AdminOrdersWindow(_user);
        window.Owner = Window.GetWindow(this);
        window.ShowDialog();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AddEditProductWindow();
        window.Owner = Window.GetWindow(this);
        if (window.ShowDialog() == true)
        {
            ReloadProducts();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsList.SelectedItem is not ProductListItem selected)
        {
            MessageBox.Show("Выберите товар.", "SportMaster", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var window = new AddEditProductWindow(selected.ProductId);
        window.Owner = Window.GetWindow(this);
        if (window.ShowDialog() == true)
        {
            ReloadProducts();
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsList.SelectedItem is not ProductListItem selected)
        {
            MessageBox.Show("Выберите товар.", "SportMaster", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = MessageBox.Show($"Удалить товар \"{selected.Name}\"?", "SportMaster", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        _productService.DeleteProduct(selected.ProductId);
        ReloadProducts();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        (Window.GetWindow(this) as MainWindow)?.ReturnToAuth();
    }
}
