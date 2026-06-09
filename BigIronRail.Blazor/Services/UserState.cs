namespace BigIronRail.Blazor.Services
{
    public class UserState
    {

        // logged in user
        public int UserMasterId { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public int CompanyMasterId { get; set; }
        public string? CompanyName { get; set; } 
        public AccountTypes AccountType { get; set; }   
        public bool isUserActive { get; set; }
        public bool isCompanyActive { get; set; }
        public int DepartmentId { get; set; }


        public int SelectedCompanyId { get; set; }
        public int SelectedUserMasterId { get; set; }
        public string? SelectedUserName { get; set; }    
        public int SelectedCarMasterId { get; set; }    
        public int SelectedDepartmentId { get; set; }
 
    }

    public  enum AccountTypes
    {
        Undefined = 0,
        CompanyMaster = 1, 
        User = 2,
        ME = 3,
    }
}
