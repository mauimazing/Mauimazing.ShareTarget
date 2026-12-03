using Android.Content;
using Android.Runtime;

namespace Mauimazing.ShareTarget;

[Register(JavaName)]
internal sealed class ShareTargetActivity : Activity
{
	public const string JavaName = "mauimazing.sharetarget.ShareTargetActivity";

	private static ShareTargetActivity? _current;

	private static int _arrivals;

	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);

		_current = this;

		if (savedInstanceState is null)
		{
			Receive(Intent);
		}
		else
		{
			FinishWhenIdle();
		}
	}

	protected override void OnNewIntent(Intent? intent)
	{
		base.OnNewIntent(intent);

		Receive(intent);
	}

	protected override void OnDestroy()
	{
		if (ReferenceEquals(_current, this))
		{
			_current = null;
		}

		base.OnDestroy();
	}

	private static void OnArrivalCompleted()
	{
		_arrivals--;

		FinishWhenIdle();
	}

	private static void FinishWhenIdle()
	{
		if (_arrivals == 0)
		{
			_current?.FinishAndRemoveTask();
		}
	}

	private void Receive(Intent? intent)
	{
		if (intent is not null
			&& ShareReceiver.Default is ShareReceiverImplementation receiver
			&& receiver.TryReceive(ApplicationContext ?? this, intent, OnArrivalCompleted))
		{
			_arrivals++;
		}

		ShowApp();
		FinishWhenIdle();
	}

	private void ShowApp()
	{
		if (PackageName is { } packageName && PackageManager?.GetLaunchIntentForPackage(packageName) is { } launchIntent)
		{
			StartActivity(launchIntent);
		}
	}
}
