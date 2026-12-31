using PixLedger.Application.Abstractions;

namespace PixLedger.UnitTests.Fakes;

internal sealed class FixedClock : IClock
{
    public DateTimeOffset UtcNow { get; } = new(2026, 12, 31, 12, 0, 0, TimeSpan.Zero);
}
