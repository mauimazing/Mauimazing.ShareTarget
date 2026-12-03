namespace Mauimazing.ShareTarget;

/// <summary>
/// Provides the data for the <see cref="IShareReceiver.ShareReceived"/> event.
/// </summary>
public sealed class ShareReceivedEventArgs : EventArgs
{
	/// <summary>
	/// Initializes a new instance of the <see cref="ShareReceivedEventArgs"/> class.
	/// </summary>
	/// <param name="share">The share that the app received.</param>
	/// <exception cref="ArgumentNullException"><paramref name="share"/> is <see langword="null"/>.</exception>
	public ShareReceivedEventArgs(ReceivedShare share)
	{
		ArgumentNullException.ThrowIfNull(share);

		Share = share;
	}

	/// <summary>
	/// Gets the share that the app received.
	/// </summary>
	public ReceivedShare Share { get; }
}
