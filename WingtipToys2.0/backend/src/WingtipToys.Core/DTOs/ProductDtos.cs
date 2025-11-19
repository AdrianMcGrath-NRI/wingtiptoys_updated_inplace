namespace WingtipToys.Core.DTOs;

public class ProductDto
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public double? UnitPrice { get; set; }
    public int? CategoryID { get; set; }
    public string? CategoryName { get; set; }
}

public class CreateProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public double? UnitPrice { get; set; }
    public int? CategoryID { get; set; }
}

public class UpdateProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public double? UnitPrice { get; set; }
    public int? CategoryID { get; set; }
}
