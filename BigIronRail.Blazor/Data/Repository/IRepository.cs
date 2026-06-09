using BigIronRail.Blazor.BusinessObjects;
using BigIronRail.Blazor.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BigIronRail.Blazor.Data.Repository
{
    public interface IRepository
    {

        #region ASPUserMaster
        Task SetEmailConfirmed();
        Task<int> UpdateEmailConfirmedAsync(string email, bool isConfirmed);
        #endregion

        #region UserMaster
        int GetUserLastUserID();
        Task<UserState> GetUserByUserStateAsync(string email);
        Task<List<UserMaster>> GetAllUsersByCompanyIdAsync(int companyid);
        Task<UserMaster> GetUserByUserNameAsync(string UserName);
        Task<List<UserMaster>> GetAllUsersAsync();
        Task<UserMaster> GetUserByIdAsync(int userId);
        Task<UserMaster> AddUserAsync(UserMaster user);
        UserMaster AddUser(UserMaster user);
        Task<UserMaster> UpdateUserAsync(UserMaster user);
        Task ToggleActiveUser(int userId);
        #endregion

        #region CompanyMaster

        CompanyMaster GetCompanyById(int CompanyMasterId);
        Task<CompanyMaster> GetCompanyByCompanyNameAsync(string companyName);
        Task<List<CompanyMaster>> GetAllCompanysByCompanyIdAsync(int companyId);
        Task<List<CompanyMaster>> GetAllCompanysAsync();
        Task<CompanyMaster> GetCompanyByIdAsync(int CompanyMasterId);
        Task<CompanyMaster> AddCompanyAsync(CompanyMaster Company);
        CompanyMaster AddCompany(CompanyMaster Company);
        Task<CompanyMaster> UpdateCompanyAsync(CompanyMaster Company);
        Task ToggleActiveCompany(int CompanyMasterId);
        #endregion

        #region CarMaster

        Task<List<CarMaster>> GetAllCarsOnWatchListByCompany(int CompanyId);
        Task<List<CarType>> GetCarTypesAsync();
        Task<List<CarMaster>> GetAllCarMastersByCompanyIdAsync(int CompanyId);
        Task<List<CarMaster>> GetAllCarMastersAsync();
        Task<CarMaster> GetCarMasterByIdAsync(int CarMasterId);
        Task<CarMaster> AddCarMasterAsync(CarMaster CarMaster);
        CarMaster AddCarMaster(CarMaster CarMaster);
        Task<CarMaster> UpdateCarMasterAsync(CarMaster CarMaster);
        Task ToggleActiveCarMaster(int CarMasterId);
        #endregion

        #region FTPService

        Task<bool> GetFTPStatus();
        Task SetFTPStatus(bool Status);

        #endregion

        #region Sightings 
        Task<List<TransactionMaster>> GetAllSightingsByCompanyIdAsync(int companyId);
        Task<int> GetProcessedFileCountAsync();
        Task<List<SightingSummary>> GetGroupedCarSummariesAsync(int companyId);
        #endregion

        #region Create CLM  
        Task<int> InsertTransactionFromFileAsync(string filePath, int companyId);
        #endregion

        #region Departments
        Task<List<Department>> GetDepartmentsByCompanyIdAsync(int companyId);
        Task<Department> GetDepartmentByIdAsync(int departmentId);
        Task<Department> AddDepartmentAsync(Department department);
        Task<Department> UpdateDepartmentAsync(Department department);
        Task ToggleActiveDepartmentAsync(int departmentId);
        Task ToggleActiveDepartment(int departmentId);

        #endregion

        #region WatchList
        Task<List<CarMaster>> GetAllCarsOnWatchList();
        Task<int> RemoveFromWatchList(int CarMasterId);
        #endregion

    }
}
