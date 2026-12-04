## What's changed

`Net.Agora.Whiteboard.iOS` moves to **2.16.152.1**: the native pin advances from
netless-io/Whiteboard-iOS 2.16.150 to **2.16.152** (netless published it on 2026-12-02), and the
binding revision stays at 1 on the new line. This is the bump the daily upstream check asked for in
[#32](https://github.com/sbokatuk/Net.Agora.iOS/issues/32), which named 2.16.151; 2.16.152 followed
before the bump was made.

### Upstream 2.16.151 and 2.16.152

Two netless releases, taken here at once. The ones a consumer may notice:

- **Reconnecting (2.16.151).** The embedded web bundle gives `WebSocket` its standard state
  constants back, so replacing a socket that has already closed no longer waits out a close
  timeout first. A socket that is still closing is waited for as before.
- **The board's web process exiting (2.16.152).** When iOS ends the web view's content process, the
  room's `WhiteRoomCallbackDelegate` now hears about it: `FirePhaseChanged` with `Disconnected`
  (unless the room was already disconnected), then `FireDisconnectWithError` with
  `Renderer exited; local host has been destroyed`. Before, only
  `WhiteCommonCallbackDelegate.ThrowError` did. That board can't be used again: create a new
  `WhiteBoardView` and `WhiteSDK` and join again.
- **Slide errors (2.16.152).** An error type the SDK doesn't know is reported as `UNKNOWN`, and a
  missing or invalid slide index as -1.

The embedded web bundle moves to `white-web-sdk` 2.16.64, `window-manager` 1.0.30,
`appliance-plugin` 1.1.50 and `app-slide` 0.2.111.

### Binding

Nothing that is bound changed, and no declaration was added to the binding. What upstream added
stays unbound, as most of netless's surface does in this binding: the room initialisation progress
callback (`onRoomInitializationProgress:` and `WhiteRoomInitializationProgressEvent`), the per-room
`actionQueue` option on `WhiteRoomConfig`, and nineteen more Slide options on `WhiteSlideAppParams`
with `WhiteSlideFixedFrameSize`. The one new delegate method, `onRoomInitializationProgress:`, is
optional, so existing delegate implementations don't need to change.

### Build

`native/Whiteboard/Package.resolved` was re-locked for this version. It resolves the same
`DSBridge-IOS` 4.0.2 and `White_YYModel` 1.0.7 as before.

## Packages

| Package | Version | Native |
| --- | --- | --- |
| `Net.Agora.Whiteboard.iOS` | 2.16.152.1 | netless-io/Whiteboard-iOS 2.16.152, built from source (commit `0fd63f04`) |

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
version 2.16.152. The sample joined a live room outside China on net8 and net9, strokes went both
ways between the two, and leaving and joining again worked on both.
