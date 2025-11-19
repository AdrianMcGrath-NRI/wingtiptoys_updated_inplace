using System.ComponentModel.DataAnnotations;

namespace WingtipToys.Core.Entities;

public class Product
{
    [Key]
    public int ProductID { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Name")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(10000)]
    [Display(Name = "Product Description")]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ImagePath { get; set; }

    [Display(Name = "Price")]
    public double? UnitPrice { get; set; }

    public int? CategoryID { get; set; }

    // Navigation property
    public virtual Category? Category { get; set; }
}
