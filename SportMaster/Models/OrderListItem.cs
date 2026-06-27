namespace SportMaster.Models;

public sealed class OrderListItem
{
    public int OrderId { get; init; }
    public DateTime OrderDate { get; init; }
    public DateTime DeliveryDate { get; init; }
    public int PickUpId { get; init; }
    public string PickUpAddress { get; init; } = string.Empty;
    public int UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public int Code { get; init; }
    public int StatusId { get; init; }
    public string StatusName { get; init; } = string.Empty;
}
