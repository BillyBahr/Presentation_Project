using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects;

[Table("FtpService", Schema = "bir")]
public class FTPService
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int FTPServiceId { get; set; }
    public bool Status { get; set; }
    
}

