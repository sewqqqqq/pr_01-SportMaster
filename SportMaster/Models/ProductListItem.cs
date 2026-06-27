using System.Windows.Media;

namespace SportMaster.Models;

public sealed class ProductListItem
{
    public int ProductId { get; init; }
    public int ProductNameId { get; init; }
    public string ArticleId { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int Price { get; init; }
    public int Quantity { get; init; }
    public int SupplierId { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public string ProducerName { get; init; } = string.Empty;
    public string CategoryName { get; init; } = string.Empty;
    public string MeasurementName { get; init; } = string.Empty;
    public int Sale { get; init; }
    public ImageSource? PhotoSource { get; init; }
}
