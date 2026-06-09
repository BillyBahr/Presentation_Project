using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects;

[Table("ClmFtp", Schema = "bir")]
public class ClmFtp
{
    // format D Destination


    [StringLength(4)]
    public string CarInit { get; set; } = string.Empty;
    [StringLength(6)]

    public string CarNumber { get; set; } = string.Empty;
    // GATX12345,LIN,1,2025-07-18,10:00,DEP,LINDEN NJ,LOAD,1
    [StringLength(6)]   // ymd
    public string? SightingDate { get; set; }

    [StringLength(4)] // hm
    public string? SightingTime { get; set; }
    [StringLength(2)]
    public string? SightingCode { get; set; }

    [StringLength(10)]
    public string? SightingCity { get; set; } = string.Empty;
    [StringLength(2)]
    public string? SightingState { get; set; } = string.Empty;

    [StringLength(1)]
    public string LoadEmpty { get; set; } = string.Empty;

    [StringLength(6)]
    public string Junction { get; set; } = string.Empty;

    [StringLength(6)]   // ymd
    public string? SendDate { get; set; }

    [StringLength(4)] // hm
    public string? SendTime { get; set; }

    [StringLength(4)]
    public string Road { get; set; } = string.Empty;

    [StringLength(8)]
    public string DestinationCity { get; set; } = string.Empty;

    [StringLength(2)]
    public string DestinationState { get; set; } = string.Empty;

    [StringLength(20)]
    public string ZipCode { get; set; } = string.Empty;

    [StringLength(1)]
    public string Src { get; set; } = string.Empty;

    [StringLength(1)]
    public string Flg { get; set; } = string.Empty;

    //[StringLength(4)]
    //public string FlatCarInit { get; set; } = string.Empty;

    //[StringLength(6)]
    //public string FlatCarNumber { get; set; } = string.Empty;

}






