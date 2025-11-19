namespace WingtipToys.Core.DTOs;

public class CartItemDto
{
    public string ItemId { get; set; } = string.Empty;
    public string CartId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public double? UnitPrice { get; set; }
    public int Quantity { get; set; }
    public double Total => (UnitPrice ?? 0) * Quantity;
}

public class AddToCartDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    public int Quantity { get; set; }
}

public class CartDto
{
    public string CartId { get; set; } = string.Empty;
    public List<CartItemDto> Items { get; set; } = new();
    public decimal Total => (decimal)Items.Sum(i => i.Total);
    public int ItemCount => Items.Sum(i => i.Quantity);
}
