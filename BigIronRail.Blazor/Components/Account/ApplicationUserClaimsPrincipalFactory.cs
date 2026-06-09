using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using BigIronRail.Blazor.Data;
using BigIronRail.Blazor.Data.Repository;


namespace BigIronRail.Blazor.Components.Account
{
    public class ApplicationUserClaimsPrincipalFactory
     : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>
    {
        private readonly IRepository _repository;

        public ApplicationUserClaimsPrincipalFactory(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor,
            IRepository repository)
            : base(userManager, roleManager, optionsAccessor)
        {
            _repository = repository;
        }

     
    }
}
