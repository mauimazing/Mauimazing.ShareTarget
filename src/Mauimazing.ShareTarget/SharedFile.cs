namespace Mauimazing.ShareTarget;

/// <summary>
/// A file that another app shared with the app.
/// </summary>
/// <remarks>
/// The file is a copy in the cache folder of the app, so the app can read it for as long as it runs. The plugin
/// deletes the copies from earlier runs of the app when a share with a file arrives. Move or copy a file that the
/// app keeps.
/// </remarks>
public sealed class SharedFile : SharedItem
{
	/// <summary>
	/// Initializes a new instance of the <see cref="SharedFile"/> class.
	/// </summary>
	/// <param name="filePath">The full path of the file.</param>
	/// <param name="contentType">The MIME type of the file, or <see langword="null"/> when it is unknown.</param>
	/// <exception cref="ArgumentNullException"><paramref name="filePath"/> is <see langword="null"/>.</exception>
	/// <exception cref="ArgumentException"><paramref name="filePath"/> is empty.</exception>
	public SharedFile(string filePath, string? contentType)
	{
		ArgumentException.ThrowIfNullOrEmpty(filePath);

		FilePath = filePath;
		ContentType = contentType;
	}

	/// <summary>
	/// Gets the full path of the file. Its file name is the name that the sharing app gave the file.
	/// </summary>
	public string FilePath { get; }

	/// <summary>
	/// Gets the MIME type of the file, such as <c>image/png</c>, or <see langword="null"/> when the sharing app
	/// didn't tell it.
	/// </summary>
	public string? ContentType { get; }
}
