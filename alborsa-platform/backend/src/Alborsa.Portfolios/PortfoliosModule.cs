namespace Alborsa.Portfolios;

public sealed record Holding(Guid InstrumentId, decimal Quantity, decimal AverageCost);
