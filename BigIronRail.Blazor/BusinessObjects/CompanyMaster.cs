
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects;

[Table("CompanyMaster", Schema = "bir")]
public class CompanyMaster
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CompanyMasterId { get; set; }

    [DefaultValue(true)]
    public bool  IsActive { get; set; } = true;

    [StringLength(255)]
    public string? CompanyName { get; set; } = string.Empty;

    [StringLength(255)]
    public string LegalName { get; set; } = string.Empty;

    [StringLength(255)]
    public string Website { get; set; } = string.Empty;

    [StringLength(255)]
    public string Address1 { get; set; } = string.Empty;

    [StringLength(255)]
    public string Address2 { get; set; } = string.Empty;

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [StringLength(50)]
    public string State { get; set; } = string.Empty;

    [StringLength(20)]
    public string ZipCode { get; set; } = string.Empty;

    [StringLength(255)]
    public string ContactName { get; set; } = string.Empty;

    [StringLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [StringLength(20)]
    public string Fax { get; set; } = string.Empty;

    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    public DateTime? ContractExpireDate { get; set; }

    public DateTime? BillingStartDate { get; set; }

    [StringLength(1)]
    [RegularExpression("^[MQASY]$", ErrorMessage = "BillingPeriodType must be M, Q, S, or A")]
    public BillingPeriodTypes BillingPeriodType { get; set; }  

    public DateTime? LastPaidDate { get; set; }

    [DefaultValue("SYSDATETIME()")]
    public DateTime? DateCreated { get; set; } = DateTime.Now;

    [DefaultValue("SYSDATETIME()")]
    public DateTime? DateUpdated { get; set; } = DateTime.Now;
    public bool IsSelected { get; set; } // Added for checkbox binding
    public bool IsTrackByDepartment { get; set; } = false;
    public bool IsTrackByOrder { get; set; } = false;
    public bool IsTrackByProduct { get; set; } = false;


    public enum BillingPeriodTypes
    {
        Annual = 0,
        SemiAnnual = 1,
        Quarterly = 2,
        Monthly = 3
    }
}