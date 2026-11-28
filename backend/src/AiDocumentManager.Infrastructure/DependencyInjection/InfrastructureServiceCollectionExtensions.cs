using Anthropic;
using AiDocumentManager.Application.Abstractions;
using AiDocumentManager.Infrastructure.Agents;
using AiDocumentManager.Infrastructure.Email;
using AiDocumentManager.Infrastructure.Extraction;
using AiDocumentManager.Infrastructure.Persistence;
using AiDocumentManager.Infrastructure.Persistence.Readers;
using AiDocumentManager.Infrastructure.Persistence.Repositories;
using AiDocumentManager.Infrastructure.Search;
using AiDocumentManager.Infrastructure.Security;
using AiDocumentManager.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AiDocumentManager.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        AnthropicOptions anthropicOptions,
        SendGridOptions sendGridOptions,
        DatabaseOptions databaseOptions,
        FileStorageOptions fileStorageOptions)
    {
        if (string.IsNullOrWhiteSpace(databaseOptions.ConnectionString))
        {
            throw new InvalidOperationException("Database:ConnectionString is required.");
        }

        services.AddDbContext<AiDocumentManagerDbContext>(builder => builder.UseSqlServer(databaseOptions.ConnectionString));
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IFolderRepository, FolderRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IFolderReader, FolderReader>();
        services.AddScoped<IDocumentReader, DocumentReader>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddScoped<IUserDirectory, UserDirectory>();
        services.AddScoped<IAuditLog, AuditLog>();
        services.AddScoped<IDocumentProcessingQueue, DocumentProcessingQueue>();
        services.AddScoped<FileDeletionQueue>();
        services.AddScoped<IFileDeletionQueue>(provider => provider.GetRequiredService<FileDeletionQueue>());
        services.AddScoped<ITransactionRunner, TransactionRunner>();
        services.AddSingleton<FileCleanupSignal>();
        services.AddSingleton<IFileCleanupSignal>(provider => provider.GetRequiredService<FileCleanupSignal>());
        services.AddHostedService<FileCleanupWorker>();
        services.AddScoped<IAuditReader, AuditReader>();
        services.AddScoped<ISecurityPolicyRepository, SecurityPolicyRepository>();
        services.AddScoped<IDocumentGrantRepository, DocumentGrantRepository>();
        services.AddScoped<IDocumentAccess, DocumentAccess>();
        services.AddSingleton<IInvitationTokenService, InvitationTokenService>();
        services.AddScoped<IDocumentSearch, DocumentSearch>();
        services.AddSingleton<IDocumentFileStore>(
            new AzureBlobDocumentFileStore(BlobContainerFactory.Create(fileStorageOptions, fileStorageOptions.ContainerName)));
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
            services.AddSingleton<IPasswordResetEmailSender, DisabledPasswordResetEmailSender>();

            return;
        }

        services.AddSingleton(options);
        services.AddSingleton<HttpClient>();
        services.AddSingleton<SendGridMailClient>();
        services.AddSingleton<IInvitationEmailSender, SendGridInvitationEmailSender>();
        services.AddSingleton<IPasswordResetEmailSender, SendGridPasswordResetEmailSender>();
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
