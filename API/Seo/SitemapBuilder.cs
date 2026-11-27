using Domain.Seo;

namespace API.Seo;

/// <summary>
/// Собирает плоский список URL карты сайта: сначала разделы, затем страницы сущностей.
/// Порядок детерминирован (Id по возрастанию), чтобы ответ не зависел от плана запроса в БД.
/// </summary>
public static class SitemapBuilder
{
    /// <summary>
    /// Публичные маршруты BlazorClient без параметров. Служебные разделы
    /// (/admin, /auth, /api, /chat, /search, страницы редактирования отзывов) сюда не входят.
    /// </summary>
    private static readonly (string Path, string ChangeFrequency, double Priority)[] StaticPages =
    [
        ("/", SitemapChangeFrequency.Daily, 1.0),

        ("/games/best-games", SitemapChangeFrequency.Daily, 0.9),
        ("/games/new-games", SitemapChangeFrequency.Daily, 0.9),
        ("/games/releases-dates", SitemapChangeFrequency.Daily, 0.8),
        ("/games/most-waiting-games", SitemapChangeFrequency.Weekly, 0.8),
        ("/games/collections", SitemapChangeFrequency.Weekly, 0.7),

        ("/movies/best-movies", SitemapChangeFrequency.Daily, 0.9),
        ("/movies/new-movies", SitemapChangeFrequency.Daily, 0.9),
        ("/movies/coming-soon", SitemapChangeFrequency.Daily, 0.8),
        ("/movies/most-waiting-movies", SitemapChangeFrequency.Weekly, 0.8),
        ("/movies/meta/movies", SitemapChangeFrequency.Weekly, 0.8),
        ("/movies/collections", SitemapChangeFrequency.Weekly, 0.7),
        ("/movies/movies-studios/movies-studios-list", SitemapChangeFrequency.Monthly, 0.5),

        ("/collections", SitemapChangeFrequency.Weekly, 0.7),
        ("/news", SitemapChangeFrequency.Daily, 0.8),

        ("/user-reviews", SitemapChangeFrequency.Weekly, 0.6),
        ("/user-reviews/games", SitemapChangeFrequency.Weekly, 0.7),
        ("/user-reviews/movies", SitemapChangeFrequency.Weekly, 0.7),

        ("/about", SitemapChangeFrequency.Monthly, 0.4),
        ("/contact", SitemapChangeFrequency.Monthly, 0.3),
        ("/add", SitemapChangeFrequency.Monthly, 0.3),
        ("/privacy-policy", SitemapChangeFrequency.Yearly, 0.2),
        ("/user-agreement", SitemapChangeFrequency.Yearly, 0.2)
    ];

    public static IReadOnlyList<SitemapEntry> Build(string baseUrl, SitemapData data)
    {
        string siteUrl = baseUrl.TrimEnd('/');

        List<SitemapEntry> entries = new(StaticPages.Length + CountEntityUrls(data));

        foreach ((string path, string changeFrequency, double priority) in StaticPages)
            entries.Add(CreateEntry(siteUrl, path, changeFrequency, priority));

        // Карточки: главный контент сайта, выше всего в иерархии приоритетов.
        AddIds(entries, siteUrl, "/games/details/", data.GameIds, SitemapChangeFrequency.Weekly, 0.8);
        AddIds(entries, siteUrl, "/movies/details/", data.MovieIds, SitemapChangeFrequency.Weekly, 0.8);

        // Справочники и подборки, по которым строятся списки.
        AddIds(entries, siteUrl, "/games/genres/", data.GameGenreIds, SitemapChangeFrequency.Weekly, 0.7);
        AddIds(entries, siteUrl, "/movies/genres/", data.MovieGenreIds, SitemapChangeFrequency.Weekly, 0.7);
        AddIds(entries, siteUrl, "/platforms/", data.PlatformIds, SitemapChangeFrequency.Weekly, 0.6);
        AddIds(entries, siteUrl, "/publishers/", data.PublisherIds, SitemapChangeFrequency.Weekly, 0.6);
        AddIds(entries, siteUrl, "/developers/", data.DeveloperIds, SitemapChangeFrequency.Weekly, 0.6);
        AddIds(entries, siteUrl, "/localizations/", data.LocalizationIds, SitemapChangeFrequency.Monthly, 0.5);
        AddIds(entries, siteUrl, "/games/collections/", data.GameCollectionIds, SitemapChangeFrequency.Monthly, 0.6);
        AddIds(entries, siteUrl, "/movies/collections/", data.MovieCollectionIds, SitemapChangeFrequency.Monthly, 0.6);

        // Новости: единственный раздел с датой публикации, поэтому только здесь есть <lastmod>.
        foreach (SitemapNewsEntry news in data.News)
            entries.Add(new SitemapEntry
            {
                Url = $"{siteUrl}/news/{news.Id}",
                ChangeFrequency = SitemapChangeFrequency.Monthly,
                Priority = 0.6,
                LastModified = news.PublishTimestamp
            });

        AddIds(entries, siteUrl, "/user-reviews/games/", data.GameReviewIds, SitemapChangeFrequency.Monthly, 0.5);
        AddIds(entries, siteUrl, "/user-reviews/movies/", data.MovieReviewIds, SitemapChangeFrequency.Monthly, 0.5);

        return entries;
    }

    private static SitemapEntry CreateEntry(string siteUrl, string path, string changeFrequency, double priority) =>
        new()
        {
            Url = siteUrl + path,
            ChangeFrequency = changeFrequency,
            Priority = priority
        };

    private static void AddIds(
        List<SitemapEntry> entries,
        string siteUrl,
        string pathPrefix,
        IReadOnlyList<long> ids,
        string changeFrequency,
        double priority)
    {
        foreach (long id in ids)
            entries.Add(CreateEntry(
                siteUrl,
                pathPrefix + id.ToString(CultureInfo.InvariantCulture),
                changeFrequency,
                priority));
    }

    private static int CountEntityUrls(SitemapData data) =>
        data.GameIds.Count
        + data.MovieIds.Count
        + data.GameGenreIds.Count
        + data.MovieGenreIds.Count
        + data.PlatformIds.Count
        + data.PublisherIds.Count
        + data.DeveloperIds.Count
        + data.LocalizationIds.Count
        + data.GameCollectionIds.Count
        + data.MovieCollectionIds.Count
        + data.GameReviewIds.Count
        + data.MovieReviewIds.Count
        + data.News.Count;
}