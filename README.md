# Mauimazing.ShareTarget

[![NuGet](https://img.shields.io/nuget/v/Com.Mauimazing.ShareTarget)](https://www.nuget.org/packages/Com.Mauimazing.ShareTarget)
[![CI](https://github.com/mauimazing/Mauimazing.ShareTarget/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.ShareTarget/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.ShareTarget/blob/main/LICENSE)

Share target for .NET MAUI. One `IShareReceiver` API to receive the text, links and files that other apps share with your app through the share sheet. It works on Android.
Learn more at [mauimazing.com/docs/plugins/share-target](https://mauimazing.com/docs/plugins/share-target).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.ShareTarget/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **One API for every platform.** Shared code uses `IShareReceiver` and needs no `#if` blocks.
- **Content types declared once.** One `MauimazingShareTargetContentTypes` property in the project file lists what your app accepts. The package writes the entry in the Android app manifest for you.
- **No code in your activity.** The package brings the activity that receives a share and then opens your app.
- **Text, links and files.** A share arrives as `SharedText`, `SharedLink` and `SharedFile` items. A file is a copy in the cache folder of your app, with its name and its content type.
- **No share is lost at startup.** A share that arrives while your app has no window, such as the one that starts it, waits for `GetPendingAsync`. `ShareReceived` reports the shares after that.
- **Support detection.** `IsSupported` tells you whether your app can receive shared content on the device.
- **Dependency injection or static access.** Register with `UseMauimazingShareTarget()` and inject `IShareReceiver`, or use `ShareReceiver.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

An app can receive shared content on Android, once it declares at least one content type. On iOS, Mac Catalyst and Windows the package builds and `IsSupported` is `false`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.ShareTarget/tree/main/samples) folder has a .NET MAUI app that accepts text, links, images and PDF files on Android and lists every share it receives. The [sample README](https://github.com/mauimazing/Mauimazing.ShareTarget/blob/main/samples/README.md) explains how to run it and how to share something with it.

## Guides

- [Declare content types](https://mauimazing.com/docs/plugins/share-target/declare-content-types), the property and what the share sheet of Android does with it
- [Receive shared content](https://mauimazing.com/docs/plugins/share-target/receive-shared-content), the event, the share that starts the app, and the files
- [Installation](https://mauimazing.com/docs/plugins/share-target/installation), the registration and the first share

## Installation

```shell
dotnet add package Com.Mauimazing.ShareTarget
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.ShareTarget;

builder
    .UseMauiApp<App>()
    .UseMauimazingShareTarget();
```

Then list the content types that your app accepts in its project file, as MIME types:

```xml
<PropertyGroup>
    <MauimazingShareTargetContentTypes>text/plain;image/*;application/pdf</MauimazingShareTargetContentTypes>
</PropertyGroup>
```

Android needs no changes to the manifest and no code in `MainActivity`. The package adds its own activity with an intent filter for these types.

## Usage

### Receive a share

Inject `IShareReceiver`, add a handler to `ShareReceived`, and ask for the shares that arrived while the app had no window. The share that starts your app is one of those:

```csharp
public class InboxViewModel
{
    private readonly IShareReceiver _shareReceiver;

    public InboxViewModel(IShareReceiver shareReceiver)
    {
        _shareReceiver = shareReceiver;
        _shareReceiver.ShareReceived += (_, e) => Show(e.Share);
    }

    public async Task LoadAsync()
    {
        if (!_shareReceiver.IsSupported)
        {
            return;
        }

        foreach (var share in await _shareReceiver.GetPendingAsync())
        {
            Show(share);
        }
    }
}
```

Register the view model as a singleton, so that one handler lives as long as the app, and call `LoadAsync` each time its page appears. On Android, a share that opens the app after the back button closed its page waits for that call too. `ShareReceived` is raised on the main thread while the app has a window, so you can navigate from your handler. Every share reaches your app once, through the event or through `GetPendingAsync`.

### Read the items

A share has a `Title`, when the sharing app gave one, and a list of `Items`. A text that is one web address arrives as a `SharedLink`:

```csharp
private void Show(ReceivedShare share)
{
    foreach (var item in share.Items)
    {
        switch (item)
        {
            case SharedText text:
                Notes.Add(text.Text);
                break;
            case SharedLink link:
                Bookmarks.Add(link.Uri);
                break;
            case SharedFile file:
                Files.Add(file.FilePath, file.ContentType);
                break;
        }
    }
}
```

A `SharedFile` is a copy in the cache folder of your app. The plugin deletes the copies from earlier runs of the app, so move a file that your app keeps.

### Check for support

Read `IsSupported` before you show anything that has to do with shared content. It is `false` until your app declares a content type:

```csharp
public bool ShowInbox => _shareReceiver.IsSupported;
```

### Use it without dependency injection

`ShareReceiver.Default` is the same instance that dependency injection resolves:

```csharp
ShareReceiver.Default.ShareReceived += OnShareReceived;
```

## Documentation

See [mauimazing.com/docs/plugins/share-target](https://mauimazing.com/docs/plugins/share-target) for the members and types, the build property and the build errors.

## Development

You need the .NET SDK pinned in `global.json`, the .NET MAUI workload (`dotnet workload install maui`) and, for iOS and Mac Catalyst, the Xcode version that the workload requires. The Windows target only builds on Windows.

```shell
dotnet build Mauimazing.ShareTarget.slnx
dotnet test --project tests/Mauimazing.ShareTarget.Tests
```

Platform code is split by filename suffix: `*.android.cs`, `*.ios.cs`, `*.maccatalyst.cs`, `*.macios.cs` for iOS and Mac Catalyst, `*.windows.cs`, and `*.net.cs` for the plain `net10.0` target that the unit tests run.

Pull requests are squash-merged, so the title follows [Conventional Commits](https://www.conventionalcommits.org): `feat:` and `fix:` cause a release, `docs:`, `chore:`, `ci:`, `test:` and `refactor:` don't. [release-please](https://github.com/googleapis/release-please) keeps a release pull request with the next version and the changelog, and merging it publishes the package to NuGet. The versions follow [Semantic Versioning](https://semver.org) and are listed on the [releases page](https://github.com/mauimazing/Mauimazing.ShareTarget/releases).

Report bugs and request features in [GitHub Issues](https://github.com/mauimazing/Mauimazing.ShareTarget/issues).

## License

See [LICENSE](https://github.com/mauimazing/Mauimazing.ShareTarget/blob/main/LICENSE).
