using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using DocuVault.Api.Endpoints;
using DocuVault.Api.ExceptionHandling;
using DocuVault.Api.Security;
using DocuVault.Application.Abstractions;
using DocuVault.Application.DependencyInjection;
using DocuVault.Application.Documents.UploadDocument;
using DocuVault.Infrastructure.Agents;
using DocuVault.Infrastructure.DependencyInjection;
using DocuVault.Infrastructure.Email;
using DocuVault.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;

const long MultipartOverheadInBytes = 1024 * 1024;
const string DefaultDataDirectory = "App_Data";
const string AnthropicSectionName = "Anthropic";
const string BootstrapSectionName = "Bootstrap";
const string SendGridSectionName = "SendGrid";
const string SendGridApiKeyVariable = "SENDGRID_API_KEY";
const string AnthropicApiKeyVariable = "ANTHROPIC_API_KEY";
const string RequireSecureCookiesKey = "Security:RequireSecureCookies";
const string SessionCookieName = "docuvault.session";
const string KeysDirectoryName = "keys";
const string HealthPath = "/healthz";
const string SinglePageFallbackPattern = "/{*path:regex(^(?!api/).*$)}";
const string SinglePageEntryFile = "index.html";
const int DefaultLoginAttemptsPerMinute = 10;
const string LoginAttemptsKey = "Security:LoginAttemptsPerMinute";
const int SessionHours = 12;

var builder = WebApplication.CreateBuilder(args);

var loginAttemptsPerMinute = builder.Configuration.GetValue(LoginAttemptsKey, DefaultLoginAttemptsPerMinute);
var requireSecureCookies = builder.Configuration.GetValue(RequireSecureCookiesKey, !builder.Environment.IsDevelopment());

var dataDirectory = Path.IsPathRooted(builder.Configuration["DataDirectory"] ?? DefaultDataDirectory)
    ? builder.Configuration["DataDirectory"]!
    : Path.Combine(builder.Environment.ContentRootPath, builder.Configuration["DataDirectory"] ?? DefaultDataDirectory);
var maximumRequestBytes = UploadLimits.MaximumFileSizeInBytes + MultipartOverheadInBytes;

var anthropicOptions = builder.Configuration.GetSection(AnthropicSectionName).Get<AnthropicOptions>() ?? new AnthropicOptions();
var sendGridOptions = builder.Configuration.GetSection(SendGridSectionName).Get<SendGridOptions>() ?? new SendGridOptions();
var bootstrapOptions = builder.Configuration.GetSection(BootstrapSectionName).Get<BootstrapOptions>() ?? new BootstrapOptions();

if (!anthropicOptions.IsConfigured)
{
    anthropicOptions.ApiKey = Environment.GetEnvironmentVariable(AnthropicApiKeyVariable) ?? string.Empty;
}

if (string.IsNullOrWhiteSpace(sendGridOptions.ApiKey))
{
    sendGridOptions.ApiKey = Environment.GetEnvironmentVariable(SendGridApiKeyVariable) ?? string.Empty;
}

builder.Services.AddApplication();
builder.Services.AddInfrastructure(dataDirectory, anthropicOptions, sendGridOptions);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = maximumRequestBytes);
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false;
    options.Limits.MaxRequestBodySize = maximumRequestBytes;
});

builder.Services
    .AddDataProtection()
    .SetApplicationName("DocuVault")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(dataDirectory, KeysDirectoryName)));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = SessionCookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = requireSecureCookies ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(SessionHours);
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = UserSessionValidator.ValidateAsync;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;

            return Task.CompletedTask;
        };
        options.Events.OnRedirectToReturnUrl = _ => Task.CompletedTask;
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;

            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(AuthEndpoints.RateLimitPolicy, http =>
        RateLimitPartition.GetFixedWindowLimiter(
            http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = loginAttemptsPerMinute,
                Window = TimeSpan.FromMinutes(1)
            }));
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();
await app.Services.BootstrapAdministratorAsync(bootstrapOptions);

app.UseForwardedHeaders();
app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseSecurityHeaders();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseRequestedWithCheck();

app.MapGet(HealthPath, () => Results.Ok(new { status = "healthy" })).AllowAnonymous();
app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapFolderEndpoints();
app.MapDocumentEndpoints();
app.MapAssistantEndpoints();

if (Directory.Exists(app.Environment.WebRootPath ?? string.Empty))
{
    app.MapFallbackToFile(SinglePageFallbackPattern, SinglePageEntryFile).AllowAnonymous();
}

app.Run();

public partial class Program;
