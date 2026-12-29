using CarSavingsApp.Components;
using CarSavingsApp.Components.Account;
using CarSavingsApp.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CarSavingsApp.Models;
using CarSavingsApp.Services;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);
// Configure persistent encryption keys
var keyDirectory = Path.Combine(
    Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),
    "CarSavingsApp",
    "DataProtectionKeys");

Directory.CreateDirectory(keyDirectory);

var dataProtection = builder.Services.AddDataProtection()
    .SetApplicationName("CarSavingsApp")
    .PersistKeysToFileSystem(
        new DirectoryInfo(keyDirectory));

if (OperatingSystem.IsWindows())
{
    dataProtection.ProtectKeysWithDpapi();
}
else
{
    throw new PlatformNotSupportedException(
        "Configure secure key protection for this platform.");
}

// Register token encryption service
builder.Services.AddSingleton<TokenEncryptionService>();
// Register bank connection storage service
builder.Services.AddScoped<BankConnectionService>();

// Configure Plaid API settings
builder.Services.Configure<PlaidSettings>(
    builder.Configuration.GetSection("Plaid"));

// Register Plaid HTTP client
builder.Services.AddHttpClient<PlaidService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Plaid:BaseUrl"]
        ?? "https://sandbox.plaid.com");
});


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContextFactory<ApplicationDbContext>(
    options => options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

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
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

app.Run();
