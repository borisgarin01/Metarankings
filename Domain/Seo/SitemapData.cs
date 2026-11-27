namespace Domain.Seo;

/// <summary>
/// Идентификаторы опубликованных сущностей, из которых собирается sitemap.xml.
/// Хранится только то, что нужно для URL: без имён, рейтингов и связанных коллекций.
/// </summary>
public sealed record SitemapData
{
    public IReadOnlyList<long> GameIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> MovieIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> GameGenreIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> MovieGenreIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> PlatformIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> DeveloperIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> PublisherIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> LocalizationIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> GameCollectionIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> MovieCollectionIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> GameReviewIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<long> MovieReviewIds { get; init; } = Array.Empty<long>();

    public IReadOnlyList<SitemapNewsEntry> News { get; init; } = Array.Empty<SitemapNewsEntry>();
}

/// <summary>
/// Новость в карте сайта: единственная сущность с датой, пригодной для &lt;lastmod&gt;.
/// </summary>
public sealed record SitemapNewsEntry(long Id, DateTime PublishTimestamp);