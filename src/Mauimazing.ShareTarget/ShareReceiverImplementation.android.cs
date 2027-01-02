using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Android.Content;
using Android.Content.PM;
using Android.Provider;
using Android.Util;
using Android.Webkit;
using AndroidX.Core.Content;

namespace Mauimazing.ShareTarget;

internal sealed partial class ShareReceiverImplementation
{
	private const string CacheFolder = "mauimazing_share_target";

	private const string LogTag = "Mauimazing.ShareTarget";

	private static readonly Lock _cacheGate = new();

	private static bool _hasDeletedEarlierCopies;

	private static bool? _isDeclared;

	[DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(ShareTargetActivity))]
	public ShareReceiverImplementation()
	{
	}

	public bool IsSupported => _isDeclared ??= IsActivityDeclared();

	internal bool TryReceive(Context context, Intent intent, Action completed)
	{
		if (ReadIntent(intent) is not { } content)
		{
			return false;
		}

		_ = ReceiveAsync(context, content, _inbox.BeginArrival(HasWindow()), completed);

		return true;
	}

	private static IntentContent? ReadIntent(Intent intent)
	{
		var isMultiple = string.Equals(intent.Action, Intent.ActionSendMultiple, StringComparison.Ordinal);

		if (!isMultiple && !string.Equals(intent.Action, Intent.ActionSend, StringComparison.Ordinal))
		{
			return null;
		}

		try
		{
			var texts = ReadTexts(intent, isMultiple);
			var streams = ReadStreams(intent, isMultiple);

			if (texts.Count == 0 && streams.Count == 0)
			{
				return null;
			}

			var title = intent.GetStringExtra(Intent.ExtraSubject) ?? intent.GetStringExtra(Intent.ExtraTitle);

			return new IntentContent(texts, streams, string.IsNullOrWhiteSpace(title) ? null : title, intent.Type);
		}
		catch (Java.Lang.RuntimeException exception)
		{
			Log.Warn(LogTag, $"The extras of a share couldn't be read: {exception.Message}");

			return null;
		}
	}

	private static List<string> ReadTexts(Intent intent, bool isMultiple)
	{
		var texts = new List<string>();

		if (isMultiple && intent.GetCharSequenceArrayListExtra(Intent.ExtraText) is { } list)
		{
			foreach (var text in list)
			{
				if (text?.ToString() is { } value)
				{
					texts.Add(value);
				}
			}
		}
		else if (intent.GetCharSequenceExtra(Intent.ExtraText) is { } text)
		{
			texts.Add(text);
		}

		return texts;
	}

	private static List<Android.Net.Uri> ReadStreams(Intent intent, bool isMultiple)
	{
		var streams = new List<Android.Net.Uri>();
		var uriClass = Java.Lang.Class.FromType(typeof(Android.Net.Uri));

		if (isMultiple && IntentCompat.GetParcelableArrayListExtra(intent, Intent.ExtraStream, uriClass) is { } list)
		{
			foreach (var stream in list)
			{
				if (stream is Android.Net.Uri uri)
				{
					streams.Add(uri);
				}
			}
		}
		else if (IntentCompat.GetParcelableExtra(intent, Intent.ExtraStream, uriClass) is Android.Net.Uri uri)
		{
			streams.Add(uri);
		}

		return streams;
	}

	private static ReceivedShare? Read(Context context, IntentContent content)
	{
		var items = new List<SharedItem>();

		foreach (var text in content.Texts)
		{
			if (SharedTextContent.ToItem(text) is { } item)
			{
				items.Add(item);
			}
		}

		if (content.Streams.Count > 0 && context.ContentResolver is { } resolver && CreateShareFolder(context) is { } folder)
		{
			for (var index = 0; index < content.Streams.Count; index++)
			{
				var target = Path.Combine(folder, index.ToString(CultureInfo.InvariantCulture));

				if (CopyFile(context, resolver, content.Streams[index], content.ContentType, target) is { } file)
				{
					items.Add(file);
				}
			}
		}

		return items.Count == 0 ? null : new ReceivedShare(items, content.Title);
	}

	private static SharedFile? CopyFile(Context context, ContentResolver resolver, Android.Net.Uri source, string? shareContentType, string folder)
	{
		if (!string.Equals(source.Scheme, ContentResolver.SchemeContent, StringComparison.Ordinal) || IsOwnProvider(context, source))
		{
			Log.Warn(LogTag, "A shared file was skipped, because its address is no content address of another app.");

			return null;
		}

		string? path = null;

		try
		{
			var contentType = resolver.GetType(source) ?? GetExactContentType(shareContentType);
			var extension = contentType is null ? null : MimeTypeMap.Singleton?.GetExtensionFromMimeType(contentType);

			Directory.CreateDirectory(folder);
			path = Path.Combine(folder, SharedFileName.Create(ReadDisplayName(resolver, source), extension));

			using var input = resolver.OpenInputStream(source);

			if (input is null)
			{
				Log.Warn(LogTag, "A shared file was skipped, because its app gave no content for it.");

				return null;
			}

			using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				input.CopyTo(output);
			}

			return new SharedFile(path, contentType);
		}
		catch (Exception exception) when (exception is Java.Lang.Exception or IOException or UnauthorizedAccessException)
		{
			Log.Warn(LogTag, $"A shared file was skipped, because it couldn't be copied: {exception.Message}");

			if (path is not null)
			{
				DeleteQuietly(path);
			}

			return null;
		}
	}

	private static string? ReadDisplayName(ContentResolver resolver, Android.Net.Uri source)
	{
		try
		{
			using var cursor = resolver.Query(source, [IOpenableColumns.DisplayName], null, null, null);

			if (cursor is null || !cursor.MoveToFirst())
			{
				return null;
			}

			var column = cursor.GetColumnIndex(IOpenableColumns.DisplayName);

			return column < 0 || cursor.IsNull(column) ? null : cursor.GetString(column);
		}
		catch (Java.Lang.Exception)
		{
			return null;
		}
	}

	private static string? GetExactContentType(string? contentType) =>
		string.IsNullOrEmpty(contentType) || contentType.Contains('*', StringComparison.Ordinal) ? null : contentType;

	private static bool IsOwnProvider(Context context, Android.Net.Uri source)
	{
		if (source.Authority is not { Length: > 0 } authority || context.PackageManager is not { } packageManager)
		{
			return true;
		}

		var provider = OperatingSystem.IsAndroidVersionAtLeast(33)
			? packageManager.ResolveContentProvider(authority, PackageManager.ComponentInfoFlags.Of(0))
			: packageManager.ResolveContentProvider(authority, 0);

		return string.Equals(provider?.PackageName, context.PackageName, StringComparison.Ordinal);
	}

	private static string? CreateShareFolder(Context context)
	{
		if (context.CacheDir?.AbsolutePath is not { } cache)
		{
			return null;
		}

		var root = Path.Combine(cache, CacheFolder);
		var folder = Path.Combine(root, Guid.NewGuid().ToString("N"));

		try
		{
			lock (_cacheGate)
			{
				if (!_hasDeletedEarlierCopies)
				{
					_hasDeletedEarlierCopies = true;

					if (Directory.Exists(root))
					{
						Directory.Delete(root, recursive: true);
					}
				}

				Directory.CreateDirectory(folder);
			}

			return folder;
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
			Log.Warn(LogTag, $"The folder for shared files couldn't be prepared: {exception.Message}");

			return null;
		}
	}

	private static void DeleteQuietly(string path)
	{
		try
		{
			File.Delete(path);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
		}
	}

	private static bool IsActivityDeclared()
	{
		var context = Application.Context;

		if (context.PackageManager is not { } packageManager)
		{
			return false;
		}

		using var component = new ComponentName(context, ShareTargetActivity.JavaName);

		try
		{
			var activity = OperatingSystem.IsAndroidVersionAtLeast(33)
				? packageManager.GetActivityInfo(component, PackageManager.ComponentInfoFlags.Of(0))
				: packageManager.GetActivityInfo(component, 0);

			return activity is not null;
		}
		catch (PackageManager.NameNotFoundException)
		{
			return false;
		}
	}

	private async Task ReceiveAsync(Context context, IntentContent content, ShareInbox.Arrival arrival, Action completed)
	{
		ReceivedShare? share = null;

		try
		{
			share = await Task.Run(() => Read(context, content)).ConfigureAwait(false);
		}
		finally
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				try
				{
					arrival.Complete(this, share, HasWindow());
				}
				finally
				{
					completed();
				}
			});
		}
	}

	private sealed record IntentContent(IReadOnlyList<string> Texts, IReadOnlyList<Android.Net.Uri> Streams, string? Title, string? ContentType);
}
