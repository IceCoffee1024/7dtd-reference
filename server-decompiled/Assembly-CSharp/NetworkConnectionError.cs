using System;

// Token: 0x0200089F RID: 2207
public enum NetworkConnectionError
{
	// Token: 0x04003396 RID: 13206
	InternalDirectConnectFailed = -5,
	// Token: 0x04003397 RID: 13207
	EmptyConnectTarget,
	// Token: 0x04003398 RID: 13208
	IncorrectParameters,
	// Token: 0x04003399 RID: 13209
	CreateSocketOrThreadFailure,
	// Token: 0x0400339A RID: 13210
	AlreadyConnectedToAnotherServer,
	// Token: 0x0400339B RID: 13211
	NoError,
	// Token: 0x0400339C RID: 13212
	ConnectionFailed = 15,
	// Token: 0x0400339D RID: 13213
	AlreadyConnectedToServer,
	// Token: 0x0400339E RID: 13214
	TooManyConnectedPlayers = 18,
	// Token: 0x0400339F RID: 13215
	RSAPublicKeyMismatch = 21,
	// Token: 0x040033A0 RID: 13216
	ConnectionBanned,
	// Token: 0x040033A1 RID: 13217
	InvalidPassword,
	// Token: 0x040033A2 RID: 13218
	NATTargetNotConnected = 69,
	// Token: 0x040033A3 RID: 13219
	NATTargetConnectionLost = 71,
	// Token: 0x040033A4 RID: 13220
	NATPunchthroughFailed = 73,
	// Token: 0x040033A5 RID: 13221
	InvalidPort,
	// Token: 0x040033A6 RID: 13222
	RestartRequired
}
