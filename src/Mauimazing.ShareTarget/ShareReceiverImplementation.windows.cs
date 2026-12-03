using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.ShareTarget;

internal sealed partial class ShareReceiverImplementation
{
	public bool IsSupported => AppInfo.Current.PackagingModel == AppPackagingModel.Packaged;
}
