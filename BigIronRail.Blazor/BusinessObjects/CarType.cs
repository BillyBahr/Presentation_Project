using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects;

[Table("CarType", Schema = "mst")]
public class CarType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CarTypeId { get; set; }
   
    [MaxLength(100)]
    public string CarTypeDescription { get; set; } = string.Empty;
 
}

