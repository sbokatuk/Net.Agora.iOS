namespace Net.Agora.Signaling.iOS {

	// AgoraRtmClientConnectionState — AgoraRtmEnumerates.h. The same five states, with the same
	// values, as the RTC engine's AgoraConnectionState.
	public enum AgoraRtmClientConnectionState : long {
		Disconnected = 1,
		Connecting = 2,
		Connected = 3,
		Reconnecting = 4,
		Failed = 5,
	}

	// AgoraRtmChannelType — AgoraRtmEnumerates.h.
	public enum AgoraRtmChannelType : long {
		None = 0,
		Message = 1,
		Stream = 2,
		User = 3,
	}

	public enum AgoraRtmLinkState : long {
		Idle = 0,
		Connecting = 1,
		Connected = 2,
		Disconnected = 3,
		Suspended = 4,
		Failed = 5,
	}

	public enum AgoraRtmLinkStateChangeReason : long {
		Unknown = 0,
		Login = 1,
		LoginSuccess = 2,
		LoginTimeout = 3,
		LoginNotAuthorized = 4,
		LoginRejected = 5,
		Relogin = 6,
		Logout = 7,
		AutoReconnect = 8,
		ReconnectTimeout = 9,
		ReconnectSuccess = 10,
		Join = 11,
		JoinSuccess = 12,
		JoinFailed = 13,
		Rejoin = 14,
		Leave = 15,
		InvalidToken = 16,
		TokenExpired = 17,
		InconsistentAppId = 18,
		InvalidChannelName = 19,
		InvalidUserId = 20,
		NotInitialized = 21,
		RtmServiceNotConnected = 22,
		ChannelInstanceExceedLimitation = 23,
		OperationRateExceedLimitation = 24,
		ChannelInErrorState = 25,
		PresenceNotConnected = 26,
		SameUidLogin = 27,
		KickedOutByServer = 28,
		KeepAliveTimeout = 29,
		ConnectionError = 30,
		PresenceNotReady = 31,
		NetworkChange = 32,
		ServiceNotSupported = 33,
		StreamChannelNotAvailable = 34,
		StorageNotAvailable = 35,
		LockNotAvailable = 36,
		LoginTooFrequent = 37,
	}

	[System.Flags]
	public enum AgoraRtmServiceType : long {
		None = 0x00000000,
		Message = 0x00000001,
		Stream = 0x00000002,
	}

	public enum AgoraRtmLinkOperation : long {
		Login = 0,
		Logout = 1,
		Join = 2,
		Leave = 3,
		ServerReject = 4,
		AutoReconnect = 5,
		Reconnected = 6,
		HeartbeatTimeout = 7,
		ServerTimeout = 8,
		NetworkChange = 9,
	}
}
