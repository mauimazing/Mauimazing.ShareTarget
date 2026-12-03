using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.ShareTarget.Tests;

public sealed class ShareRequestTests
{
	[Fact]
	public void GetRejection_Supported_ReturnsNull() =>
		Assert.Null(ShareRequest.GetRejection<int>(true, TestContext.Current.CancellationToken));

	[Fact]
	public async Task GetRejection_NotSupported_ReturnsFeatureNotSupported()
	{
		var rejection = ShareRequest.GetRejection<int>(false, TestContext.Current.CancellationToken);

		Assert.NotNull(rejection);
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => rejection);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task GetRejection_CanceledToken_ReturnsCanceledTask(bool isSupported)
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var rejection = ShareRequest.GetRejection<int>(isSupported, cancellationTokenSource.Token);

		Assert.NotNull(rejection);
		Assert.True(rejection.IsCanceled);
	}

	[Fact]
	public void CreateNotSupportedException_NamesThePropertyToCheck() =>
		Assert.Contains("IShareReceiver.IsSupported", ShareRequest.CreateNotSupportedException().Message, StringComparison.Ordinal);
}
