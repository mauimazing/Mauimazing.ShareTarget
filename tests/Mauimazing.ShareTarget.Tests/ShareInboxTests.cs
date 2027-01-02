namespace Mauimazing.ShareTarget.Tests;

public sealed class ShareInboxTests
{
	private readonly object _sender = new();

	[Fact]
	public async Task Complete_WithoutHandlerAtArrival_KeepsTheShareForGetPendingAsync()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");

		inbox.BeginArrival(hasWindow: true).Complete(_sender, share, hasWindow: true);

		Assert.Same(share, Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken)));
	}

	[Fact]
	public async Task Complete_WithHandlerAtArrival_RaisesShareReceivedAndKeepsNothing()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");
		object? sender = null;
		ReceivedShare? received = null;

		inbox.ShareReceived += (source, e) =>
		{
			sender = source;
			received = e.Share;
		};
		inbox.BeginArrival(hasWindow: true).Complete(_sender, share, hasWindow: true);

		Assert.Same(_sender, sender);
		Assert.Same(share, received);
		Assert.Empty(await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task Complete_HandlerAddedAfterArrival_KeepsTheShareForGetPendingAsync()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");
		var raised = 0;

		var arrival = inbox.BeginArrival(hasWindow: true);
		inbox.ShareReceived += (_, _) => raised++;
		arrival.Complete(_sender, share, hasWindow: true);

		Assert.Equal(0, raised);
		Assert.Same(share, Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken)));
	}

	[Fact]
	public async Task Complete_HandlerRemovedAfterArrival_KeepsTheShareForGetPendingAsync()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");
		var raised = 0;

		void OnShareReceived(object? sender, ShareReceivedEventArgs e) => raised++;

		inbox.ShareReceived += OnShareReceived;
		var arrival = inbox.BeginArrival(hasWindow: true);
		inbox.ShareReceived -= OnShareReceived;
		arrival.Complete(_sender, share, hasWindow: true);

		Assert.Equal(0, raised);
		Assert.Same(share, Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken)));
	}

	[Fact]
	public async Task Complete_HandlerRemovedBeforeArrival_KeepsTheShareForGetPendingAsync()
	{
		var inbox = new ShareInbox();
		var raised = 0;

		void OnShareReceived(object? sender, ShareReceivedEventArgs e) => raised++;

		inbox.ShareReceived += OnShareReceived;
		inbox.ShareReceived -= OnShareReceived;
		inbox.BeginArrival(hasWindow: true).Complete(_sender, CreateShare("first"), hasWindow: true);

		Assert.Equal(0, raised);
		Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
	}

	[Theory]
	[InlineData(false, false)]
	[InlineData(false, true)]
	[InlineData(true, false)]
	public async Task Complete_WithoutWindowAtArrivalOrCompletion_KeepsTheShareForGetPendingAsync(bool hasWindowAtArrival, bool hasWindowAtCompletion)
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");
		var raised = 0;

		inbox.ShareReceived += (_, _) => raised++;
		inbox.BeginArrival(hasWindowAtArrival).Complete(_sender, share, hasWindowAtCompletion);

		Assert.Equal(0, raised);
		Assert.Same(share, Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken)));
	}

	[Fact]
	public async Task GetPendingAsync_WhileAShareWithoutWindowArrives_WaitsForItAndReturnsIt()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");

		inbox.ShareReceived += (_, _) => Assert.Fail("The share has to wait.");
		var arrival = inbox.BeginArrival(hasWindow: false);
		var pending = inbox.GetPendingAsync(TestContext.Current.CancellationToken);

		Assert.False(pending.IsCompleted);

		arrival.Complete(_sender, share, hasWindow: true);

		Assert.Same(share, Assert.Single(await pending));
	}

	[Fact]
	public async Task Complete_WithTwoHandlers_RaisesBoth()
	{
		var inbox = new ShareInbox();
		var raised = 0;

		inbox.ShareReceived += (_, _) => raised++;
		inbox.ShareReceived += (_, _) => raised++;
		inbox.BeginArrival(hasWindow: true).Complete(_sender, CreateShare("first"), hasWindow: true);

		Assert.Equal(2, raised);
		Assert.Empty(await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task Complete_WithoutShare_DeliversNothing()
	{
		var inbox = new ShareInbox();
		var raised = 0;

		inbox.ShareReceived += (_, _) => raised++;
		inbox.BeginArrival(hasWindow: true).Complete(_sender, null, hasWindow: true);

		Assert.Equal(0, raised);
		Assert.Empty(await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task Complete_Twice_DeliversTheShareOnce()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");
		var arrival = inbox.BeginArrival(hasWindow: true);

		arrival.Complete(_sender, share, hasWindow: true);
		arrival.Complete(_sender, share, hasWindow: true);

		Assert.Same(share, Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken)));
	}

	[Fact]
	public async Task Complete_HandlerThrows_EndsTheArrival()
	{
		var inbox = new ShareInbox();

		inbox.ShareReceived += (_, _) => throw new InvalidOperationException();
		var arrival = inbox.BeginArrival(hasWindow: true);

		Assert.Throws<InvalidOperationException>(() => arrival.Complete(_sender, CreateShare("first"), hasWindow: true));
		Assert.Empty(await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task GetPendingAsync_SeveralShares_ReturnsThemOldestFirstAndOnce()
	{
		var inbox = new ShareInbox();
		var first = CreateShare("first");
		var second = CreateShare("second");

		inbox.BeginArrival(hasWindow: true).Complete(_sender, first, hasWindow: true);
		inbox.BeginArrival(hasWindow: true).Complete(_sender, second, hasWindow: true);

		Assert.Equal([first, second], await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
		Assert.Empty(await inbox.GetPendingAsync(TestContext.Current.CancellationToken));
	}

	[Fact]
	public async Task GetPendingAsync_WhileAShareArrives_WaitsForItAndReturnsIt()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");

		var arrival = inbox.BeginArrival(hasWindow: true);
		var pending = inbox.GetPendingAsync(TestContext.Current.CancellationToken);

		Assert.False(pending.IsCompleted);

		arrival.Complete(_sender, share, hasWindow: true);

		Assert.Same(share, Assert.Single(await pending));
	}

	[Fact]
	public async Task GetPendingAsync_WhileAShareForTheHandlerArrives_WaitsUntilTheEventWasRaised()
	{
		var inbox = new ShareInbox();
		var raised = 0;

		inbox.ShareReceived += (_, _) => raised++;
		var arrival = inbox.BeginArrival(hasWindow: true);
		var pending = inbox.GetPendingAsync(TestContext.Current.CancellationToken);

		Assert.False(pending.IsCompleted);

		arrival.Complete(_sender, CreateShare("first"), hasWindow: true);

		Assert.Empty(await pending);
		Assert.Equal(1, raised);
	}

	[Fact]
	public async Task GetPendingAsync_AfterAnArrivalCompleted_DoesNotWait()
	{
		var inbox = new ShareInbox();

		inbox.BeginArrival(hasWindow: true).Complete(_sender, null, hasWindow: true);

		var pending = inbox.GetPendingAsync(TestContext.Current.CancellationToken);

		Assert.True(pending.IsCompletedSuccessfully);
		Assert.Empty(await pending);
	}

	[Fact]
	public async Task GetPendingAsync_CanceledWhileAShareArrives_IsCanceledAndKeepsTheShares()
	{
		var inbox = new ShareInbox();
		var share = CreateShare("first");
		using var cancellationTokenSource = new CancellationTokenSource();

		inbox.BeginArrival(hasWindow: true).Complete(_sender, share, hasWindow: true);
		var arrival = inbox.BeginArrival(hasWindow: true);
		var pending = inbox.GetPendingAsync(cancellationTokenSource.Token);
		await cancellationTokenSource.CancelAsync();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);

		arrival.Complete(_sender, null, hasWindow: true);

		Assert.Same(share, Assert.Single(await inbox.GetPendingAsync(TestContext.Current.CancellationToken)));
	}

	private static ReceivedShare CreateShare(string text) => new([new SharedText(text)], null);
}
