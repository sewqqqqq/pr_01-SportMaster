using System.Collections.ObjectModel;
using System.Windows;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class OrdersWindow : Window
{
    private readonly AppUser _user;
    private readonly OrderService _orderService = new();
    private readonly ObservableCollection<OrderListItem> _orders = [];

    public OrdersWindow(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Loaded += OrdersWindow_Loaded;
    }

    private void OrdersWindow_Loaded(object sender, RoutedEventArgs e)
    {
        OrdersGrid.ItemsSource = _orders;
        ReloadOrders();
    }

    private void ReloadOrders()
    {
        var items = _user.RoleId == 3 ? _orderService.GetOrders(_user.UserId) : _orderService.GetOrders();
        _orders.Clear();
        foreach (var item in items)
        {
            _orders.Add(item);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
