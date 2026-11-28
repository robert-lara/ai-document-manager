using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class UtcDateTimeConversion : ValueConverter<DateTime, DateTime>
{
    public static readonly UtcDateTimeConversion Instance = new();

    private UtcDateTimeConversion()
        : base(
            dateTime => dateTime,
            dateTime => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc))
    {
    }
}
