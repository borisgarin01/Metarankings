using System.Threading;
using Domain.Seo;

namespace Data.Repositories.Classes.Derived;

/// <summary>
/// Выборки для sitemap.xml: только идентификаторы, без join'ов и агрегатов.
/// Обычные репозитории возвращают полные доменные модели (сотни строк на игру),
/// для карты сайта это лишние запросы и память.
/// </summary>
public sealed class SitemapRepository : Repository
{
    public SitemapRepository(string connectionString) : base(connectionString)
    {
    }

    public async Task<SitemapData> GetSitemapDataAsync(CancellationToken cancellationToken = default)
    {
        await using NpgsqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken);

        return new SitemapData
        {
            GameIds = await GetIdsAsync(connection, "SELECT Id FROM Games ORDER BY Id", cancellationToken),
            MovieIds = await GetIdsAsync(connection, "SELECT Id FROM Movies ORDER BY Id", cancellationToken),
            GameGenreIds = await GetIdsAsync(connection, "SELECT Id FROM Genres ORDER BY Id", cancellationToken),
            MovieGenreIds = await GetIdsAsync(connection, "SELECT Id FROM MoviesGenres ORDER BY Id", cancellationToken),
            PlatformIds = await GetIdsAsync(connection, "SELECT Id FROM Platforms ORDER BY Id", cancellationToken),
            DeveloperIds = await GetIdsAsync(connection, "SELECT Id FROM Developers ORDER BY Id", cancellationToken),
            PublisherIds = await GetIdsAsync(connection, "SELECT Id FROM Publishers ORDER BY Id", cancellationToken),
            LocalizationIds = await GetIdsAsync(connection, "SELECT Id FROM Localizations ORDER BY Id", cancellationToken),
            GameCollectionIds = await GetIdsAsync(connection, "SELECT Id FROM GamesCollections ORDER BY Id", cancellationToken),
            MovieCollectionIds = await GetIdsAsync(connection, "SELECT Id FROM MoviesCollections ORDER BY Id", cancellationToken),
            GameReviewIds = await GetIdsAsync(connection, "SELECT Id FROM GamesPlayersReviews ORDER BY Id", cancellationToken),
            MovieReviewIds = await GetIdsAsync(connection, "SELECT Id FROM ViewersMoviesReviews ORDER BY Id", cancellationToken),
            News = await GetNewsAsync(connection, cancellationToken)
        };
    }

    private static async Task<IReadOnlyList<long>> GetIdsAsync(
        NpgsqlConnection connection,
        string sql,
        CancellationToken cancellationToken)
    {
        IEnumerable<long> ids = await connection.QueryAsync<long>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return ids.ToList();
    }

    private static async Task<IReadOnlyList<SitemapNewsEntry>> GetNewsAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        const string sql = "SELECT Id, PublishTimestamp FROM News ORDER BY PublishTimestamp DESC";

        IEnumerable<SitemapNewsEntry> news = await connection.QueryAsync<SitemapNewsEntry>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return news.ToList();
    }
}