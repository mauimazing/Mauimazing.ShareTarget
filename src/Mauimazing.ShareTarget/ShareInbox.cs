namespace Mauimazing.ShareTarget;

internal sealed class ShareInbox
{
	private readonly Lock _gate = new();

	private readonly List<ReceivedShare> _pending = [];

	private readonly List<Task> _arrivals = [];

	private EventHandler<ShareReceivedEventArgs>? _shareReceived;

	public event EventHandler<ShareReceivedEventArgs>? ShareReceived
	{
		add
		{
			lock (_gate)
			{
				_shareReceived += value;
			}
		}

		remove
		{
			lock (_gate)
			{
				_shareReceived -= value;
			}
		}
	}

	public Arrival BeginArrival(bool hasWindow)
	{
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		lock (_gate)
		{
			_arrivals.Add(completion.Task);

			return new Arrival(this, completion, hasWindow && _shareReceived is not null);
		}
	}

	public async Task<IReadOnlyList<ReceivedShare>> GetPendingAsync(CancellationToken cancellationToken)
	{
		Task[] arrivals;

		lock (_gate)
		{
			arrivals = [.. _arrivals];
		}

		await Task.WhenAll(arrivals).WaitAsync(cancellationToken).ConfigureAwait(false);

		lock (_gate)
		{
			ReceivedShare[] pending = [.. _pending];

			_pending.Clear();

			return pending;
		}
	}

	private void EndArrival(TaskCompletionSource completion, bool canRaise, object sender, ReceivedShare? share)
	{
		EventHandler<ShareReceivedEventArgs>? handlers = null;

		lock (_gate)
		{
			if (!_arrivals.Remove(completion.Task))
			{
				return;
			}

			if (share is not null)
			{
				handlers = canRaise ? _shareReceived : null;

				if (handlers is null)
				{
					_pending.Add(share);
				}
			}
		}

		try
		{
			if (handlers is not null && share is not null)
			{
				handlers(sender, new ShareReceivedEventArgs(share));
			}
		}
		finally
		{
			completion.TrySetResult();
		}
	}

	internal sealed class Arrival
	{
		private readonly ShareInbox _inbox;

		private readonly TaskCompletionSource _completion;

		private readonly bool _couldRaise;

		internal Arrival(ShareInbox inbox, TaskCompletionSource completion, bool couldRaise)
		{
			_inbox = inbox;
			_completion = completion;
			_couldRaise = couldRaise;
		}

		public void Complete(object sender, ReceivedShare? share, bool hasWindow) =>
			_inbox.EndArrival(_completion, _couldRaise && hasWindow, sender, share);
	}
}
