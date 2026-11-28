## What's changed

`Net.Agora.Whiteboard.iOS` moves to **2.16.150.1**: the native pin advances from
netless-io/Whiteboard-iOS 2.16.147 to **2.16.150** (netless released it on 2026-11-13), and the
binding revision stays at 1 on the new line. This is the bump the daily upstream check asked for in
[#30](https://github.com/sbokatuk/Net.Agora.iOS/issues/30).

### Upstream 2.16.148 to 2.16.150

Three netless releases, taken here at once. 2.16.148 never reached CocoaPods trunk; its changes
ship in 2.16.149. The ones a consumer may notice:

- **Rejoining a room (2.16.150).** Destroying the board's host now releases its hold on the room
  straight away, so a new board doesn't wait for the old one's leave to time out. Joining again on
  the same view, after leaving, and after the page reloads or navigates all work. If leaving the
  previous room fails or times out, the new join goes ahead and the old room's callbacks are
  ignored.
- **Room API errors (2.16.150).** An error the web side returns is reported as an error, instead of
  being decoded as if it were the result. `insertText:` keeps its non-null callback, which now gets
  an empty string on failure.
- **Optional preloading (2.16.148, 2.16.149).** The SDK can prepare its resources before a room is
  joined: the room model, built-in apps such as Slide, and the appliance plugin's workers. All of it
  is off unless you turn it on, and it never holds up a join.

The embedded web bundle moves with them: `white-web-sdk` 2.16.63, `window-manager` 1.0.29,
`appliance-plugin` 1.1.49 and `app-slide` 0.2.109.

### Binding

Nothing that is bound changed, and the package's public API is identical to 2.16.147.1. The new
upstream API stays unbound, as most of netless's surface does in this binding: the preparation
calls on `WhiteSDK` (`prepareWithCompletionHandler:`, `prepareWithTimeout:completionHandler:`,
`cancelPreparation`, `preparationInfo`), `WhitePreloadResult` and `onPreloadStateChange:`, the
preload switches on `WhiteSdkConfiguration`, and `WhiteSlideAppParams.enableSharedMediaVolume`.

### Sample

`Net.Agora.Sample.Whiteboard.iOS` can start with its fields filled in from the build, as the
Android samples already can. Nothing is set by default, so an ordinary build is unchanged. See
`samples/Directory.Build.targets` in the repository.

### Build

`native/Whiteboard/Package.resolved` was re-locked for this version. It resolves the same
`DSBridge-IOS` 4.0.2 and `White_YYModel` 1.0.7 as before.

## Packages

| Package | Version | Native |
| --- | --- | --- |
| `Net.Agora.Whiteboard.iOS` | 2.16.150.1 | netless-io/Whiteboard-iOS 2.16.150, built from source (commit `36fdc95b`) |

Target frameworks: `net8.0-ios18.0`, `net9.0-ios18.0`, `net10.0-ios26.0`.

Reminder for consumers: the package ships `Whiteboard_Whiteboard.bundle` as content plus a
`buildTransitive` targets file that declares it as a `BundleResource` in your app. The library looks
the bundle up by that exact name, so referencing the package with
`ExcludeAssets="buildTransitive"` gives a blank board with no error. Referencing
`Net.Agora.Fastboard.iOS` alongside this package is not supported: Fastboard's static library
already contains Whiteboard's objects, at the version fastboard-iOS resolves rather than this one,
and both declare the same bundle.

## Tested

Before release, on iOS 26.5 simulators: the device suite on net8, net9 and net10 reports native
version 2.16.150. The sample joined a live room outside China on net8 and net9. Strokes went both
ways between it and an Android client, and between the net8 and net9 clients, and leaving and
joining again worked on both.
