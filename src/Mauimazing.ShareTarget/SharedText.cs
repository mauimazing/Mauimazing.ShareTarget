namespace Mauimazing.ShareTarget;

/// <summary>
/// A text that another app shared with the app.
/// </summary>
public sealed class SharedText : SharedItem
{
	/// <summary>
	/// Initializes a new instance of the <see cref="SharedText"/> class.
	/// </summary>
	/// <param name="text">The shared text.</param>
	/// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
	public SharedText(string text)
	{
		ArgumentNullException.ThrowIfNull(text);

		Text = text;
	}

	/// <summary>
	/// Gets the shared text.
	/// </summary>
	public string Text { get; }
}
