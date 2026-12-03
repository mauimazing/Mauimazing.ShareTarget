namespace Mauimazing.ShareTarget;

internal static class ShareRequest
{
	public static Task<T>? GetRejection<T>(bool isSupported, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled<T>(cancellationToken);
		}

		return isSupported ? null : Task.FromException<T>(CreateNotSupportedException());
	}

	public static FeatureNotSupportedException CreateNotSupportedException() =>
		new($"The app can't receive shared content on this platform. Check {nameof(IShareReceiver)}.{nameof(IShareReceiver.IsSupported)} first.");
}
