using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects;

[Table("CarMaster", Schema = "bir")]
public class CarMaster
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CarMasterId { get; set; }
    public int CompanyMasterId { get; set; } = 0;
    public bool IsActive { get; set; }
    [MaxLength(10)]
    public string CarName { get; set; } = string.Empty;
    public int CarTypeId { get; set; } = 0;

    public DateTime DateBeginRecording { get; set; }
    public DateTime DateEndRecording { get; set; } 
    public bool IsSelected { get; set; } // Added for checkbox binding
    [NotMapped]
    public string? CompanyName { get; set; }

    public bool IsWatchList { get; set; } = false;
    public bool IsAddNew { get; set; } = false;
    public OwnershipType OwnershipType { get; set; }
    public int ContactId { get; set; } = 0;

    [MaxLength(100)]
    public string CarStatus  { get; set; } = "";
    [MaxLength(100)]
    public string LastProduct {get; set; } = string.Empty;
    [DefaultValue("SYSDATETIME()")]
    public DateTime? DateUpdated { get; set; } = DateTime.Now;
}

 public enum OwnershipType
{
    Leased = 0, 
    Owned = 1  
}

