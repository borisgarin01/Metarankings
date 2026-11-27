namespace API.Caching;

/// <summary>
/// Имена политик output-кэша.
/// </summary>
public static class CachePolicies
{
    /// <summary>
    /// Публичные GET-эндпоинты, ответ которых не зависит от пользователя. См. <see cref="PublicReadCachePolicy"/>.
    /// </summary>
    public const string PublicRead = nameof(PublicRead);

    /// <summary>
    /// Карта сайта: дорогая выборка из БД, которую достаточно пересобирать раз в сутки.
    /// </summary>
    public const string Sitemap = nameof(Sitemap);
}
