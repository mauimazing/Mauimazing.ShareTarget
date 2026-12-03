using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Mauimazing.ShareTarget.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private readonly IShareReceiver _shareReceiver;

	private int _eventCount;

	private int _pendingCount;

	private string _receiveStatus;

	public MainViewModel(IShareReceiver shareReceiver)
	{
		ArgumentNullException.ThrowIfNull(shareReceiver);

		_shareReceiver = shareReceiver;

		var device = DeviceInfo.Current;

		IsSupported = shareReceiver.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "The app can receive shared content" : "The app can't receive shared content";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(ShareReceiver.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(shareReceiver, ShareReceiver.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";

		_receiveStatus = IsSupported
			? "Nothing received so far. Share a text, a link, an image or a PDF file from another app, and pick this app."
			: "This platform delivers no shared content to the plugin.";

		shareReceiver.ShareReceived += OnShareReceived;
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public ObservableCollection<ReceivedShareEntry> Shares { get; } = [];

	public string EventCount => _eventCount.ToString(CultureInfo.CurrentCulture);

	public string PendingCount => _pendingCount.ToString(CultureInfo.CurrentCulture);

	public string ReceiveStatus
	{
		get => _receiveStatus;
		private set => SetProperty(ref _receiveStatus, value);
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

	public async Task LoadPendingSharesAsync()
	{
		if (!IsSupported)
		{
			return;
		}

		try
		{
			foreach (var share in await _shareReceiver.GetPendingAsync())
			{
				_pendingCount++;
				Show(share, "GetPendingAsync()");
			}

			OnPropertyChanged(nameof(PendingCount));
		}
		catch (Exception exception)
		{
			ReceiveStatus = $"The waiting shares couldn't be read. {exception.Message}";
		}
	}

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.Android)
		{
			return isSupported
				? "The share sheet of Android lists this app for text, images and PDF files."
				: "The app declares no content types, so the share sheet of Android doesn't list it.";
		}

		return isSupported
			? "Other apps can share content with this app."
			: "The plugin doesn't receive shared content on this platform.";
	}

	private void OnShareReceived(object? sender, ShareReceivedEventArgs e)
	{
		_eventCount++;
		OnPropertyChanged(nameof(EventCount));

		Show(e.Share, "ShareReceived");
	}

	private void Show(ReceivedShare share, string source)
	{
		Shares.Insert(0, new ReceivedShareEntry(share, source));

		ReceiveStatus = Shares.Count == 1
			? "1 share received."
			: $"{Shares.Count} shares received. The newest one is on top.";
	}

	private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

	private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return;
		}

		field = value;
		OnPropertyChanged(propertyName);
	}
}
