namespace Mauimazing.ShareTarget;

/// <summary>
/// The content that another app shared with the app in one share.
/// </summary>
public sealed class ReceivedShare
{
	/// <summary>
	/// Initializes a new instance of the <see cref="ReceivedShare"/> class.
	/// </summary>
	/// <param name="items">The items of the share.</param>
	/// <param name="title">The title that the sharing app gave the share, or <see langword="null"/>.</param>
	/// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="items"/> contains <see langword="null"/>.</exception>
	public ReceivedShare(IEnumerable<SharedItem> items, string? title)
	{
		ArgumentNullException.ThrowIfNull(items);

		SharedItem[] copy = [.. items];

		if (Array.Exists(copy, static item => item is null))
		{
			throw new ArgumentException("The items of a share can't contain null.", nameof(items));
		}

		Items = copy;
		Title = title;
	}

	/// <summary>
	/// Gets the items of the share: its texts and links first, then its files.
	/// </summary>
	/// <remarks>
	/// Each item is a <see cref="SharedText"/>, a <see cref="SharedLink"/> or a <see cref="SharedFile"/>.
	/// </remarks>
	public IReadOnlyList<SharedItem> Items { get; }

	/// <summary>
	/// Gets the title that the sharing app gave the share, or <see langword="null"/> when it gave none.
	/// </summary>
	/// <remarks>
	/// A browser sets it to the title of the shared page, and a mail app to the subject. On Android, it is the
	/// <c>EXTRA_SUBJECT</c> of the share, or its <c>EXTRA_TITLE</c> when there is no subject.
	/// </remarks>
	public string? Title { get; }
}
