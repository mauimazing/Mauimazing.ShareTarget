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

	private sealed class FakeShareReceiver : IShareReceiver
	{
		public bool IsSupported => true;
	}
}
