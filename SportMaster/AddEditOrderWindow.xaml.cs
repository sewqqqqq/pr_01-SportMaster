using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SportMaster.Models;
using SportMaster.Services;

namespace SportMaster;

public partial class AddEditOrderWindow : Window
{
    private readonly AppUser? _user;
    private readonly bool _clientMode;
    private readonly int? _orderId;
    private readonly OrderService _orderService = new();
    private readonly ProductService _productService = new();
    private readonly ObservableCollection<OrderLineItem> _items = [];
    private readonly ObservableCollection<ProductListItem> _products = [];
    private readonly List<LookupItem> _statuses;
    private readonly List<LookupItem> _users;
    private readonly List<LookupItem> _pickupPoints;

    public AddEditOrderWindow()
        : this((AppUser?)null, null, true)
    {
    }

    public AddEditOrderWindow(int? orderId)
        : this((AppUser?)null, orderId, true)
    {
    }

    public AddEditOrderWindow(AppUser user)
        : this(user, null, true)
    {
    }

    public AddEditOrderWindow(AppUser user, int? orderId)
        : this((AppUser?)user, orderId, true)
    {
    }

    private AddEditOrderWindow(AppUser? user, int? orderId, bool _)
    {
        _user = user;
        _clientMode = user?.RoleId == 3;
        _orderId = orderId;
        InitializeComponent();
        _items.CollectionChanged += Items_CollectionChanged;

        _statuses = LookupService.GetStatuses();
        _users = LookupService.GetUsers();
        _pickupPoints = LookupService.GetPickUpPoints();

        Loaded += AddEditOrderWindow_Loaded;
    }

    private void AddEditOrderWindow_Loaded(object sender, RoutedEventArgs e)
    {
        ItemsGrid.ItemsSource = _items;
        ProductBox.ItemsSource = _products;
        StatusBox.ItemsSource = _statuses;
        UserBox.ItemsSource = _users;
        PickUpBox.ItemsSource = _pickupPoints;

        if (_clientMode)
        {
            ServicePanel.Visibility = Visibility.Collapsed;
            UserBox.Visibility = Visibility.Collapsed;
            StatusBox.Visibility = Visibility.Collapsed;
        }
        else
        {
            ClientLabel.Text = "Ответственный пользователь";
            ClientValue.Text = _user is null ? "Администрирование заказа" : _user.FullName;
            if (_user is null)
            {
                ClientLabel.Text = "Окно заказа";
                ClientValue.Text = "Создание или редактирование";
            }
        }

        var selectedUser = _user is not null ? _user.FullName : "Не выбран";
        ClientValue.Text = _clientMode && _user is not null ? _user.FullName : selectedUser;

        OrderDateBox.Text = DateTime.Today.ToString("dd.MM.yyyy");
        CodeBox.Text = Random.Shared.Next(1000, 10000).ToString();

        var allProducts = _productService.GetProducts(string.Empty, null, string.Empty)
            .Where(product => product.Quantity > 0)
            .ToList();

        _products.Clear();
        foreach (var product in allProducts)
        {
            _products.Add(product);
        }

        if (_statuses.Count > 0)
        {
            StatusBox.SelectedIndex = 0;
        }

        if (_users.Count > 0)
        {
            UserBox.SelectedIndex = 0;
        }

        if (_pickupPoints.Count > 0)
        {
            PickUpBox.SelectedIndex = 0;
        }

        if (_clientMode && _user is not null)
        {
            ClientValue.Text = _user.FullName;
        }

        if (_orderId is not null)
        {
            if (!LoadExistingOrder(_orderId.Value))
            {
                return;
            }
        }

        UpdateSummary();
        UpdatePickupText();
    }

