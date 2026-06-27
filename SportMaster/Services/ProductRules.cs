namespace SportMaster.Services;

public static class ProductRules
{
    public static bool IsProductNameValid(string? name)
        => !string.IsNullOrWhiteSpace(name);

    public static bool IsPriceValid(int price)
        => price >= 0;

    public static bool IsQuantityValid(int quantity)
        => quantity > 0;

    public static bool IsDiscountValid(int discount)
        => discount >= 0 && discount <= 100;

    public static bool IsArticleUnique(IEnumerable<string> existingArticles, string article)
        => !existingArticles.Any(existing => string.Equals(existing, article, StringComparison.OrdinalIgnoreCase));

    public static bool CanReserveStock(int availableQuantity, int requestedQuantity)
        => requestedQuantity > 0 && requestedQuantity <= availableQuantity;

    public static decimal CalculateFinalPrice(int price, int discount)
    {
        if (!IsPriceValid(price))
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        if (!IsDiscountValid(discount))
        {
            throw new ArgumentOutOfRangeException(nameof(discount));
        }

        return Math.Round(price * (100 - discount) / 100m, 2, MidpointRounding.AwayFromZero);
    }

    public static decimal CalculateLineTotal(int price, int quantity, int discount)
    {
        if (!IsQuantityValid(quantity))
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        return CalculateFinalPrice(price, discount) * quantity;
    }

    public static decimal CalculateOrderTotal(IEnumerable<(int Price, int Quantity, int Discount)> lines)
        => lines.Sum(line => CalculateLineTotal(line.Price, line.Quantity, line.Discount));

    public static List<string> SearchProductsByName(IEnumerable<string> productNames, string query)
    {
        query = query?.Trim() ?? string.Empty;
        if (query.Length == 0)
        {
            return productNames.ToList();
        }

        return productNames
            .Where(name => name.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
