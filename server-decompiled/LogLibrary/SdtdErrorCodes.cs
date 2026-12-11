using System;

// Token: 0x02000005 RID: 5
public enum SdtdErrorCodes : uint
{
	// Token: 0x0400000E RID: 14
	GenericError = 100000U,
	// Token: 0x0400000F RID: 15
	EncodingError,
	// Token: 0x04000010 RID: 16
	DecodingError,
	// Token: 0x04000011 RID: 17
	InitializationError = 100100U,
	// Token: 0x04000012 RID: 18
	InstantiationError,
	// Token: 0x04000013 RID: 19
	ConstructorError,
	// Token: 0x04000014 RID: 20
	ThreadException = 100200U,
	// Token: 0x04000015 RID: 21
	NonMainThreadException,
	// Token: 0x04000016 RID: 22
	TaskException,
	// Token: 0x04000017 RID: 23
	ConcurrentModificationError,
	// Token: 0x04000018 RID: 24
	CallbackInvokeError = 100300U,
	// Token: 0x04000019 RID: 25
	DLLNotFound,
	// Token: 0x0400001A RID: 26
	AssemblyLoadError,
	// Token: 0x0400001B RID: 27
	ReflectionError,
	// Token: 0x0400001C RID: 28
	ExternalProcessFailure = 100400U,
	// Token: 0x0400001D RID: 29
	CommandExecutionError,
	// Token: 0x0400001E RID: 30
	UnitTestError = 100500U,
	// Token: 0x0400001F RID: 31
	InvalidConfig = 100600U,
	// Token: 0x04000020 RID: 32
	InvalidData,
	// Token: 0x04000021 RID: 33
	TypeConversionError = 100700U,
	// Token: 0x04000022 RID: 34
	InvalidCast,
	// Token: 0x04000023 RID: 35
	ImproperDispose = 100800U,
	// Token: 0x04000024 RID: 36
	IOError = 200000U,
	// Token: 0x04000025 RID: 37
	DeserializeError,
	// Token: 0x04000026 RID: 38
	SerializeError,
	// Token: 0x04000027 RID: 39
	FileReadError,
	// Token: 0x04000028 RID: 40
	FileWriteError,
	// Token: 0x04000029 RID: 41
	IOWriteError,
	// Token: 0x0400002A RID: 42
	StreamReadError = 200100U,
	// Token: 0x0400002B RID: 43
	StreamWriteError,
	// Token: 0x0400002C RID: 44
	StreamCopyError,
	// Token: 0x0400002D RID: 45
	StreamDisposeFailed,
	// Token: 0x0400002E RID: 46
	XMLFailedToSave = 200200U,
	// Token: 0x0400002F RID: 47
	XMLFailedToLoad,
	// Token: 0x04000030 RID: 48
	XMLFailedToCreate,
	// Token: 0x04000031 RID: 49
	XMLFailedToParse,
	// Token: 0x04000032 RID: 50
	XMLFailedToPatch,
	// Token: 0x04000033 RID: 51
	XMLMissing,
	// Token: 0x04000034 RID: 52
	DownloadDataError = 200300U,
	// Token: 0x04000035 RID: 53
	UploadDataError,
	// Token: 0x04000036 RID: 54
	DirectoryError = 200400U,
	// Token: 0x04000037 RID: 55
	DeleteDirectoryError,
	// Token: 0x04000038 RID: 56
	FailedToMount,
	// Token: 0x04000039 RID: 57
	BuildError = 300000U,
	// Token: 0x0400003A RID: 58
	BuildAddressableError,
	// Token: 0x0400003B RID: 59
	NetworkingError = 400000U,
	// Token: 0x0400003C RID: 60
	NetworkIOError,
	// Token: 0x0400003D RID: 61
	NetworkSendError,
	// Token: 0x0400003E RID: 62
	NetworkHandleRequestError,
	// Token: 0x0400003F RID: 63
	NetworkSyncError,
	// Token: 0x04000040 RID: 64
	AuthenticationError,
	// Token: 0x04000041 RID: 65
	NetworkClientError,
	// Token: 0x04000042 RID: 66
	NetworkServerError,
	// Token: 0x04000043 RID: 67
	DisconnectError,
	// Token: 0x04000044 RID: 68
	GameServerInfoError,
	// Token: 0x04000045 RID: 69
	EngineError = 500000U,
	// Token: 0x04000046 RID: 70
	ModError = 500100U,
	// Token: 0x04000047 RID: 71
	ModLoadingError,
	// Token: 0x04000048 RID: 72
	ModInitializationError,
	// Token: 0x04000049 RID: 73
	EntityLoadError = 500200U,
	// Token: 0x0400004A RID: 74
	EntityUnloadError,
	// Token: 0x0400004B RID: 75
	PrefabLoadError,
	// Token: 0x0400004C RID: 76
	PrefabSaveError,
	// Token: 0x0400004D RID: 77
	AntiCheatEncryptionError = 500300U,
	// Token: 0x0400004E RID: 78
	AntiCheatError,
	// Token: 0x0400004F RID: 79
	MeshDataStartError = 500400U,
	// Token: 0x04000050 RID: 80
	MeshDataApplyError,
	// Token: 0x04000051 RID: 81
	MeshDataDisposeError,
	// Token: 0x04000052 RID: 82
	MeshDescCollectionError,
	// Token: 0x04000053 RID: 83
	TextureLoadError,
	// Token: 0x04000054 RID: 84
	TextureDestroyError,
	// Token: 0x04000055 RID: 85
	WorldGenerationError = 500500U,
	// Token: 0x04000056 RID: 86
	InvalidWorldInfo,
	// Token: 0x04000057 RID: 87
	XUiError = 500600U,
	// Token: 0x04000058 RID: 88
	XUiWindowGroupError,
	// Token: 0x04000059 RID: 89
	XUiComboBoxError,
	// Token: 0x0400005A RID: 90
	XUiBindingError,
	// Token: 0x0400005B RID: 91
	XUiParseError,
	// Token: 0x0400005C RID: 92
	XUiNodeError,
	// Token: 0x0400005D RID: 93
	GamePrefError = 500700U,
	// Token: 0x0400005E RID: 94
	LocalizationInitError,
	// Token: 0x0400005F RID: 95
	SaveSyncError = 500800U,
	// Token: 0x04000060 RID: 96
	WorldMoveError,
	// Token: 0x04000061 RID: 97
	SaveMoveError,
	// Token: 0x04000062 RID: 98
	SaveCopyError,
	// Token: 0x04000063 RID: 99
	ArchiveSaveError,
	// Token: 0x04000064 RID: 100
	SaveDataLimitError,
	// Token: 0x04000065 RID: 101
	BlockError = 500900U,
	// Token: 0x04000066 RID: 102
	ChunkError,
	// Token: 0x04000067 RID: 103
	PlatformError = 600000U,
	// Token: 0x04000068 RID: 104
	PlatformSessionError,
	// Token: 0x04000069 RID: 105
	PlatformUserError,
	// Token: 0x0400006A RID: 106
	VoiceChatError,
	// Token: 0x0400006B RID: 107
	DiscordException = 600100U,
	// Token: 0x0400006C RID: 108
	PS5Exception = 600200U,
	// Token: 0x0400006D RID: 109
	PS5ApiException,
	// Token: 0x0400006E RID: 110
	PS5SaveDataException,
	// Token: 0x0400006F RID: 111
	PSNException,
	// Token: 0x04000070 RID: 112
	XblApiError = 600300U,
	// Token: 0x04000071 RID: 113
	KrakenError = 700000U,
	// Token: 0x04000072 RID: 114
	KrakenDisabled,
	// Token: 0x04000073 RID: 115
	KrakenHealthServiceError = 700100U,
	// Token: 0x04000074 RID: 116
	KrakenAuthServiceError = 700200U,
	// Token: 0x04000075 RID: 117
	LoginTicketRetrievalError,
	// Token: 0x04000076 RID: 118
	KrakenUnsupportedPlatformError,
	// Token: 0x04000077 RID: 119
	KrakenAnalyticsMicroserviceError = 700300U,
	// Token: 0x04000078 RID: 120
	KrakenAnalyticsMicroserviceRequestError
}
