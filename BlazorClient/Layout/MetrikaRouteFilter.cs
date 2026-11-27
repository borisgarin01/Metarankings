namespace BlazorClient.Layout;

/// <summary>
/// Какие адреса приложения отправлять в Яндекс.Метрику как просмотры.
/// </summary>
public static class MetrikaRouteFilter
{
    /// <summary>
    /// Служебные разделы: админка и страницы входа/регистрации/сброса пароля.
    /// В статистике они не нужны — там нет контента, который ищет посетитель.
    /// </summary>
    private static readonly string[] IgnoredSections = ["/admin", "/auth"];

    public static bool IsTrackable(string location)
    {
        if (string.IsNullOrWhiteSpace(location))
            return false;

        string path = GetPath(location).TrimEnd('/');

        foreach (string section in IgnoredSections)
        {
            // Сравниваем целые сегменты: "/administrator" не должен попасть под "/admin".
            if (path.Equals(section, StringComparison.OrdinalIgnoreCase)
                || path.StartsWith(section + "/", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Путь без query и hash. LocationChanged отдаёт абсолютный адрес, но на всякий
    /// случай поддерживаем и относительный.
    /// </summary>
    private static string GetPath(string location)
    {
        if (Uri.TryCreate(location, UriKind.Absolute, out Uri? uri))
            return uri.AbsolutePath;

        int queryStart = location.IndexOfAny(new[] { '?', '#' });

        return queryStart >= 0 ? location[..queryStart] : location;
    }
}