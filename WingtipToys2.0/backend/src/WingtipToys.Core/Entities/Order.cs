using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WingtipToys.Core.Entities;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; }

    [StringLength(256)]
    public string? Username { get; set; }

    [Required(ErrorMessage = "First Name is required")]
    [DisplayName("First Name")]
    [StringLength(160)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last Name is required")]
    [DisplayName("Last Name")]
    [StringLength(160)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(70)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(40)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required")]
    [StringLength(40)]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "Postal Code is required")]
    [DisplayName("Postal Code")]
    [StringLength(10)]
    public string PostalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required")]
    [StringLength(40)]
    public string Country { get; set; } = string.Empty;

    [StringLength(24)]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Email Address is required")]
    [DisplayName("Email Address")]
    [DataType(DataType.EmailAddress)]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [DisplayName("Total")]
    public decimal Total { get; set; }

    [StringLength(256)]
    public string? PaymentTransactionId { get; set; }

    [DisplayName("Payment Approved?")]
    public bool HasBeenShipped { get; set; }

    // Navigation property
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
