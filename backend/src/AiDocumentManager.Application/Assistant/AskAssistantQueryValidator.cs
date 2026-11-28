using AiDocumentManager.Application.Abstractions;

namespace AiDocumentManager.Application.Assistant;

public sealed class AskAssistantQueryValidator : IValidator<AskAssistantQuery>
{
    public const int MaximumTurnCount = 20;
    public const int MaximumTurnLength = 4000;

    public IReadOnlyList<string> Validate(AskAssistantQuery request)
    {
        var errors = new List<string>();

        if (request.Conversation.Count == 0)
        {
            return ["A question is required."];
        }

        if (request.Conversation.Count > MaximumTurnCount)
        {
            errors.Add($"A conversation cannot have more than {MaximumTurnCount} messages.");
        }

        if (request.Conversation[^1].Role != ChatRole.User)
        {
            errors.Add("The last message must be from the user.");
        }

        if (request.Conversation.Any(turn => string.IsNullOrWhiteSpace(turn.Content)))
        {
            errors.Add("Messages cannot be empty.");
        }

        if (request.Conversation.Any(turn => turn.Content.Length > MaximumTurnLength))
        {
            errors.Add($"A message cannot be longer than {MaximumTurnLength} characters.");
        }

        return errors;
    }
}
