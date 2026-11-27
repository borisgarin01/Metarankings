namespace API.Seo;

/// <summary>
/// Один &lt;url&gt; карты сайта.
/// </summary>
public sealed record SitemapEntry
{
    /// <summary>
    /// Абсолютный URL страницы, например https://rateitall.ru/games/details/42.
    /// </summary>
    public required string Url { get; init; }

    /// <summary>
    /// Значение &lt;changefreq&gt;, см. <see cref="SitemapChangeFrequency"/>.
    /// </summary>
    public string ChangeFrequency { get; init; } = SitemapChangeFrequency.Weekly;

    /// <summary>
    /// Значение &lt;priority&gt; в диапазоне от 0.0 до 1.0.
    /// </summary>
    public double Priority { get; init; } = 0.5;

    /// <summary>
    /// Дата последнего изменения. null — тег &lt;lastmod&gt; не выводится
    /// (у игр и фильмов в БД нет отметки об изменении).
    /// </summary>
    public DateTime? LastModified { get; init; }
}

/// <summary>
/// Допустимые значения &lt;changefreq&gt; по протоколу sitemaps.org.
/// </summary>
public static class SitemapChangeFrequency
{
    public const string Always = "always";
    public const string Hourly = "hourly";
    public const string Daily = "daily";
    public const string Weekly = "weekly";
    public const string Monthly = "monthly";
    public const string Yearly = "yearly";
    public const string Never = "never";
}