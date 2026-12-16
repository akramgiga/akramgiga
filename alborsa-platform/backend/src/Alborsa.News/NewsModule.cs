namespace Alborsa.News;

public sealed record NewsArticle(string Source, string Title, string Url, DateTimeOffset PublishedAtUtc);
