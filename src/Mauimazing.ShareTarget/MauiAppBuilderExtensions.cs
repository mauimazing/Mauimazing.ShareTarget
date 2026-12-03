using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.ShareTarget;

/// <summary>
/// Extension methods for registering Mauimazing.ShareTarget with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IShareReceiver"/> as a singleton that resolves to <see cref="ShareReceiver.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingShareTarget(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => ShareReceiver.Default);

		return builder;
	}
}
