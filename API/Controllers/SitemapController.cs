using API.Seo;
using Data.Repositories.Classes.Derived;
using Domain.Seo;

namespace API.Controllers;

/// <summary>
/// sitemap.xml по данным БД: разделы сайта плюс страницы всех игр, фильмов,
/// жанров, платформ, издателей, разработчиков, коллекций, новостей и отзывов.
/// Если URL больше лимита sitemaps.org (50 000), возвращается sitemap-index
/// со ссылками на /sitemap-1.xml, /sitemap-2.xml и т.д.
/// Ответ кэшируется output-кэшем на сутки (политика <see cref="CachePolicies.Sitemap"/>).
/// </summary>
[ApiController]
[OutputCache(PolicyName = CachePolicies.Sitemap)]
public sealed class SitemapController : ControllerBase
{
    private const int MaxUrlsPerSitemap = 45_000;

    // Сутки: столько же, сколько живёт запись в output-кэше, чтобы браузер и CDN
    // не перезапрашивали карту чаще, чем она пересобирается.
    private const int CacheSeconds = 86_400;
    private const string XmlContentType = "application/xml; charset=utf-8";

    private readonly SitemapRepository _sitemapRepository;
    private readonly IConfiguration _configuration;

    public SitemapController(SitemapRepository sitemapRepository, IConfiguration configuration)
    {
        _sitemapRepository = sitemapRepository;
        _configuration = configuration;
    }

    // GET: /sitemap.xml
    [HttpGet("sitemap.xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSitemapAsync(CancellationToken cancellationToken)
    {
        string siteUrl = ResolveSiteUrl();
        IReadOnlyList<IReadOnlyList<SitemapEntry>> chunks = await BuildChunksAsync(cancellationToken);

        SetCacheHeaders();

        if (chunks.Count <= 1)
            return File(SitemapXml.CreateUrlSet(chunks.FirstOrDefault() ?? Array.Empty<SitemapEntry>()), XmlContentType);

        IEnumerable<string> chunkUrls = Enumerable
            .Range(1, chunks.Count)
            .Select(index => $"{siteUrl}/sitemap-{index}.xml");

        return File(SitemapXml.CreateIndex(chunkUrls), XmlContentType);
    }

    // GET: /sitemap-1.xml
    [HttpGet("sitemap-{index:int}.xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSitemapChunkAsync(int index, CancellationToken cancellationToken)
    {
        IReadOnlyList<IReadOnlyList<SitemapEntry>> chunks = await BuildChunksAsync(cancellationToken);

        if (index < 1 || index > chunks.Count)
            return NotFound();

        SetCacheHeaders();

        return File(SitemapXml.CreateUrlSet(chunks[index - 1]), XmlContentType);
    }

    private async Task<IReadOnlyList<IReadOnlyList<SitemapEntry>>> BuildChunksAsync(CancellationToken cancellationToken)
    {
        SitemapData data = await _sitemapRepository.GetSitemapDataAsync(cancellationToken);

        return SitemapBuilder
            .Build(ResolveSiteUrl(), data)
            .Chunk(MaxUrlsPerSitemap)
            .Select(chunk => (IReadOnlyList<SitemapEntry>)chunk)
            .ToList();
    }

    /// <summary>
    /// Канонический адрес сайта: SiteUrl из конфигурации, иначе — из текущего запроса
    /// (за nginx ForwardedHeaders уже подставлены).
    /// </summary>
    private string ResolveSiteUrl()
    {
        string? configuredSiteUrl = _configuration["SiteUrl"];

        string siteUrl = !string.IsNullOrWhiteSpace(configuredSiteUrl)
            ? configuredSiteUrl
            : $"{Request.Scheme}://{Request.Host}";

        return siteUrl.TrimEnd('/');
    }

    private void SetCacheHeaders() =>
        Response.Headers["Cache-Control"] = $"public, max-age={CacheSeconds}";
}