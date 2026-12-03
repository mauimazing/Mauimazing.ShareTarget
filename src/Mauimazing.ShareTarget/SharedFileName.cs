namespace Mauimazing.ShareTarget;

internal static class SharedFileName
{
	public const int MaxLength = 80;

	private const string Fallback = "file";

	private const int MaxExtensionLength = 16;

	private const string ReservedCharacters = "\"*/:<>?\\|";

	public static string Create(string? displayName, string? fallbackExtension)
	{
		var name = Sanitize(displayName);

		if (name.Length > 0)
		{
			return name;
		}

		return IsExtension(fallbackExtension) ? $"{Fallback}.{fallbackExtension}" : Fallback;
	}

	private static string Sanitize(string? displayName)
	{
		if (string.IsNullOrEmpty(displayName))
		{
			return string.Empty;
		}

		var lastSeparator = displayName.LastIndexOfAny(['/', '\\']);
		var characters = displayName[(lastSeparator + 1)..].ToCharArray();

		for (var index = 0; index < characters.Length; index++)
		{
			if (char.IsControl(characters[index]) || ReservedCharacters.Contains(characters[index], StringComparison.Ordinal))
			{
				characters[index] = '_';
			}
		}

		return Shorten(new string(characters).Trim().Trim('.').Trim());
	}

	private static string Shorten(string name)
	{
		if (name.Length <= MaxLength)
		{
			return name;
		}

		var extension = Path.GetExtension(name);

		if (extension.Length > MaxExtensionLength + 1)
		{
			extension = string.Empty;
		}

		var stemLength = MaxLength - extension.Length;

		if (char.IsHighSurrogate(name[stemLength - 1]))
		{
			stemLength--;
		}

		return string.Concat(name.AsSpan(0, stemLength).TrimEnd(), extension);
	}

	private static bool IsExtension(string? extension) =>
		extension is { Length: > 0 and <= MaxExtensionLength } && extension.All(char.IsAsciiLetterOrDigit);
}
