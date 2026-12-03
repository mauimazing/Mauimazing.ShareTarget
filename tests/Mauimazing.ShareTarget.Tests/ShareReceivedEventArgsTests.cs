namespace Mauimazing.ShareTarget.Tests;

public sealed class ShareReceivedEventArgsTests
{
	[Fact]
	public void Constructor_NullShare_Throws() =>
		Assert.Throws<ArgumentNullException>("share", () => new ShareReceivedEventArgs(null!));

	[Fact]
	public void Constructor_Share_KeepsIt()
	{
		var share = new ReceivedShare([new SharedText("text")], null);

		Assert.Same(share, new ShareReceivedEventArgs(share).Share);
	}
}
