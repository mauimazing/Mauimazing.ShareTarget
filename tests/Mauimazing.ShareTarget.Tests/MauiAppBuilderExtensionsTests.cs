namespace Mauimazing.ShareTarget.Tests;

public sealed class MauiAppBuilderExtensionsTests
{
	[Fact]
	public void UseMauimazingShareTarget_NullBuilder_Throws() =>
		Assert.Throws<ArgumentNullException>(() => MauiAppBuilderExtensions.UseMauimazingShareTarget(null!));

	[Fact]
	public void UseMauimazingShareTarget_ReturnsSameBuilder()
	{
		var builder = MauiApp.CreateBuilder(useDefaults: false);

		Assert.Same(builder, builder.UseMauimazingShareTarget());
	}
}
