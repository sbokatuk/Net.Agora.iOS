## What's changed

`Net.Agora.Fastboard.iOS` advances to **1.4.8.1**, built from netless-io/fastboard-iOS at the pinned
revision behind tag 1.4.8, through the `AgoraFastboardBridge` Swift shim. The Whiteboard library
embedded in it moves from 2.16.145 to **2.16.153**. This is the bump the daily upstream check asked
for in [#33](https://github.com/sbokatuk/Net.Agora.iOS/issues/33).

The .NET API is unchanged: the shim's generated header matches 1.4.6.1's apart from one comment.
One thing a caller can now do is join a room in netless's Frankfurt region.

### Region `eu`

Fastboard 1.4.7 adds a Europe (Frankfurt) region and deprecates London.
`AgoraFastboardConfiguration.Region` now accepts `eu`, the same key the whiteboard SDK uses for that
region; until now any key the shim didn't know fell back to China, so a Frankfurt room couldn't be
joined. `gb-lon` still selects London, because a room can only be joined from the region it was
created in.

### Fastboard 1.4.7 and 1.4.8

Fastboard's changelog for these two releases is mostly its Whiteboard dependency: 1.4.7 moves it to
2.16.152 and 1.4.8 to 2.16.153. 1.4.7 also delivers a cached preload result to a common callback
delegate set after the SDK was created, and fixes a black screen and the toolbar's binding after a
rebuild in its own example app. The shim sets no common callback delegate, so the first doesn't
reach this package.

### The embedded Whiteboard, 2.16.145 to 2.16.153

Eight netless releases. 2.16.153 is tagged but, when this was released, not yet on CocoaPods trunk;
Fastboard 1.4.8 requires it exactly, and SwiftPM takes it from the tag. Among the changes a board
inside Fastboard may show:

- The SDK reads optional per-region configuration from netless's storage when joining, with a
  five-second timeout (2.16.146).
- Joining again after leaving, after the board's host is destroyed, and after the page reloads
  works, and a stale room's callbacks are ignored (2.16.147, 2.16.150).
- Errors from the web side's room calls are reported as errors instead of being decoded as results
  (2.16.150).
- Replacing a socket that has already closed no longer waits out a close timeout (2.16.151).
- When iOS ends the web view's content process, the room now says so (2.16.152). Fastboard then
  disconnects, and a joined board reports `FastboardPhaseDidChange` with `Disconnected` and
  `FastboardDidFail` with Fastboard's disconnection message, `Disconnected with room` in English.
  netless's header says that board can't be used again: create a new `AgoraFastboard` to join.

Optional resource preloading (2.16.148, 2.16.149), room initialisation progress (2.16.152) and
upload queue events (2.16.153) are new upstream API that the shim doesn't expose.

The embedded web bundle moves to `white-web-sdk` 2.16.64, `window-manager` 1.0.30,
`appliance-plugin` 1.1.50 and `app-slide` 0.2.111.

### Build

`native/AgoraFastboardBridge/Package.resolved` was re-locked for 1.4.8: Whiteboard-iOS 2.16.153 at
`a03e5373`, with the same `DSBridge-IOS` 4.0.2 and `White_YYModel` 1.0.7 as before.

### Sample

`Net.Agora.Sample.Fastboard.iOS` can start with its fields filled in from the build, from the same
values as the Whiteboard sample. Nothing is set by default, so an ordinary build is unchanged. See
`samples/Directory.Build.targets` in the repository.

## Packages

| Package | Version | Native |
| --- | --- | --- |
| `Net.Agora.Fastboard.iOS` | 1.4.8.1 | netless-io/fastboard-iOS 1.4.8 (commit `b473f5be`) with Whiteboard-iOS 2.16.153, built from source via AgoraFastboardBridge |

Target frameworks: `net8.0-ios18.0`, `net9.0-ios18.0`, `net10.0-ios26.0`.

Reminder for consumers: the package ships `Fastboard_Fastboard.bundle` and
`Whiteboard_Whiteboard.bundle` as content plus a `buildTransitive` targets file that declares them as
`BundleResource` items in your app; `ExcludeAssets="buildTransitive"` gives a blank toolbar with no
error.
Referencing `Net.Agora.Whiteboard.iOS` alongside this package is not supported — this static library
already contains Whiteboard's objects and both declare the same bundle.

## Tested

Before release, on iOS 26.5 simulators: the device suite on net8, net9 and net10 reports the
embedded Whiteboard as 2.16.153 and passes its join, threading and message checks. The sample joined
a live room outside China on net8 and net9, through read-only and back, a red pencil, leaving and
joining again. A stroke drawn in the net9 sample appeared on a `Net.Agora.Whiteboard.iOS` client in
the same room, and undoing it cleared it there. The new `eu` key was not tried against a live
Frankfurt room.
