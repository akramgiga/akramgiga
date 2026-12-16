using Alborsa.SharedKernel;

namespace Alborsa.MarketData;

public sealed class Instrument : Entity
{
    public required string Symbol { get; set; }
    public required string NameAr { get; set; }
    public required string Category { get; set; }
    public string? Unit { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal? LastPrice { get; set; }
    public decimal? ChangePercent { get; set; }
    public DateTimeOffset? PriceUpdatedAtUtc { get; set; }
}

public sealed record PriceSnapshot(
    string Symbol,
    string NameAr,
    string Category,
    string? Unit,
    decimal? LastPrice,
    decimal? ChangePercent,
    DateTimeOffset? UpdatedAtUtc);
