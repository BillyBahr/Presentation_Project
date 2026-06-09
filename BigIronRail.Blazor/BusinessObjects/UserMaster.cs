
using BigIronRail.Blazor.Services;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace BigIronRail.Blazor.BusinessObjects;


[Table("UserMaster", Schema = "bir")]
public class UserMaster  
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserMasterId { get; set; }

    [Required(ErrorMessage = "Company ID is required.")]
    public int CompanyMasterId { get; set; }

    [Required(ErrorMessage = "ASP.NET User ID is required.")]
    [MaxLength(450, ErrorMessage = "ASP.NET User ID cannot exceed 450 characters.")]
    public string AspNetUserID { get; set; } = string.Empty;

    [Required(ErrorMessage = "User name is required.")]
    [MaxLength(256, ErrorMessage = "User name cannot exceed 256 characters.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Active status is required.")]
    public bool IsActive { get; set; } = true;

    [Required(ErrorMessage = "Creation date is required.")]
    public DateTime DateCreated { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Update date is required.")]
    public DateTime DateUpdated { get; set; } = DateTime.Now;
    public bool IsSelected { get; set; } // Added for checkbox binding

    public AccountTypes AccountType { get; set; }

    #region transient Data
    public string? CompanyName { get; set; }


    #endregion
}
