namespace Mauimazing.ShareTarget.Sample;

public sealed class SharedItemEntry
{
	public SharedItemEntry(SharedItem item)
	{
		switch (item)
		{
			case SharedLink link:
				Kind = nameof(SharedLink);
				Detail = link.Uri.AbsoluteUri;
				break;

			case SharedFile file:
				Kind = nameof(SharedFile);
				Detail = Path.GetFileName(file.FilePath);
				Caption = $"{file.ContentType ?? "Unknown content type"}, {new FileInfo(file.FilePath).Length / 1024.0:N1} KB";
				Preview = file.ContentType?.StartsWith("image/", StringComparison.Ordinal) == true
					? ImageSource.FromFile(file.FilePath)
					: null;
				break;

			case SharedText text:
				Kind = nameof(SharedText);
				Detail = text.Text;
				break;

			default:
				throw new ArgumentException("The sample doesn't know this kind of shared item.", nameof(item));
		}
	}

	public string Kind { get; }

	public string Detail { get; }

	public string? Caption { get; }

	public bool HasCaption => Caption is not null;

	public ImageSource? Preview { get; }

	public bool HasPreview => Preview is not null;
}
