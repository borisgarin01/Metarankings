using System.Xml;

namespace API.Seo;

/// <summary>
/// Сериализация карты сайта по протоколу sitemaps.org.
/// XmlWriter экранирует спецсимволы и юникод, поэтому ручная склейка строк не нужна.
/// </summary>
public static class SitemapXml
{
    private const string SitemapNamespace = "http://www.sitemaps.org/schemas/sitemap/0.9";
    private const string DateFormat = "yyyy-MM-dd";
    private const string PriorityFormat = "0.0";

    /// <summary>
    /// &lt;urlset&gt; — обычная карта сайта со списком страниц.
    /// </summary>
    public static byte[] CreateUrlSet(IReadOnlyList<SitemapEntry> entries)
    {
        using MemoryStream stream = new();

        using (XmlWriter writer = XmlWriter.Create(stream, CreateWriterSettings()))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("urlset", SitemapNamespace);

            foreach (SitemapEntry entry in entries)
                WriteUrl(writer, entry);

            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        return stream.ToArray();
    }

    /// <summary>
    /// &lt;sitemapindex&gt; — оглавление, когда страниц больше лимита одного файла.
    /// </summary>
    public static byte[] CreateIndex(IEnumerable<string> sitemapUrls)
    {
        using MemoryStream stream = new();

        using (XmlWriter writer = XmlWriter.Create(stream, CreateWriterSettings()))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("sitemapindex", SitemapNamespace);

            foreach (string sitemapUrl in sitemapUrls)
            {
                writer.WriteStartElement("sitemap", SitemapNamespace);
                writer.WriteElementString("loc", SitemapNamespace, sitemapUrl);
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        return stream.ToArray();
    }

    private static void WriteUrl(XmlWriter writer, SitemapEntry entry)
    {
        writer.WriteStartElement("url", SitemapNamespace);

        writer.WriteElementString("loc", SitemapNamespace, entry.Url);

        if (entry.LastModified.HasValue)
        {
            writer.WriteElementString(
                "lastmod",
                SitemapNamespace,
                entry.LastModified.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        writer.WriteElementString("changefreq", SitemapNamespace, entry.ChangeFrequency);

        // InvariantCulture обязателен: при ru-RU "0.8" превратилось бы в "0,8" и сломало XML.
        writer.WriteElementString(
            "priority",
            SitemapNamespace,
            entry.Priority.ToString(PriorityFormat, CultureInfo.InvariantCulture));

        writer.WriteEndElement();
    }

    private static XmlWriterSettings CreateWriterSettings() =>
        new()
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
            Indent = true,
            IndentChars = "  ",
            NewLineChars = "\n",
            NewLineHandling = NewLineHandling.Replace
        };
}