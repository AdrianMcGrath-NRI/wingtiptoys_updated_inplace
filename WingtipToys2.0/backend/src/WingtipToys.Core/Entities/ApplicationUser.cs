using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WingtipToys.Core.Entities;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    public string? FirstName { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public DateTime? DateRegistered { get; set; }
}
