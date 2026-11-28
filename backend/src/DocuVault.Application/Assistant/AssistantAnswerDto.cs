namespace DocuVault.Application.Assistant;

public sealed record AssistantAnswerDto(string Answer, IReadOnlyList<AssistantSourceDto> Sources);
