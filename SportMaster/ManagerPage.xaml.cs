using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class ManagerPage : Page
{
    private readonly AppUser _user;
    private readonly ProductService _productService = new();
    private readonly ObservableCollection<ProductListItem> _products = [];

    public ManagerPage(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Loaded += ManagerPage_Loaded;
    }

    private void ManagerPage_Loaded(object sender, RoutedEventArgs e)
    {
        UserNameText.Text = _user.UserId == 0 ? "Гость" : _user.FullName;

        SortBox.ItemsSource = new[]
        {
            new { Key = string.Empty, Name = "Без сортировки" },
            new { Key = "qty_asc", Name = "По возрастанию" },
            new { Key = "qty_desc", Name = "По убыванию" }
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

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ReloadProducts();

    private void Filters_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded)
        {
            ReloadProducts();
        }
    }

    private void OrderButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AddEditOrderWindow(_user);
        window.Owner = Window.GetWindow(this);
        window.ShowDialog();
    }

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AdminOrdersWindow(_user);
        window.Owner = Window.GetWindow(this);
        window.ShowDialog();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        (Window.GetWindow(this) as MainWindow)?.ReturnToAuth();
    }
}
