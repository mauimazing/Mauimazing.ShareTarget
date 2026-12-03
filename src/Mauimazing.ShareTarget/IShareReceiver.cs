namespace Mauimazing.ShareTarget;

/// <summary>
/// Receives the text, links and files that other apps share with the app through the system share sheet.
/// </summary>
/// <remarks>
/// Use <see cref="ShareReceiver.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingShareTarget(MauiAppBuilder)"/> and inject
/// <see cref="IShareReceiver"/>.
/// </remarks>
public interface IShareReceiver
{
	/// <summary>
	/// Gets a value indicating whether the app can receive content that other apps share with it on the current
	/// platform.
	/// </summary>
	/// <remarks>
	/// Always <see langword="true"/> on Android and iOS. On Windows, the value is <see langword="true"/> when the app
	/// is packaged, because Windows only offers packaged apps as a share target. Always <see langword="false"/> on
	/// Mac Catalyst and on every other platform.
	/// </remarks>
	bool IsSupported { get; }
}
