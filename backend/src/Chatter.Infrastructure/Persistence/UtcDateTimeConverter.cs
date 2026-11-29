using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Chatter.Infrastructure.Persistence;

public static class UtcDateTimeConverter
{
    public static ValueConverter<DateTime, DateTime> Create()
    {
        return new ValueConverter<DateTime, DateTime>(
            local => local.ToUniversalTime(),
            stored => DateTime.SpecifyKind(stored, DateTimeKind.Utc));
    }
}
