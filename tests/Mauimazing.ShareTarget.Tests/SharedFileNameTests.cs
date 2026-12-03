namespace Mauimazing.ShareTarget.Tests;

public sealed class SharedFileNameTests
{
	[Theory]
	[InlineData("photo.jpg", "photo.jpg")]
	[InlineData("Urlaub 2026 (1).PDF", "Urlaub 2026 (1).PDF")]
	[InlineData("日本語.txt", "日本語.txt")]
	[InlineData("no-extension", "no-extension")]
	public void Create_PlainName_KeepsIt(string displayName, string expected) =>
		Assert.Equal(expected, SharedFileName.Create(displayName, "bin"));

	[Theory]
	[InlineData("../../databases/app.db", "app.db")]
	[InlineData("/data/data/com.example/files/secret.txt", "secret.txt")]
	[InlineData("..\\..\\shared_prefs\\settings.xml", "settings.xml")]
	[InlineData("folder/", "file.bin")]
	public void Create_NameWithFolders_KeepsTheLastPartOnly(string displayName, string expected) =>
		Assert.Equal(expected, SharedFileName.Create(displayName, "bin"));

	[Theory]
	[InlineData("a:b*c?d\"e<f>g|h.txt", "a_b_c_d_e_f_g_h.txt")]
	[InlineData("line\nbreak\ttab\0null.txt", "line_break_tab_null.txt")]
	public void Create_ReservedOrControlCharacters_ReplacesThem(string displayName, string expected) =>
		Assert.Equal(expected, SharedFileName.Create(displayName, "bin"));

	[Theory]
	[InlineData(".hidden", "hidden")]
	[InlineData("  spaced.txt  ", "spaced.txt")]
	[InlineData("trailing.dots...", "trailing.dots")]
	public void Create_OuterDotsOrSpaces_TrimsThem(string displayName, string expected) =>
		Assert.Equal(expected, SharedFileName.Create(displayName, "bin"));

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData(".")]
	[InlineData("..")]
	[InlineData(" . ")]
	[InlineData("../..")]
	public void Create_NoUsableName_ReturnsTheFallbackWithTheExtension(string? displayName) =>
		Assert.Equal("file.png", SharedFileName.Create(displayName, "png"));

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("../x")]
	[InlineData("p n g")]
	[InlineData("averyveryverylongextension")]
	public void Create_NoUsableNameAndNoUsableExtension_ReturnsTheBareFallback(string? fallbackExtension) =>
		Assert.Equal("file", SharedFileName.Create(null, fallbackExtension));

	[Fact]
	public void Create_LongName_ShortensTheStemAndKeepsTheExtension()
	{
		var name = SharedFileName.Create(new string('a', 300) + ".jpeg", null);

		Assert.Equal(SharedFileName.MaxLength, name.Length);
		Assert.EndsWith(".jpeg", name, StringComparison.Ordinal);
		Assert.StartsWith("aaaa", name, StringComparison.Ordinal);
	}

	[Fact]
	public void Create_LongNameWithALongExtension_DropsTheExtension()
	{
		var name = SharedFileName.Create("a." + new string('b', 300), null);

		Assert.Equal(SharedFileName.MaxLength, name.Length);
		Assert.StartsWith("a.bbb", name, StringComparison.Ordinal);
	}

	[Fact]
	public void Create_LongNameCutInsideASurrogatePair_DropsTheHalfPair()
	{
		var stemLength = SharedFileName.MaxLength - ".txt".Length;
		var name = SharedFileName.Create(new string('a', stemLength - 1) + "😀😀😀.txt", null);

		Assert.Equal(new string('a', stemLength - 1) + ".txt", name);
	}
}
