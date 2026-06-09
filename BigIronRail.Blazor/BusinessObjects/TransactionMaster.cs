using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects;

[Table("TransactionMaster", Schema = "bir")]
public class TransactionMaster
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int TransactionMasterId { get; set; }
    public int CompanyMasterId { get; set; }
    public int CarMasterId { get; set; }
    public string CarName { get; set; } = string.Empty;

    public DateTime? DateOfImport { get; set; } = DateTime.Now;


    [StringLength(6)]   // ymd
    public string? SightingDate { get; set; }

    [StringLength(4)] // hm
    public string? SightingTime { get; set; }

    [StringLength(28)]
    public string? SightingCode { get; set; }

    [StringLength(50)]
    public string? SightingCity { get; set; } = string.Empty;
    [StringLength(2)]
    public string? SightingState { get; set; } = string.Empty;

    [StringLength(1)]
    public string LoadEmpty { get; set; } = string.Empty;

    [StringLength(50)]
    public string Junction { get; set; } = string.Empty;

    [StringLength(6)]   // ymd
    public string? SendDate { get; set; }

    [StringLength(4)] // hm
    public string? SendTime { get; set; }

    [StringLength(50)]
    public string Road { get; set; } = string.Empty;

    [StringLength(50)]
    public string DestinationCity { get; set; } = string.Empty;

    [StringLength(2)]
    public string DestinationState { get; set; } = string.Empty;

    [StringLength(20)]
    public string ZipCode { get; set; } = string.Empty;

    [StringLength(6)]
    public string Src { get; set; } = string.Empty;

    [StringLength(6)]
    public string Flg { get; set; } = string.Empty;

    [StringLength(4)]
    public string FlatCarInit { get; set; } = string.Empty;

    [StringLength(6)]
    public string FlatCarNumber { get; set; } = string.Empty;

}

