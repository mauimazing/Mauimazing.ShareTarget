using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.ShareTarget.Tests;

public sealed class ShareReceiverTests : IDisposable
{
	public void Dispose() => ShareReceiver.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = ShareReceiver.Default;
		var second = ShareReceiver.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(ShareReceiver.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeShareReceiver();

		ShareReceiver.SetDefault(fake);

		Assert.Same(fake, ShareReceiver.Default);
	}

	[Fact]
	public void UseMauimazingShareTarget_RegistersDefaultAsSingleton()
	{
		var fake = new FakeShareReceiver();
		ShareReceiver.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingShareTarget();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IShareReceiver>());
	}

	[Fact]
	public async Task GetPendingAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported() =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			ShareReceiver.Default.GetPendingAsync(TestContext.Current.CancellationToken));

	[Fact]
	public async Task GetPendingAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var pending = ShareReceiver.Default.GetPendingAsync(cancellationTokenSource.Token);

		Assert.True(pending.IsCanceled);
	}

	[Fact]
	public void ShareReceived_OnPlatformNeutralTarget_TakesAndReleasesAHandler()
	{
		var receiver = ShareReceiver.Default;
		var raised = false;

		void OnShareReceived(object? sender, ShareReceivedEventArgs e) => raised = true;

		receiver.ShareReceived += OnShareReceived;
		receiver.ShareReceived -= OnShareReceived;

		Assert.False(raised);
	}

	private sealed class FakeShareReceiver : IShareReceiver
	{
		public event EventHandler<ShareReceivedEventArgs>? ShareReceived
		{
			add { }
			remove { }
		}

		public bool IsSupported => true;

		public Task<IReadOnlyList<ReceivedShare>> GetPendingAsync(CancellationToken cancellationToken = default) =>
			Task.FromResult<IReadOnlyList<ReceivedShare>>([]);
	}
}
