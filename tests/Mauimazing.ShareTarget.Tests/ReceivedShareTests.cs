namespace Mauimazing.ShareTarget.Tests;

public sealed class ReceivedShareTests
{
	[Fact]
	public void Constructor_NullItems_Throws() =>
		Assert.Throws<ArgumentNullException>("items", () => new ReceivedShare(null!, null));

	[Fact]
	public void Constructor_NullItem_Throws() =>
		Assert.Throws<ArgumentException>("items", () => new ReceivedShare([new SharedText("text"), null!], null));

	[Fact]
	public void Constructor_ItemsAndTitle_KeepsThem()
	{
		var text = new SharedText("text");
		var file = new SharedFile("/cache/photo.jpg", "image/jpeg");

		var share = new ReceivedShare([text, file], "A title");

		Assert.Equal([text, file], share.Items);
		Assert.Equal("A title", share.Title);
	}

	[Fact]
	public void Constructor_ListThatChangesLater_KeepsItsOwnCopy()
	{
		var items = new List<SharedItem> { new SharedText("text") };

		var share = new ReceivedShare(items, null);
		items.Clear();

		Assert.Single(share.Items);
		Assert.Null(share.Title);
	}
}
