namespace Mauimazing.ShareTarget;

/// <summary>
/// Receives the text, links and files that other apps share with the app through the system share sheet.
/// </summary>
/// <remarks>
/// Use <see cref="ShareReceiver.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingShareTarget(MauiAppBuilder)"/> and inject
/// <see cref="IShareReceiver"/>.
/// </remarks>
public interface IShareReceiver
{
	/// <summary>
	/// Gets a value indicating whether the app can receive content that other apps share with it on the current
	/// platform.
	/// </summary>
	/// <remarks>
	/// On Android, the value is <see langword="true"/> when the app declares at least one content type with the
	/// <c>MauimazingShareTargetContentTypes</c> property in its project file. Always <see langword="false"/> on
	/// iOS, Mac Catalyst, Windows and every other platform.
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Occurs when another app shares content with the app.
	/// </summary>
	/// <remarks>
	/// The event is raised on the main thread, once the files of the share are copied, and only while the app has a
	/// window, so a handler can navigate. A share that arrives while the app has no window or the event has no handler
	/// isn't lost. It waits until the app calls <see cref="GetPendingAsync(CancellationToken)"/>, even when a window or
	/// a handler is added while its files are copied. The share that starts the app always waits. Every share is
	/// delivered once, either through the event or through that method.
	/// </remarks>
	event EventHandler<ShareReceivedEventArgs>? ShareReceived;

	/// <summary>
	/// Gets the shares that arrived while the app had no window or <see cref="ShareReceived"/> had no handler, and
	/// removes them from the plugin.
	/// </summary>
	/// <param name="cancellationToken">A token that cancels the wait for a share that is still arriving.</param>
	/// <returns>
	/// A task with the waiting shares, oldest first. The list is empty when no share waits.
	/// </returns>
	/// <remarks>
	/// Call it each time the first page of the app appears, after the app has added its handler to
	/// <see cref="ShareReceived"/>, to get the share that started the app. On Android, the page also appears again
	/// after the back button closed it, and a share that opened the app in between waits too. When a share is still
	/// arriving, because its files are being copied, the task completes after that share has arrived.
	/// </remarks>
	/// <exception cref="OperationCanceledException">
	/// Thrown through the returned task when <paramref name="cancellationToken"/> is canceled. The waiting shares
	/// stay in the plugin.
	/// </exception>
	/// <exception cref="Microsoft.Maui.ApplicationModel.FeatureNotSupportedException">
	/// Thrown through the returned task when <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	Task<IReadOnlyList<ReceivedShare>> GetPendingAsync(CancellationToken cancellationToken = default);
}
