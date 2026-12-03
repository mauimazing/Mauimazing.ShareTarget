namespace Mauimazing.ShareTarget.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IShareReceiver shareReceiver)
	{
		ArgumentNullException.ThrowIfNull(shareReceiver);

		var device = DeviceInfo.Current;

		IsSupported = shareReceiver.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Receiving shared content is supported" : "Receiving shared content isn't supported";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(ShareReceiver.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(shareReceiver, ShareReceiver.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
	}

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return "Other apps share content with an Android app through the Android share sheet.";
		}

		if (platform == DevicePlatform.iOS)
		{
			return "Other apps share content with an iOS app through the iOS share sheet.";
		}

		if (platform == DevicePlatform.MacCatalyst)
		{
			return "The plugin doesn't receive shared content in a Mac Catalyst app.";
		}

		if (platform == DevicePlatform.WinUI)
		{
			return isSupported
				? "Other apps share content with a packaged Windows app through the Windows share dialog."
				: "Windows only offers packaged apps as a share target, and this app runs unpackaged.";
		}

		return isSupported
			? "Other apps can share content with this app on this platform."
			: "The plugin doesn't receive shared content on this platform.";
	}
}
