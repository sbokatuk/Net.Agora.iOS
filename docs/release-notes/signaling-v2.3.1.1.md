# Agora Signaling 2.3.1.1

Ships the iOS device and simulator slices of Agora RTM 2.3.1 from the official SwiftPM binary. Signaling shares AOSL 1.3.16 with the RTC bindings.

RTM now delivers connection updates to `DidReceiveLinkStateEvent`. Override this delegate method and use the event’s current state and reason code.
