using Anthropic;
using DocuVault.Application.Abstractions;
using DocuVault.Infrastructure.Agents;
using DocuVault.Infrastructure.Email;
using DocuVault.Infrastructure.Extraction;
using DocuVault.Infrastructure.Persistence;
using DocuVault.Infrastructure.Persistence.Readers;
using DocuVault.Infrastructure.Persistence.Repositories;
using DocuVault.Infrastructure.Search;
using DocuVault.Infrastructure.Security;
using DocuVault.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DocuVault.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    private const string DatabaseFileName = "docuvault.db";
    private const string FilesDirectoryName = "files";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string dataDirectory,
        AnthropicOptions anthropicOptions,
        SendGridOptions sendGridOptions)
    {
        Directory.CreateDirectory(dataDirectory);

        services.AddDbContext<DocuVaultDbContext>(options =>
            options.UseSqlite($"Data Source={Path.Combine(dataDirectory, DatabaseFileName)}"));
        services.Configure<DocumentStorageOptions>(options =>
            options.RootDirectory = Path.Combine(dataDirectory, FilesDirectoryName));

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IFolderRepository, FolderRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IFolderReader, FolderReader>();
        services.AddScoped<IDocumentReader, DocumentReader>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddScoped<IDocumentGrantRepository, DocumentGrantRepository>();
        services.AddScoped<IDocumentAccess, DocumentAccess>();
        services.AddSingleton<IPasswordHasher, AspNetPasswordHasher>();
        services.AddSingleton<IInvitationTokenService, InvitationTokenService>();
        services.AddScoped<IDocumentSearch, DocumentSearch>();
        services.AddSingleton<IDocumentFileStore, LocalDocumentFileStore>();
        AddTextExtraction(services);
        AddAgents(services, anthropicOptions);
        AddEmail(services, sendGridOptions);

        return services;
    }

    private static void AddTextExtraction(IServiceCollection services)
    {
        services.AddSingleton<ITextExtractionStrategy, PlainTextExtractionStrategy>();
        services.AddSingleton<ITextExtractionStrategy, PdfExtractionStrategy>();
        services.AddSingleton<ITextExtractionStrategy, DocxExtractionStrategy>();
        services.AddSingleton<ITextExtractionStrategy, LegacyDocExtractionStrategy>();
        services.AddSingleton<IDocumentTextExtractor, DocumentTextExtractor>();
    }

    private static void AddEmail(IServiceCollection services, SendGridOptions options)
    {
        if (!options.IsConfigured)
        {
            services.AddSingleton<IInvitationEmailSender, DisabledInvitationEmailSender>();

            return;
        }

        services.AddSingleton(options);
        services.AddSingleton<HttpClient>();
        services.AddSingleton<IInvitationEmailSender, SendGridInvitationEmailSender>();
    }

    private static void AddAgents(IServiceCollection services, AnthropicOptions options)
    {
        if (!options.IsConfigured)
        {
            services.AddSingleton<IScannedPdfReader, DisabledScannedPdfReader>();
            services.AddSingleton<IDocumentSummarizer, DisabledDocumentSummarizer>();
            services.AddSingleton<IFolderSuggester, DisabledFolderSuggester>();
            services.AddSingleton<IDocumentAssistant, DisabledDocumentAssistant>();

            return;
        }

        services.AddSingleton(options);
        services.AddSingleton<IAnthropicClient>(new AnthropicClient { ApiKey = options.ApiKey });
        services.AddSingleton<ClaudeAgentFactory>();
        services.AddSingleton<IScannedPdfReader, ClaudeScannedPdfReader>();
        services.AddScoped<IDocumentSummarizer, ClaudeDocumentSummarizer>();
        services.AddScoped<IFolderSuggester, ClaudeFolderSuggester>();
        services.AddScoped<IDocumentAssistant, ClaudeDocumentAssistant>();
    }
}
