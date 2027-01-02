using Microsoft.Maui;

namespace Mauimazing.ShareTarget;

internal sealed partial class ShareReceiverImplementation : IShareReceiver
{
	private readonly ShareInbox _inbox = new();

	public event EventHandler<ShareReceivedEventArgs>? ShareReceived
	{
		add => _inbox.ShareReceived += value;
		remove => _inbox.ShareReceived -= value;
	}

	public Task<IReadOnlyList<ReceivedShare>> GetPendingAsync(CancellationToken cancellationToken = default) =>
		ShareRequest.GetRejection<IReadOnlyList<ReceivedShare>>(IsSupported, cancellationToken)
			?? _inbox.GetPendingAsync(cancellationToken);

	private static bool HasWindow() => IPlatformApplication.Current?.Application?.Windows.Count > 0;
}
