namespace Mauimazing.ShareTarget.Tests;

public sealed class SharedTextContentTests
{
	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  \n ")]
	public void ToItem_NoText_ReturnsNull(string? text) =>
		Assert.Null(SharedTextContent.ToItem(text));

	[Theory]
	[InlineData("https://mauimazing.com/docs")]
	[InlineData("http://example.com")]
	[InlineData("HTTPS://EXAMPLE.COM/a?b=c#d")]
	[InlineData("  https://mauimazing.com/docs\n")]
	public void ToItem_OneWebAddress_ReturnsALink(string text)
	{
		var link = Assert.IsType<SharedLink>(SharedTextContent.ToItem(text));

		Assert.Equal(new Uri(text.Trim()), link.Uri);
	}

	[Theory]
	[InlineData("Hello")]
	[InlineData("Look at https://mauimazing.com/docs")]
	[InlineData("https://mauimazing.com https://example.com")]
	[InlineData("Title\nhttps://mauimazing.com")]
	[InlineData("ftp://example.com/file")]
	[InlineData("mailto:hello@example.com")]
	[InlineData("myapp://open")]
	[InlineData("/a/path")]
	[InlineData("https://")]
	[InlineData("example.com")]
	public void ToItem_AnyOtherText_ReturnsTheText(string text)
	{
		var shared = Assert.IsType<SharedText>(SharedTextContent.ToItem(text));

		Assert.Equal(text, shared.Text);
	}

	[Fact]
	public void ToItem_TextWithOuterWhitespace_KeepsTheTextAsItIs()
	{
		var shared = Assert.IsType<SharedText>(SharedTextContent.ToItem("  two words \n"));

		Assert.Equal("  two words \n", shared.Text);
	}
}
