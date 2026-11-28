namespace AiDocumentManager.Api.Setup;

public static class PublicUrlResolver
{
    private const string PublicUrlKey = "App:PublicUrl";
    private const string AppServiceHostVariable = "WEBSITE_HOSTNAME";
    private const string ContainerAppNameVariable = "CONTAINER_APP_NAME";
    private const string ContainerAppDnsSuffixVariable = "CONTAINER_APP_ENV_DNS_SUFFIX";

    public static string Resolve(IConfiguration configuration)
    {
        var configured = configuration[PublicUrlKey];

        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured.Trim().TrimEnd('/');
        }

        var appServiceHost = configuration[AppServiceHostVariable];

        if (!string.IsNullOrWhiteSpace(appServiceHost))
        {
            return $"https://{appServiceHost}";
        }

        var containerAppName = configuration[ContainerAppNameVariable];
        var containerAppSuffix = configuration[ContainerAppDnsSuffixVariable];

        return string.IsNullOrWhiteSpace(containerAppName) || string.IsNullOrWhiteSpace(containerAppSuffix)
            ? string.Empty
            : $"https://{containerAppName}.{containerAppSuffix}";
    }
}
