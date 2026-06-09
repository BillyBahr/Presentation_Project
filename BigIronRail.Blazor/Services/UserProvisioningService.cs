using BigIronRail.Blazor.BusinessObjects;
using BigIronRail.Blazor.Data;
using BigIronRail.Blazor.Data.Repository;
using Microsoft.EntityFrameworkCore;


namespace BigIronRail.Blazor.Services
{
    public interface IUserProvisioningService
    { 
        Task<int?> AddUserAndLinkUserAsync(string aspNetUserId, string email, int companyMaster);
        Task<int?> RegisterCompanyAndLinkUserAsync(string aspNetUserId, string email, string companyName, CompanyMaster.BillingPeriodTypes billingPeriodType, AccountTypes accountType);
        Task<int?> AddCarMasterAsync(CarMaster car);
    }
    public class UserProvisioningService : IUserProvisioningService
    {
        private readonly IRepository _repository;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<UserProvisioningService> _logger;

        public UserProvisioningService(IServiceScopeFactory scopeFactory, ILogger<UserProvisioningService> logger, IRepository repository)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _repository = repository;
        }

        public async Task<int?> RegisterCompanyAndLinkUserAsync(
            string aspNetUserId,
            string email,
            string companyName,
            CompanyMaster.BillingPeriodTypes billingPeriodType,
            AccountTypes accountType)
        {
            try
            {

                // add Exisitence test 

                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

                var userResults = await dbContext.UserMaster
                        .FirstOrDefaultAsync(u => u.UserName == email);
  
                //var userResults = await _repository.GetUserByUserNameAsync(email);
                if (userResults is not null && userResults.UserMasterId == 0)
                    return 0; 

                var companyResults = await dbContext.CompanyMaster
                   .FirstOrDefaultAsync(c => c.CompanyName == companyName);
                 
              //  var companyResults = await _repository.GetCompanyByCompanyNameAsync( companyName);
                if (companyResults is not null && companyResults.CompanyMasterId == 0)
                    return 0;
                  
                var company = new CompanyMaster
                {
                    CompanyName = companyName,
                    BillingPeriodType = billingPeriodType,
                    IsActive = true,
                    DateCreated = DateTime.Now,
                    DateUpdated = DateTime.Now
                };

                dbContext.CompanyMaster.Add(company);
                await dbContext.SaveChangesAsync();

                if (company.CompanyMasterId == 0)
                    return null;

                var userMaster = new UserMaster
                {
                    CompanyMasterId = company.CompanyMasterId,
                    UserName = email,
                    AspNetUserID = aspNetUserId,
                    AccountType = accountType,
                    IsActive = true,
                    DateCreated = DateTime.Now,
                    DateUpdated = DateTime.Now,
                    
                };

                dbContext.UserMaster.Add(userMaster);
                await dbContext.SaveChangesAsync();


                return company.CompanyMasterId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error provisioning company and user.");
                return null;
            }
        }
        public async Task<int?> AddUserAndLinkUserAsync(
            string aspNetUserId,
            string email,
            int companyMasterId)
        {
            try
            {

                // add Exisitence test 

                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

                var userResults = await dbContext.UserMaster
                        .FirstOrDefaultAsync(u => u.UserName == email);

                //var userResults = await _repository.GetUserByUserNameAsync(email);
                if (userResults is not null && userResults.UserMasterId == 0)
                    return 0;

                var userMaster = new UserMaster
                {
                    CompanyMasterId = companyMasterId,
                    UserName = email,
                    AspNetUserID = aspNetUserId,
                    AccountType = AccountTypes.User,
                    IsActive = true,
                    DateCreated = DateTime.Now,
                    DateUpdated = DateTime.Now,

                };

                dbContext.UserMaster.Add(userMaster);
                await dbContext.SaveChangesAsync();

                return userMaster.UserMasterId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error provisioning user.");
                return null;
            }
        }



        public async Task<int?> AddCarMasterAsync(CarMaster car)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();
                // await _repository.AddCarMasterAsync(car);  // assuming this exists

                dbContext.CarMaster.Add(car);
                await dbContext.SaveChangesAsync();
                return car.CarMasterId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error provisioning car.");
                return null;
            }
        }

    }
}
 
