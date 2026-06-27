namespace SportMaster.Models;

public sealed class OrderReceiptInfo
{
    public int OrderId { get; init; }
    public DateTime OrderDate { get; init; }
    public DateTime DeliveryDate { get; init; }
    public int Code { get; init; }
    public string ClientName { get; init; } = string.Empty;
    public string PickUpAddress { get; init; } = string.Empty;
    public string StatusName { get; init; } = string.Empty;
    public List<OrderLineItem> Items { get; init; } = [];

    public decimal Total => Items.Sum(item => item.LineTotal);
    public decimal Discount => Items.Sum(item => item.DiscountAmount);
}
