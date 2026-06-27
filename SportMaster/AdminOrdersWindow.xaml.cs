using System.Collections.ObjectModel;
using System.Windows;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class AdminOrdersWindow : Window
{
    private readonly AppUser _user;
    private readonly OrderService _orderService = new();
    private readonly ObservableCollection<OrderListItem> _orders = [];

    public AdminOrdersWindow(AppUser user)
    {
        _user = user;
        InitializeComponent();
        Loaded += AdminOrdersWindow_Loaded;
    }

    private void AdminOrdersWindow_Loaded(object sender, RoutedEventArgs e)
    {
        OrdersGrid.ItemsSource = _orders;
        ReloadOrders();
    }

    private void ReloadOrders()
    {
        _orders.Clear();
        foreach (var item in _orderService.GetOrders())
        {
            _orders.Add(item);
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new AddEditOrderWindow();
        window.Owner = this;
        if (window.ShowDialog() == true)
        {
            ReloadOrders();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderListItem selected)
        {
            MessageBox.Show("Выберите заказ.", "SportMaster", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var window = new AddEditOrderWindow(selected.OrderId);
        window.Owner = this;
        if (window.ShowDialog() == true)
        {
            ReloadOrders();
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderListItem selected)
        {
            MessageBox.Show("Выберите заказ.", "SportMaster", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = MessageBox.Show(
            $"Удалить заказ №{selected.OrderId}?",
            "SportMaster",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _orderService.DeleteOrder(selected.OrderId);
            ReloadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "SportMaster", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
