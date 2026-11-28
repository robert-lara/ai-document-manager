using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AiDocumentManager.Infrastructure.Persistence.Configurations;

internal sealed class NullableUtcDateTimeConversion : ValueConverter<DateTime?, DateTime?>
{
    public static readonly NullableUtcDateTimeConversion Instance = new();

    private NullableUtcDateTimeConversion()
        : base(
            dateTime => dateTime,
            dateTime => dateTime.HasValue ? DateTime.SpecifyKind(dateTime.Value, DateTimeKind.Utc) : dateTime)
    {
    }
}
