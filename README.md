# Mauimazing.ShareTarget

[![NuGet](https://img.shields.io/nuget/v/Mauimazing.ShareTarget)](https://www.nuget.org/packages/Mauimazing.ShareTarget)
[![CI](https://github.com/mauimazing/Mauimazing.ShareTarget/actions/workflows/ci.yml/badge.svg)](https://github.com/mauimazing/Mauimazing.ShareTarget/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](https://github.com/mauimazing/Mauimazing.ShareTarget/blob/main/LICENSE)

Share target for .NET MAUI. `IShareReceiver` is one API for the share sheet of each platform, where other apps share content with your app. It works on Android, iOS and Windows.
Learn more at [mauimazing.com/docs/plugins/share-target](https://mauimazing.com/docs/plugins/share-target).

[![Plugins for .NET MAUI. One API for Android, iOS, Mac Catalyst and Windows. Get started.](https://raw.githubusercontent.com/mauimazing/Mauimazing.ShareTarget/main/assets/readme-banner-lagoon.svg)](https://mauimazing.com/)

## Features

- **One API for every platform.** Shared code uses `IShareReceiver` and needs no `#if` blocks.
- **Support detection.** `IsSupported` tells you whether your app can receive shared content on the platform.
- **Dependency injection or static access.** Register with `UseMauimazingShareTarget()` and inject `IShareReceiver`, or use `ShareReceiver.Default`.
- **No third-party dependencies.** The package depends only on .NET MAUI and is MIT licensed.
- **Native AOT and trimming compatible.** The AOT and trimming analyzers run on every build.
- **Nullable annotations and XML documentation** for every public API.
- **Source Link and symbol packages**, so you can step into the library source while debugging.

## Compatibility

| Plugin | .NET MAUI | Android                | iOS          | Mac Catalyst | Windows              |
| ------ | --------- | ---------------------- | ------------ | ------------ | -------------------- |
| 0.x    | 10        | 5.0 (API 21) and later | 15 and later | 15 and later | 10.0.17763 and later |

`IShareReceiver.IsSupported` is `true` on Android and iOS, and on Windows in a packaged app. On Mac Catalyst the package builds and `IsSupported` is `false`.

## Demo

The [`samples`](https://github.com/mauimazing/Mauimazing.ShareTarget/tree/main/samples) folder has a .NET MAUI app for Android, iOS, Mac Catalyst and Windows that shows what the plugin detects on your device. The [sample README](https://github.com/mauimazing/Mauimazing.ShareTarget/blob/main/samples/README.md) explains how to run it on each platform.

## Guides

- [Installation](https://mauimazing.com/docs/plugins/share-target/installation), the package and the registration

## Installation

```shell
dotnet add package Mauimazing.ShareTarget
```

Register the plugin in `MauiProgram.cs`:

```csharp
using Mauimazing.ShareTarget;

builder
    .UseMauiApp<App>()
    .UseMauimazingShareTarget();
```

## Usage

### Check for support

Inject `IShareReceiver` and read `IsSupported` before you show anything that has to do with shared content:

```csharp
public class InboxViewModel(IShareReceiver shareReceiver)
{
    public bool ShowSharedContent => shareReceiver.IsSupported;
}
```

### Use it without dependency injection

`ShareReceiver.Default` is the same instance that dependency injection resolves:

```csharp
var isSupported = ShareReceiver.Default.IsSupported;
```

## Documentation

See [mauimazing.com/docs/plugins/share-target](https://mauimazing.com/docs/plugins/share-target) for the members and types, and for the value of `IsSupported` on each platform.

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