    private bool LoadExistingOrder(int orderId)
    {
        var receipt = _orderService.GetOrderReceipt(orderId);
        if (receipt is null)
        {
            MessageBox.Show("Заказ не найден.", "SportMaster", MessageBoxButton.OK, MessageBoxImage.Warning);
            DialogResult = false;
            Close();
            return false;
        }

        OrderDateBox.Text = receipt.OrderDate.ToString("dd.MM.yyyy");
        CodeBox.Text = receipt.Code.ToString();

        var order = _orderService.GetOrderById(orderId);
        if (order is not null)
        {
            StatusBox.SelectedValue = order.StatusId;
            UserBox.SelectedValue = order.UserId;
            PickUpBox.SelectedValue = order.PickUpId;
            ClientValue.Text = order.UserName;
        }

        _items.Clear();
        foreach (var item in receipt.Items)
        {
            _items.Add(item);
        }

        return true;
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (ProductBox.SelectedItem is not ProductListItem selectedProduct)
        {
            StatusText.Text = "Выберите товар.";
            return;
        }

        if (!int.TryParse(NewQuantityBox.Text, out var quantity) || quantity <= 0)
        {
            StatusText.Text = "Количество должно быть положительным числом.";
            return;
        }

        var existing = _items.FirstOrDefault(item => item.ProductId == selectedProduct.ProductId);
        if (existing is null)
        {
            _items.Add(new OrderLineItem
            {
                ProductId = selectedProduct.ProductId,
                Name = selectedProduct.Name,
                Description = selectedProduct.Description,
                UnitPrice = selectedProduct.Price,
                Sale = selectedProduct.Sale,
                Quantity = quantity,
                MeasurementName = selectedProduct.MeasurementName,
                PhotoSource = selectedProduct.PhotoSource
            });
        }
        else
        {
            existing.Quantity += quantity;
        }

        StatusText.Text = string.Empty;
        NewQuantityBox.Text = "1";
        UpdateSummary();
    }

    private void DeleteItem_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.DataContext is not OrderLineItem item)
        {
            return;
        }

        _items.Remove(item);
        UpdateSummary();
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!DateTime.TryParse(OrderDateBox.Text, out var orderDate))
        {
            StatusText.Text = "Введите дату заказа в формате дд.мм.гггг.";
            return;
        }

        if (!int.TryParse(CodeBox.Text, out var code) || code < 0)
        {
            StatusText.Text = "Код получения должен быть числом.";
            return;
        }

        if (_items.Count == 0)
        {
            StatusText.Text = "Добавьте хотя бы один товар в заказ.";
            return;
        }

        var userId = _clientMode && _user is not null
            ? _user.UserId
            : UserBox.SelectedItem is LookupItem user ? user.Id : 0;

        if (userId <= 0)
        {
            StatusText.Text = "Выберите пользователя.";
            return;
        }

        if (PickUpBox.SelectedItem is not LookupItem pickUpPoint)
        {
            StatusText.Text = "Выберите пункт выдачи.";
            return;
        }

        if (StatusBox.SelectedItem is not LookupItem status)
        {
            StatusText.Text = "Выберите статус заказа.";
            return;
        }

        try
        {
            var savedOrderId = _orderService.SaveOrder(
                _orderId,
                orderDate,
                code,
                status.Id,
                userId,
                pickUpPoint.Id,
                _items.ToList());

            var receipt = _orderService.GetOrderReceipt(savedOrderId);
            if (receipt is null)
            {
                throw new InvalidOperationException("Не удалось сформировать талон заказа.");
            }

            var receiptWindow = new OrderReceiptWindow(receipt)
            {
                Owner = this
            };

            Hide();
            receiptWindow.ShowDialog();
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void PickUpBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdatePickupText();
    }

    private void UpdateSummary()
    {
        var total = _items.Sum(item => item.LineTotal);
        var discount = _items.Sum(item => item.DiscountAmount);
        TotalText.Text = $"Итого: {total:0.00} руб.";
        DiscountText.Text = $"Скидка: {discount:0.00} руб.";
    }

    private void UpdatePickupText()
    {
        if (PickUpBox.SelectedItem is LookupItem pickupPoint)
        {
            PickUpText.Text = $"Пункт выдачи: {pickupPoint.Name}";
            DeliveryValue.Text = "3 дня";
            return;
        }

        PickUpText.Text = "Пункт выдачи: -";
    }

    private void Items_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (var item in e.OldItems.OfType<OrderLineItem>())
            {
                item.PropertyChanged -= OrderItem_PropertyChanged;
            }
        }

        if (e.NewItems is not null)
        {
            foreach (var item in e.NewItems.OfType<OrderLineItem>())
            {
                item.PropertyChanged += OrderItem_PropertyChanged;
            }
        }

        UpdateSummary();
    }

    private void OrderItem_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(OrderLineItem.Quantity) or nameof(OrderLineItem.LineTotal) or nameof(OrderLineItem.DiscountAmount))
        {
            UpdateSummary();
        }
    }
}
