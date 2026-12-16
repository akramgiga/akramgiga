namespace Alborsa.Alerts;

public enum AlertCondition { Above, Below, PercentChange }

public sealed record PriceAlert(Guid InstrumentId, AlertCondition Condition, decimal Threshold, bool IsEnabled);
