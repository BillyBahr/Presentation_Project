using BigIronRail.Blazor.BusinessObjects;
using BigIronRail.Blazor.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace BigIronRail.Blazor.Data.Repository
{
    public class Repository : IRepository
    {
        private readonly IServiceScopeFactory _scopeFactory;
        public readonly TheDbContext _context;

        public Repository(TheDbContext applicationDbContext, IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
            _context = applicationDbContext;
        }

        #region ASPUserMaster

        public Task SetEmailConfirmed()
        {
            // Placeholder required by interface
            return Task.CompletedTask;
        }

        public async Task<int> UpdateEmailConfirmedAsync(string email, bool isConfirmed)
        {
            try
            {
                const string sqlQuery =
                    "UPDATE AspNetUsers SET EmailConfirmed = @EmailConfirmed WHERE Email = @Email";

                var rowsAffected = await _context.Database.ExecuteSqlRawAsync(
                    sqlQuery,
                    new SqlParameter("@EmailConfirmed", isConfirmed),
                    new SqlParameter("@Email", email));

                return rowsAffected > 0 ? 0 : 9;
            }
            catch
            {
                return 9;
            }
        }

        #endregion

        #region Test Stuff

        public int GetUserLastUserID()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var result = dbContext.UserMaster
                .OrderByDescending(u => u.UserMasterId)
                .FirstOrDefault();

            return result?.UserMasterId ?? 0;
        }

        #endregion

        #region UserMaster

        public async Task<UserState> GetUserByUserStateAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new UserState();

            var user = await _context.UserMaster
                .Where(u => u.UserName == email)
                .Join(
                    _context.CompanyMaster,
                    user => user.CompanyMasterId,
                    company => company.CompanyMasterId,
                    (user, company) => new UserState
                    {
                        UserMasterId = user.UserMasterId,
                        UserName = user.UserName,
                        CompanyMasterId = company.CompanyMasterId,
                        CompanyName = company.CompanyName,
                        AccountType = user.AccountType,
                        isCompanyActive = company.IsActive,
                        isUserActive = user.IsActive
                    })
                .FirstOrDefaultAsync();

            return user ?? new UserState();
        }

        public async Task<List<UserMaster>> GetAllUsersByCompanyIdAsync(int companyid)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.UserMaster
                .AsNoTracking()
                .Where(u => u.CompanyMasterId == companyid)
                .ToListAsync();
        }

        public async Task<List<UserMaster>> GetAllUsersAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.UserMaster
                .AsNoTracking()
                .OrderBy(u => u.CompanyMasterId)
                .ToListAsync();
        }

        public async Task<UserMaster> GetUserByUserNameAsync(string UserName)
        {
            if (string.IsNullOrWhiteSpace(UserName))
                return new UserMaster();

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var result = await dbContext.UserMaster
                .FirstOrDefaultAsync(u => u.UserName == UserName);

            return result ?? new UserMaster();
        }

        public async Task<UserMaster> GetUserByIdAsync(int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var result = await dbContext.UserMaster
                .FirstOrDefaultAsync(u => u.UserMasterId == userId);

            return result ?? new UserMaster();
        }

        public async Task<UserMaster> AddUserAsync(UserMaster user)
        {
            user.DateCreated = DateTime.Now;
            user.DateUpdated = DateTime.Now;

            _context.UserMaster.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public UserMaster AddUser(UserMaster user)
        {
            user.DateCreated = DateTime.Now;
            user.DateUpdated = DateTime.Now;

            _context.UserMaster.Add(user);
            _context.SaveChanges();

            return user;
        }

        public async Task<UserMaster> UpdateUserAsync(UserMaster user)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var existingUser = await dbContext.UserMaster
                .FirstOrDefaultAsync(u => u.UserMasterId == user.UserMasterId);

            if (existingUser == null)
                throw new KeyNotFoundException("User not found.");

            existingUser.CompanyMasterId = user.CompanyMasterId;
            existingUser.AspNetUserID = user.AspNetUserID;
            existingUser.UserName = user.UserName;
            existingUser.IsActive = user.IsActive;
            existingUser.DateUpdated = DateTime.Now;

            await dbContext.SaveChangesAsync();
            return existingUser;
        }

        public async Task ToggleActiveUser(int userId)
        {
            var user = await _context.UserMaster
                .FirstOrDefaultAsync(u => u.UserMasterId == userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
        }

        #endregion

        #region CompanyMaster

        public async Task<List<CompanyMaster>> GetAllCompanysAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CompanyMaster
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<CompanyMaster>> GetAllCompanysByCompanyIdAsync(int companyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CompanyMaster
                .AsNoTracking()
                .Where(c => c.CompanyMasterId == companyId)
                .ToListAsync();
        }

        public CompanyMaster GetCompanyById(int CompanyMasterId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var result = dbContext.CompanyMaster
                .FirstOrDefault(c => c.CompanyMasterId == CompanyMasterId);

            return result ?? new CompanyMaster();
        }

        public async Task<CompanyMaster> GetCompanyByIdAsync(int CompanyMasterId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var result = await dbContext.CompanyMaster
                .FirstOrDefaultAsync(c => c.CompanyMasterId == CompanyMasterId);

            return result ?? new CompanyMaster();
        }

        public async Task<CompanyMaster> GetCompanyByCompanyNameAsync(string companyName)
        {
            var result = await _context.CompanyMaster
                .FirstOrDefaultAsync(c => c.CompanyName == companyName);

            return result ?? new CompanyMaster();
        }

        public CompanyMaster AddCompany(CompanyMaster Company)
        {
            Company.DateCreated = DateTime.Now;
            Company.DateUpdated = DateTime.Now;

            _context.CompanyMaster.Add(Company);
            _context.SaveChanges();

            return Company;
        }

        public async Task<CompanyMaster> AddCompanyAsync(CompanyMaster Company)
        {
            Company.DateCreated = DateTime.Now;
            Company.DateUpdated = DateTime.Now;

            _context.CompanyMaster.Add(Company);
            await _context.SaveChangesAsync();

            return Company;
        }

        public async Task<CompanyMaster> UpdateCompanyAsync(CompanyMaster Company)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

                var existingCompany = await dbContext.CompanyMaster
                    .FirstOrDefaultAsync(c => c.CompanyMasterId == Company.CompanyMasterId);

                if (existingCompany == null)
                    throw new KeyNotFoundException("Company not found.");

                existingCompany.CompanyName = Company.CompanyName;
                existingCompany.IsActive = Company.IsActive;
                existingCompany.LegalName = Company.LegalName;
                existingCompany.Website = Company.Website;

                existingCompany.Address1 = Company.Address1;
                existingCompany.Address2 = Company.Address2;
                existingCompany.City = Company.City;
                existingCompany.State = Company.State;
                existingCompany.ZipCode = Company.ZipCode;

                existingCompany.ContactName = Company.ContactName;
                existingCompany.Telephone = Company.Telephone;
                existingCompany.Fax = Company.Fax;
                existingCompany.Email = Company.Email;

                existingCompany.ContractExpireDate = Company.ContractExpireDate;
                existingCompany.BillingStartDate = Company.BillingStartDate;
                existingCompany.BillingPeriodType = Company.BillingPeriodType;
                existingCompany.LastPaidDate = Company.LastPaidDate;

                existingCompany.IsTrackByDepartment = Company.IsTrackByDepartment;
                existingCompany.IsTrackByOrder = Company.IsTrackByOrder;
                existingCompany.IsTrackByProduct = Company.IsTrackByProduct;
                existingCompany.DateUpdated = DateTime.Now;

                await dbContext.SaveChangesAsync();
                return existingCompany;
            }
            catch
            {
                return new CompanyMaster();
            }
        }

        public async Task ToggleActiveCompany(int CompanyMasterId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var company = await dbContext.CompanyMaster
                .FirstOrDefaultAsync(c => c.CompanyMasterId == CompanyMasterId);

            if (company == null)
                throw new KeyNotFoundException("Company not found.");

            company.IsActive = !company.IsActive;
            await dbContext.SaveChangesAsync();
        }

        #endregion

        #region CarMaster

        public async Task<List<CarType>> GetCarTypesAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CarType
                .AsNoTracking()
                .OrderBy(x => x.CarTypeDescription)
                .ToListAsync();
        }

        public async Task<List<CarMaster>> GetAllCarMastersAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CarMaster
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<CarMaster>> GetAllCarMastersByCompanyIdAsync(int CompanyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CarMaster
                .AsNoTracking()
                .Where(c => c.CompanyMasterId == CompanyId)
                .ToListAsync();
        }

        public async Task<List<CarMaster>> GetAllCarsOnWatchListByCompany(int CompanyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CarMaster
                .AsNoTracking()
                .Where(c => c.CompanyMasterId == CompanyId && c.IsWatchList)
                .ToListAsync();
        }

        public async Task<CarMaster> GetCarMasterByIdAsync(int CarMasterId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var result = await dbContext.CarMaster
                .FirstOrDefaultAsync(c => c.CarMasterId == CarMasterId);

            return result ?? new CarMaster();
        }

        public CarMaster AddCarMaster(CarMaster CarMaster)
        {
            _context.CarMaster.Add(CarMaster);
            _context.SaveChanges();

            return CarMaster;
        }

        public async Task<CarMaster> AddCarMasterAsync(CarMaster CarMaster)
        {
            _context.CarMaster.Add(CarMaster);
            await _context.SaveChangesAsync();

            return CarMaster;
        }

        public async Task<CarMaster> UpdateCarMasterAsync(CarMaster CarMaster)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

                var existingCarMaster = await dbContext.CarMaster
                    .FirstOrDefaultAsync(c => c.CarMasterId == CarMaster.CarMasterId);

                if (existingCarMaster == null)
                    throw new KeyNotFoundException("CarMaster not found.");

                existingCarMaster.CarName = CarMaster.CarName;
                existingCarMaster.DateBeginRecording = CarMaster.DateBeginRecording;
                existingCarMaster.DateEndRecording = CarMaster.DateEndRecording;
                existingCarMaster.IsActive = CarMaster.IsActive;
                existingCarMaster.CarTypeId = CarMaster.CarTypeId;
                existingCarMaster.IsWatchList = CarMaster.IsWatchList;
                existingCarMaster.IsAddNew = CarMaster.IsAddNew;
                existingCarMaster.OwnershipType = CarMaster.OwnershipType;
                existingCarMaster.ContactId = CarMaster.ContactId;
                existingCarMaster.LastProduct = CarMaster.LastProduct;
                existingCarMaster.CarStatus = CarMaster.CarStatus;
                existingCarMaster.DateUpdated = DateTime.Now;

                await dbContext.SaveChangesAsync();
                return existingCarMaster;
            }
            catch
            {
                return new CarMaster();
            }
        }

        public async Task ToggleActiveCarMaster(int CarMasterId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var carMaster = await dbContext.CarMaster
                .FirstOrDefaultAsync(c => c.CarMasterId == CarMasterId);

            if (carMaster == null)
                throw new KeyNotFoundException("CarMaster not found.");

            carMaster.IsActive = !carMaster.IsActive;
            await dbContext.SaveChangesAsync();
        }

        #endregion

        #region FTPStatus

        public async Task<int> GetProcessedFileCountAsync()
        {
            return await Task.FromResult(1);
        }

        public async Task<bool> GetFTPStatus()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var ftpService = await dbContext.FTPService
                .FirstOrDefaultAsync(f => f.FTPServiceId == 0);

            return ftpService?.Status ?? false;
        }

        public async Task SetFTPStatus(bool Status)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var ftpService = await dbContext.FTPService
                .FirstOrDefaultAsync(f => f.FTPServiceId == 0);

            if (ftpService == null)
                return;

            ftpService.Status = Status;
            await dbContext.SaveChangesAsync();
        }

        #endregion

        #region Sightings

        public async Task<List<SightingSummary>> GetGroupedCarSummariesAsync(int companyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var allSightings = await dbContext.TransactionMaster
                .AsNoTracking()
                .Where(c => c.CompanyMasterId == companyId)
                .ToListAsync();

            return allSightings
                .GroupBy(s => s.CarMasterId)
                .Select(g => new SightingSummary
                {
                    CarMasterId = g.Key,
                    CarName = g.First().CarName,
                    LastSightingDate = g.Max(x =>
                        !string.IsNullOrWhiteSpace(x.SightingDate)
                            ? DateTime.ParseExact(x.SightingDate, "yyMMdd", CultureInfo.InvariantCulture)
                            : DateTime.MinValue),
                    LastSightingTimeFormatted = FormatTime(
                        g.OrderByDescending(x => (x.SightingDate ?? string.Empty) + (x.SightingTime ?? string.Empty))
                         .First()
                         .SightingTime),
                    Details = g.OrderByDescending(x => (x.SightingDate ?? string.Empty) + (x.SightingTime ?? string.Empty))
                        .Select(x => new SightingDetail
                        {
                            SightingDateFormatted = FormatDate(x.SightingDate),
                            SightingTimeFormatted = FormatTime(x.SightingTime),
                            LoadEmpty = x.LoadEmpty,
                            SightingCity = x.SightingCity ?? string.Empty,
                            SightingState = x.SightingState ?? string.Empty,
                            Road = x.Road,
                            DestinationCity = x.DestinationCity,
                            DestinationState = x.DestinationState
                        })
                        .ToList()
                })
                .ToList();
        }

        public async Task<List<TransactionMaster>> GetAllSightingsByCompanyIdAsync(int companyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.TransactionMaster
                .AsNoTracking()
                .Where(c => c.CompanyMasterId == companyId)
                .OrderBy(x => x.SendDate)
                .ToListAsync();
        }

        private string FormatDate(string? yymmdd)
        {
            if (DateTime.TryParseExact(
                    yymmdd,
                    "yyMMdd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var dt))
            {
                return dt.ToString("MM/dd/yy");
            }

            return string.Empty;
        }

        private string FormatTime(string? hhmm)
        {
            if (!string.IsNullOrWhiteSpace(hhmm) && hhmm.Length == 4)
            {
                return $"{hhmm.Substring(0, 2)}:{hhmm.Substring(2, 2)}";
            }

            return string.Empty;
        }

        #endregion

        #region Create CLM

        public async Task<int> InsertTransactionFromFileAsync(string filePath, int companyId)
        {
            try
            {
                var lines = await File.ReadAllLinesAsync(filePath);
                var transactionList = new List<TransactionMaster>();

                foreach (var line in lines)
                {
                    var fields = line.Split(',');
                    if (fields.Length < 5)
                        continue;

                    var carInit = fields[0].Trim();
                    var carNumber = fields[1].Trim();
                    var fullCarId = carInit + carNumber;

                    var carMaster = await _context.CarMaster
                        .FirstOrDefaultAsync(cm => cm.CarName == fullCarId);

                    if (carMaster == null)
                    {
                        carMaster = new CarMaster
                        {
                            CarName = fullCarId,
                            CompanyMasterId = companyId,
                            IsActive = true,
                            DateBeginRecording = DateTime.Now,
                            DateEndRecording = DateTime.Now.AddYears(5),
                            IsAddNew = true
                        };

                        _context.CarMaster.Add(carMaster);
                        await _context.SaveChangesAsync();
                    }

                    var transaction = new TransactionMaster
                    {
                        CompanyMasterId = companyId,
                        CarMasterId = carMaster.CarMasterId,
                        CarName = carMaster.CarName,
                        SightingDate = fields[2].Trim(),
                        SightingTime = fields[3].Trim(),
                        SightingCode = fields[4].Trim(),
                        SightingCity = fields.ElementAtOrDefault(5)?.Trim() ?? string.Empty,
                        SightingState = fields.ElementAtOrDefault(6)?.Trim() ?? string.Empty,
                        LoadEmpty = fields.ElementAtOrDefault(7)?.Trim() ?? string.Empty,
                        Junction = fields.ElementAtOrDefault(8)?.Trim() ?? string.Empty,
                        SendDate = fields.ElementAtOrDefault(9)?.Trim() ?? string.Empty,
                        SendTime = fields.ElementAtOrDefault(10)?.Trim() ?? string.Empty,
                        Road = fields.ElementAtOrDefault(11)?.Trim() ?? string.Empty,
                        DestinationCity = fields.ElementAtOrDefault(12)?.Trim() ?? string.Empty,
                        DestinationState = fields.ElementAtOrDefault(13)?.Trim() ?? string.Empty,
                        ZipCode = fields.ElementAtOrDefault(14)?.Trim() ?? string.Empty,
                        Src = fields.ElementAtOrDefault(15)?.Trim() ?? string.Empty,
                        Flg = fields.ElementAtOrDefault(16)?.Trim() ?? string.Empty,
                        FlatCarInit = carInit,
                        FlatCarNumber = carNumber
                    };

                    transactionList.Add(transaction);
                }

                await _context.TransactionMaster.AddRangeAsync(transactionList);
                await _context.SaveChangesAsync();

                return transactionList.Count;
            }
            catch
            {
                return -1;
            }
        }

        #endregion

        #region Department

        public async Task<List<Department>> GetDepartmentsByCompanyIdAsync(int companyId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.Department
                .AsNoTracking()
                .Where(d => d.CompanyMasterId == companyId)
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();
        }

        public async Task<Department> GetDepartmentByIdAsync(int departmentId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var department = await dbContext.Department
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);

            return department ?? new Department();
        }

        public async Task<Department> AddDepartmentAsync(Department department)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            department.DateUpdated = DateTime.Now;
            dbContext.Department.Add(department);
            await dbContext.SaveChangesAsync();

            return department;
        }

        public async Task<Department> UpdateDepartmentAsync(Department department)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var existingDept = await dbContext.Department
                .FirstOrDefaultAsync(d => d.DepartmentId == department.DepartmentId);

            if (existingDept == null)
                throw new KeyNotFoundException("Department not found.");

            existingDept.DepartmentName = department.DepartmentName;
            existingDept.IsActive = department.IsActive;
            existingDept.DateUpdated = DateTime.Now;

            await dbContext.SaveChangesAsync();
            return existingDept;
        }

        public async Task ToggleActiveDepartmentAsync(int departmentId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            var department = await dbContext.Department
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId);

            if (department == null)
                throw new KeyNotFoundException("Department not found.");

            department.IsActive = !department.IsActive;
            department.DateUpdated = DateTime.Now;

            await dbContext.SaveChangesAsync();
        }

        public Task ToggleActiveDepartment(int departmentId)
        {
            return ToggleActiveDepartmentAsync(departmentId);
        }

        #endregion

        #region WatchList

        public async Task<List<CarMaster>> GetAllCarsOnWatchList()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

            return await dbContext.CarMaster
                .AsNoTracking()
                .Where(c => c.IsWatchList || c.IsAddNew)
                .ToListAsync();
        }

        public async Task<int> RemoveFromWatchList(int CarMasterId)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TheDbContext>();

                var existingCarMaster = await dbContext.CarMaster
                    .FirstOrDefaultAsync(c => c.CarMasterId == CarMasterId);

                if (existingCarMaster == null)
                    throw new KeyNotFoundException("Car Master not found.");

                existingCarMaster.IsAddNew = false;
                await dbContext.SaveChangesAsync();
                ;
                return 0;
            }
            catch
            {
                return 9;
            }
        }

        #endregion
    }
}