using BigIronRail.Blazor.Components;
using BigIronRail.Blazor.Components.Account;
using BigIronRail.Blazor.Data;
using BigIronRail.Blazor.Data.Repository;
using BigIronRail.Blazor.HelperClasses;
using BigIronRail.Blazor.Services;
using Blazorise;
using Blazorise.Bootstrap5;
using Blazorise.Icons.FontAwesome;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

// Clear default logging providers to avoid conflicts
builder.Logging.ClearProviders();
// Add NLog
builder.Host.UseNLog();



// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); 

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddSingleton<UserState>();
builder.Services.AddTransient<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
builder.Services.AddScoped<IUserProvisioningService, UserProvisioningService>();
builder.Services.AddScoped<FtpServiceController>();
builder.Services.AddSingleton<FtpMonitorService>();
builder.Services.AddSingleton<AppSettingsWriter>();
builder.Services.AddSingleton<FtpBackgroundService>();  
 
builder.Services.AddHostedService(sp => sp.GetRequiredService<FtpBackgroundService>()); // Important!

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Register Blazorise services(Core, Bootstrap, and FontAwesome)
builder.Services
    .AddBlazorise(options => options.Immediate = true)
    .AddBootstrap5Providers()   // Add Bootstrap styling
    .AddFontAwesomeIcons();    // Add FontAwesome icons (optional)


var connectionString = builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"];

builder.Services.AddDbContext<TheDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<TheDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();
  
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{

    app.Use(async (context, next) =>
    {
        // Serve static page for all non-static requests
        if (!context.Request.Path.StartsWithSegments("/_framework") &&
            !context.Request.Path.StartsWithSegments("/css") &&
            !context.Request.Path.StartsWithSegments("/js") &&
            !context.Request.Path.StartsWithSegments("/under-construction.html"))
        {
            context.Response.Redirect("/under-construction.html");
            return;
        }

        await next();
    });
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
