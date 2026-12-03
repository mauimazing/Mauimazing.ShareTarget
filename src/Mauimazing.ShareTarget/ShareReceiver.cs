namespace Mauimazing.ShareTarget;

/// <summary>
/// Provides static access to the <see cref="IShareReceiver"/> implementation for the current platform.
/// </summary>
public static class ShareReceiver
{
	private static IShareReceiver? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IShareReceiver"/> implementation for the current platform.
	/// </summary>
	public static IShareReceiver Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new ShareReceiverImplementation());

	internal static void SetDefault(IShareReceiver? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
