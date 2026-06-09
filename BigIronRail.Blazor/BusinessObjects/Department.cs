using System.ComponentModel.DataAnnotations.Schema;

namespace BigIronRail.Blazor.BusinessObjects
{
    [Table("Department", Schema = "bir")]
    public class Department
    {
        public int DepartmentId { get; set; }
        public int CompanyMasterId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime DateUpdated { get; set; }
        public bool IsSelected { get; set; } // For DataGrid checkbox
    }
}
