using System.ComponentModel.DataAnnotations;

namespace WingtipToys.Core.Entities;

public class CartItem
{
    [Key]
    [StringLength(128)]
    public string ItemId { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string CartId { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public DateTime DateCreated { get; set; }

    public int ProductId { get; set; }

    // Navigation property
    public virtual Product? Product { get; set; }
}
