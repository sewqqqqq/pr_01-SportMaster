using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class GuestPage : Page
{
    private readonly AppUser _user;
    private readonly ProductService _productService = new();
    private readonly ObservableCollection<ProductListItem> _products = [];

    public GuestPage(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Loaded += GuestPage_Loaded;
    }

    private void GuestPage_Loaded(object sender, RoutedEventArgs e)
    {
        ProductsList.ItemsSource = _products;
        ReloadProducts();
    }

    private void ReloadProducts()
    {
        var items = _productService.GetProducts(SearchBox.Text.Trim(), null, string.Empty);
        _products.Clear();
        foreach (var item in items)
        {
            _products.Add(item);
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ReloadProducts();

    private void OrdersButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new OrdersWindow(_user);
        window.Owner = Window.GetWindow(this);
        window.ShowDialog();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        (Window.GetWindow(this) as MainWindow)?.ReturnToAuth();
    }
}
