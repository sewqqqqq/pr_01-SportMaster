using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace SportMaster.Models;

public sealed class OrderLineItem : INotifyPropertyChanged
{
    private int _quantity;

    public int ProductId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int UnitPrice { get; init; }
    public int Sale { get; init; }
    public string MeasurementName { get; init; } = string.Empty;
    public ImageSource? PhotoSource { get; init; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            var normalized = Math.Max(1, value);
            if (_quantity == normalized)
            {
                return;
            }

            _quantity = normalized;
            OnPropertyChanged();
            OnPropertyChanged(nameof(LineTotal));
            OnPropertyChanged(nameof(DiscountAmount));
        }
    }

    public decimal LineTotal => Math.Round(UnitPrice * Quantity * (100 - Sale) / 100m, 2, MidpointRounding.AwayFromZero);
    public decimal DiscountAmount => Math.Round(UnitPrice * Quantity - LineTotal, 2, MidpointRounding.AwayFromZero);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
