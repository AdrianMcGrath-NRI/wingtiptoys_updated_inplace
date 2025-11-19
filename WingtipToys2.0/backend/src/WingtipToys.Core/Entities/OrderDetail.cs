using System.ComponentModel.DataAnnotations;

namespace WingtipToys.Core.Entities;

public class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    [StringLength(256)]
    public string? Username { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public double? UnitPrice { get; set; }

    // Navigation properties
    public virtual Order? Order { get; set; }
    public virtual Product? Product { get; set; }
}
