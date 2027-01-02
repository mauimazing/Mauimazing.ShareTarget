# Mauimazing.ShareTarget sample app

A small .NET MAUI app that shows how to use Mauimazing.ShareTarget. On Android it accepts text, links, images and PDF files from other apps and lists every share it receives. Use it to try the plugin before you add it to your own app, or to test changes to the library. It references the library source, so every change under `src/` shows up the next time you run it.

## What it shows

- **Share target support:** whether the app can receive shared content on the device (`IShareReceiver.IsSupported`). It is `true` on Android and `false` on iOS, Mac Catalyst and Windows.
- **Received:** every share with its title and its items: the text of a `SharedText`, the address of a `SharedLink`, and the name, content type and size of a `SharedFile`, with a preview for an image. Two counters show how each share arrived, through `ShareReceived` or through `GetPendingAsync`.
- **API:** the calls the app makes and what they return on this device: the injected `IShareReceiver`, the static `ShareReceiver.Default`, and a check that both return the same instance.
- **Device:** platform, OS version, model, idiom and whether it runs on a physical device or an emulator/simulator.

The interesting code is in these places:

| File | What it does |
| ---- | ------------ |
| [`Mauimazing.ShareTarget.Sample.csproj`](Mauimazing.ShareTarget.Sample/Mauimazing.ShareTarget.Sample.csproj) | Lists the accepted content types in `MauimazingShareTargetContentTypes` |
| [`MauiProgram.cs`](Mauimazing.ShareTarget.Sample/MauiProgram.cs) | Registers the plugin with `UseMauimazingShareTarget()`, and the view model as a singleton, so that its handler lives as long as the app |
| [`MainViewModel.cs`](Mauimazing.ShareTarget.Sample/MainViewModel.cs) | Handles `ShareReceived` and calls `GetPendingAsync` when the page appears |
| [`SharedItemEntry.cs`](Mauimazing.ShareTarget.Sample/SharedItemEntry.cs) | Reads a `SharedText`, a `SharedLink` and a `SharedFile` |

## Share something with it

Run the app on Android once, so that it is installed. Then open another app, for example a browser or the gallery, share a page or a photo, and pick **ShareTarget Sample** in the share sheet. The sample opens and shows the share on top of its list.

- **While the sample runs**, a share arrives through `ShareReceived`.
- **When the sample is closed**, the share starts it and arrives through `GetPendingAsync`. Swipe the sample away in the list of recent apps to try it.
- **After the back button** closed the page, the sample still runs but has no window, so the share arrives through `GetPendingAsync` too.

## Requirements

- The .NET SDK pinned in [`global.json`](../global.json) and the MAUI workload: `dotnet workload install maui`
- **Android:** the Android SDK, plus an emulator or a phone with USB debugging enabled
- **iOS and Mac Catalyst:** a Mac with the Xcode version your MAUI workload requires
- **Windows:** Windows 10 version 1809 or later

## Run it

Run these commands from the repository root. You can also open `Mauimazing.ShareTarget.slnx` in Visual Studio, Rider or VS Code, pick `Mauimazing.ShareTarget.Sample` as the startup project, and choose a device.

### Android

Start an emulator or connect a phone, then run:

```shell
dotnet build samples/Mauimazing.ShareTarget.Sample -t:Run -f net10.0-android
```

If more than one device is connected, choose one with `adb devices` and add `-p:AdbTarget=-s%20<serial>`.

### iOS Simulator

```shell
dotnet build samples/Mauimazing.ShareTarget.Sample -t:Run -f net10.0-ios
```

The app opens in the default simulator. To pick a different one, find its UDID with `xcrun simctl list devices` and add `-p:_DeviceName=:v2:udid=<UDID>`.

### Mac

```shell
dotnet build samples/Mauimazing.ShareTarget.Sample -t:Run -f net10.0-maccatalyst
```

### Windows

The sample runs unpackaged on Windows, so it needs no MSIX package or signing certificate:

```shell
dotnet run --project samples/Mauimazing.ShareTarget.Sample -f net10.0-windows10.0.19041.0
```

## Troubleshooting

- **Android: `XA0137` (`run-as` failed) or "Activity class does not exist".** Unlock the emulator or phone and run again. Android doesn't create app data or start new apps until the device has been unlocked once after boot.
- **iOS or Mac Catalyst: "This version of .NET for iOS requires Xcode …".** Your Xcode doesn't match the installed workload. Install the Xcode version from the message, or update the workload with `dotnet workload update`.

## Using the plugin in your own app

The sample uses a project reference so it always builds against the latest library source. In your own app, install the NuGet package instead:

```shell
dotnet add package Com.Mauimazing.ShareTarget
```

Then follow [Installation](../README.md#installation) and [Usage](../README.md#usage) in the main README.
