using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using AiDocumentManager.Api.Endpoints;
using AiDocumentManager.Api.ExceptionHandling;
using AiDocumentManager.Api.Mcp;
using AiDocumentManager.Api.OAuth;
using AiDocumentManager.Api.Processing;
using AiDocumentManager.Api.Security;
using AiDocumentManager.Api.Setup;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Application.DependencyInjection;
using AiDocumentManager.Application.Documents.UploadDocument;
using AiDocumentManager.Infrastructure.Agents;
using AiDocumentManager.Infrastructure.DependencyInjection;
using AiDocumentManager.Infrastructure.Email;
using AiDocumentManager.Infrastructure.Persistence;
using AiDocumentManager.Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;

const long MultipartOverheadInBytes = 1024 * 1024;
const string AnthropicSectionName = "Anthropic";
const string SendGridSectionName = "SendGrid";
const string DatabaseSectionName = "Database";
const string FileStorageSectionName = "FileStorage";
const string SendGridApiKeyVariable = "SENDGRID_API_KEY";
const string AnthropicApiKeyVariable = "ANTHROPIC_API_KEY";
const string RequireSecureCookiesKey = "Security:RequireSecureCookies";
const string AdminEmailKey = "Setup:AdminEmail";
const string KeysDirectoryKey = "DataProtection:KeysDirectory";
const string DefaultKeysDirectory = "keys";
const string HealthPath = "/healthz";
const string SinglePageFallbackPattern = "/{*path:regex(^(?!api/).*$)}";
const string SinglePageEntryFile = "index.html";
const int DefaultLoginAttemptsPerMinute = 10;
const string LoginAttemptsKey = "Security:LoginAttemptsPerMinute";

var builder = WebApplication.CreateBuilder(args);

var loginAttemptsPerMinute = builder.Configuration.GetValue(LoginAttemptsKey, DefaultLoginAttemptsPerMinute);
var requireSecureCookies = builder.Configuration.GetValue(RequireSecureCookiesKey, !builder.Environment.IsDevelopment());

var maximumRequestBytes = UploadLimits.MaximumFileSizeInBytes + MultipartOverheadInBytes;

var anthropicOptions = builder.Configuration.GetSection(AnthropicSectionName).Get<AnthropicOptions>() ?? new AnthropicOptions();
var sendGridOptions = builder.Configuration.GetSection(SendGridSectionName).Get<SendGridOptions>() ?? new SendGridOptions();
var databaseOptions = builder.Configuration.GetSection(DatabaseSectionName).Get<DatabaseOptions>() ?? new DatabaseOptions();
var fileStorageOptions = builder.Configuration.GetSection(FileStorageSectionName).Get<FileStorageOptions>() ?? new FileStorageOptions();
var adminEmail = builder.Configuration[AdminEmailKey] ?? string.Empty;
var publicUrl = PublicUrlResolver.Resolve(builder.Configuration);

if (!anthropicOptions.IsConfigured)
{
    anthropicOptions.ApiKey = Environment.GetEnvironmentVariable(AnthropicApiKeyVariable) ?? string.Empty;
}

if (string.IsNullOrWhiteSpace(sendGridOptions.ApiKey))
{
    sendGridOptions.ApiKey = Environment.GetEnvironmentVariable(SendGridApiKeyVariable) ?? string.Empty;
}

StartupChecks.RequireConfiguration(databaseOptions, fileStorageOptions, sendGridOptions, adminEmail, publicUrl, builder.Environment.IsDevelopment());

builder.Services.AddSingleton<IPublicBaseUrl>(provider => new PublicBaseUrl(publicUrl, provider.GetRequiredService<IHttpContextAccessor>()));
builder.Services.AddApplication();
builder.Services.AddInfrastructure(anthropicOptions, sendGridOptions, databaseOptions, fileStorageOptions);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<HttpCurrentUser>();
builder.Services.AddScoped<DocumentOwnerUser>();
builder.Services.AddScoped<ICurrentUser>(provider =>
    provider.GetRequiredService<DocumentOwnerUser>() is { IsActing: true } owner ? owner : provider.GetRequiredService<HttpCurrentUser>());
builder.Services.AddSingleton<DocumentProcessingSignal>();
builder.Services.AddSingleton<IDocumentProcessingSignal>(provider => provider.GetRequiredService<DocumentProcessingSignal>());
builder.Services.AddHostedService<DocumentProcessingWorker>();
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

var keysDirectory = builder.Configuration[KeysDirectoryKey] ?? DefaultKeysDirectory;

builder.Services
    .AddDataProtection()
    .SetApplicationName("ai-document-manager")
    .PersistKeysToFileSystem(new DirectoryInfo(Path.IsPathRooted(keysDirectory) ? keysDirectory : Path.Combine(builder.Environment.ContentRootPath, keysDirectory)));

builder.Services.AddAiDocumentManagerIdentity(requireSecureCookies);
builder.Services.AddAiDocumentManagerOAuth(publicUrl, requireSecureCookies);
builder.Services.AddScoped<ConnectedAppAccess>();
builder.Services.AddScoped<ConnectedAppIdentityFactory>();
builder.Services.AddScoped<ConnectedAppDirectory>();
builder.Services.AddAiDocumentManagerMcp(publicUrl);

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
await app.Services.SeedRolesAsync();
await app.Services.SeedClaudeClientsAsync();
await AdministratorInvitation.EnsureAsync(app.Services, adminEmail);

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
app.UseMiddleware<TwoFactorRequirementMiddleware>();

app.MapGet(HealthPath, () => Results.Ok(new { status = "healthy" })).AllowAnonymous();
app.MapSetupEndpoints();
app.MapAuthEndpoints();
app.MapOAuthEndpoints();
app.MapAccountEndpoints();
app.MapConnectedAppEndpoints();
app.MapAuditEndpoints();
app.MapSettingsEndpoints();
app.MapUserEndpoints();
app.MapFolderEndpoints();
app.MapDocumentEndpoints();
app.MapAssistantEndpoints();
app.MapMcp(OAuthServiceCollectionExtensions.McpPath).RequireAuthorization(McpServiceCollectionExtensions.PolicyName);

if (Directory.Exists(app.Environment.WebRootPath ?? string.Empty))
{
    app.MapFallbackToFile(SinglePageFallbackPattern, SinglePageEntryFile).AllowAnonymous();
}

app.Run();

public partial class Program;
