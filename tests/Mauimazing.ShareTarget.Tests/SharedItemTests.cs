namespace Mauimazing.ShareTarget.Tests;

public sealed class SharedItemTests
{
	[Fact]
	public void SharedText_NullText_Throws() =>
		Assert.Throws<ArgumentNullException>("text", () => new SharedText(null!));

	[Fact]
	public void SharedText_Text_KeepsIt() =>
		Assert.Equal("Hello", new SharedText("Hello").Text);

	[Fact]
	public void SharedLink_NullUri_Throws() =>
		Assert.Throws<ArgumentNullException>("uri", () => new SharedLink(null!));

	[Fact]
	public void SharedLink_RelativeUri_Throws() =>
		Assert.Throws<ArgumentException>("uri", () => new SharedLink(new Uri("docs/plugins", UriKind.Relative)));

	[Fact]
	public void SharedLink_AbsoluteUri_KeepsIt()
	{
		var uri = new Uri("https://mauimazing.com/docs");

		Assert.Same(uri, new SharedLink(uri).Uri);
	}

	[Fact]
	public void SharedFile_NullPath_Throws() =>
		Assert.Throws<ArgumentNullException>("filePath", () => new SharedFile(null!, "image/png"));

	[Fact]
	public void SharedFile_EmptyPath_Throws() =>
		Assert.Throws<ArgumentException>("filePath", () => new SharedFile(string.Empty, "image/png"));

	[Fact]
	public void SharedFile_PathAndContentType_KeepsThem()
	{
		var file = new SharedFile("/cache/photo.png", "image/png");

		Assert.Equal("/cache/photo.png", file.FilePath);
		Assert.Equal("image/png", file.ContentType);
	}

	[Fact]
	public void SharedFile_NoContentType_HasNone() =>
		Assert.Null(new SharedFile("/cache/photo.png", null).ContentType);
}
