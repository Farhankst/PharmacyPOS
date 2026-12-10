using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Application.Interfaces;
using PharmacyPOS.Application.Services;
using PharmacyPOS.Web.Components;
using PharmacyPOS.Web.Components.Account;
using PharmacyPOS.Web.Data;
using PharmacyPOS.Web.Endpoints;
using PharmacyPOS.Web.Security;
using ProductDbContext = PharmacyPOS.Infrastructure.Data.ApplicationDbContext;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection is required.");

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddScoped<BusinessAuditContext>();
builder.Services.AddScoped<CircuitConnectionInfo>();
builder.Services.AddScoped<Microsoft.AspNetCore.Components.Server.Circuits.CircuitHandler, AuditCircuitHandler>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(connection));
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ProductDbContext>());
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connection));

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
}).AddIdentityCookies();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    options.User.RequireUniqueEmail = false; // Email is optional for username-based staff accounts.
    // Accounts are provisioned by an administrator; no public registration or email verification.
    options.SignIn.RequireConfirmedAccount = false;
    // Temporary simple passwords only for local development.
    var development = builder.Environment.IsDevelopment();
    options.Password.RequiredLength = development ? 6 : 12;
    options.Password.RequireDigit = !development;
    options.Password.RequireLowercase = !development;
    options.Password.RequireUppercase = !development;
    options.Password.RequireNonAlphanumeric = !development;
    options.Password.RequiredUniqueChars = 1;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    options.ValidationInterval = TimeSpan.Zero);
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Events.OnSigningIn = async context =>
    {
        var path = context.HttpContext.Request.Path;
        if (context.Principal != null &&
            (path == "/Account/Login" || path == "/Account/LoginWith2fa" || path == "/Account/LoginWithRecoveryCode"))
        {
            var method = path == "/Account/LoginWith2fa" ? "Authenticator" :
                path == "/Account/LoginWithRecoveryCode" ? "Recovery code" : "Password or passkey";
            await context.HttpContext.RequestServices.GetRequiredService<AuditWriter>()
                .SecurityAsync(AuditActor.From(context.Principal, context.HttpContext), "Login", "Success", method);
        }
    };
});
builder.Services.AddAuthorization(options =>
{
    foreach (var permission in AccessPolicies.ProductPermissions)
        options.AddPolicy(permission, policy => policy.RequireAuthenticatedUser()
            .AddRequirements(new PermissionRequirement(permission)));
});

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorization>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<AuthorizedProductService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<AuditedProductOperations>();
builder.Services.AddSingleton<AuditWriter>();

var app = builder.Build();

// Explicit one-time provisioning; apply the Identity migration before enabling this.
if (app.Configuration.GetValue<bool>("IdentityBootstrap:Enabled"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await IdentityBootstrap.InitializeAsync(scope.ServiceProvider, app.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.Use(async (context, next) =>
{
    await next(context);
    var audit = context.RequestServices.GetRequiredService<AuditWriter>();
    var actor = AuditActor.From(context.User, context);
    if (context.Request.Path.StartsWithSegments("/api") &&
        (context.Response.StatusCode == 401 || context.Response.StatusCode == 403))
        await audit.SecurityAsync(AuditActor.From(context.User, context, "API"),
            "AccessDenied", "Denied", "Protected API request rejected");

    // Static account pages are excluded from interactive routing. Only log their GET requests.
    // Interactive workspace page visits are logged after render by ActivityPageTracker.
    if (HttpMethods.IsGet(context.Request.Method) && context.Response.StatusCode == 200 &&
        context.Request.Path.StartsWithSegments("/Account") &&
        ActivityPageCatalog.Find(context.Request.Path.Value) is { } page)
        await audit.ActivityAsync(actor, page.Module, "PageView", detail: page.Description);
});
app.UseAuthorization();
app.UseAntiforgery();

app.MapProductEndpoints();
app.MapAdditionalIdentityEndpoints();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
