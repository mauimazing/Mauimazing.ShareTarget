namespace Mauimazing.ShareTarget;

internal static class SharedTextContent
{
	public static SharedItem? ToItem(string? text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}

		var candidate = text.Trim();

		if (!candidate.Any(char.IsWhiteSpace)
			&& Uri.TryCreate(candidate, UriKind.Absolute, out var uri)
			&& (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
			&& uri.Host.Length > 0)
		{
			return new SharedLink(uri);
		}

		return new SharedText(text);
	}
}
