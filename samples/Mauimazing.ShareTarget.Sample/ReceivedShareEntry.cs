namespace Mauimazing.ShareTarget.Sample;

public sealed class ReceivedShareEntry
{
	public ReceivedShareEntry(ReceivedShare share, string source)
	{
		ArgumentNullException.ThrowIfNull(share);

		Heading = $"{DateTime.Now:T} through {source}";
		Title = share.Title;
		Items = [.. share.Items.Select(static item => new SharedItemEntry(item))];
	}

	public string Heading { get; }

	public string? Title { get; }

	public bool HasTitle => !string.IsNullOrEmpty(Title);

	public IReadOnlyList<SharedItemEntry> Items { get; }
}
