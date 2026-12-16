namespace Alborsa.Admin;

public sealed record AuditEvent(Guid ActorId, string Action, string Resource, string? ResourceId, DateTimeOffset OccurredAtUtc);
