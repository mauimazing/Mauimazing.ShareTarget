namespace Mauimazing.ShareTarget;

/// <summary>
/// A web link that another app shared with the app.
/// </summary>
/// <remarks>
/// On Android, a link arrives as text. A shared text becomes a <see cref="SharedLink"/> when the whole text is one
/// <c>http</c> or <c>https</c> address, and a <see cref="SharedText"/> otherwise.
/// </remarks>
public sealed class SharedLink : SharedItem
{
	/// <summary>
	/// Initializes a new instance of the <see cref="SharedLink"/> class.
	/// </summary>
	/// <param name="uri">The absolute address of the link.</param>
	/// <exception cref="ArgumentNullException"><paramref name="uri"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="uri"/> is a relative address.</exception>
	public SharedLink(Uri uri)
	{
		ArgumentNullException.ThrowIfNull(uri);

		if (!uri.IsAbsoluteUri)
		{
			throw new ArgumentException("The address of a shared link has to be absolute.", nameof(uri));
		}

		Uri = uri;
	}

	/// <summary>
	/// Gets the absolute address of the link.
	/// </summary>
	public Uri Uri { get; }
}
