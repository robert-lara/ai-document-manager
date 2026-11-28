namespace DocuVault.Application.Documents;

public sealed record DocumentDownloadDto(Stream Content, string FileName, string MediaType);
