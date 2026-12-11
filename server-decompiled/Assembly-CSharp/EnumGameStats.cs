using System;

// Token: 0x0200122E RID: 4654
public enum EnumGameStats
{
	// Token: 0x04006EB3 RID: 28339
	GameState,
	// Token: 0x04006EB4 RID: 28340
	GameModeId,
	// Token: 0x04006EB5 RID: 28341
	TimeLimitActive,
	// Token: 0x04006EB6 RID: 28342
	TimeLimitThisRound,
	// Token: 0x04006EB7 RID: 28343
	DayLimitActive,
	// Token: 0x04006EB8 RID: 28344
	DayLimitThisRound,
	// Token: 0x04006EB9 RID: 28345
	FragLimitActive,
	// Token: 0x04006EBA RID: 28346
	FragLimitThisRound,
	// Token: 0x04006EBB RID: 28347
	ShowWindow,
	// Token: 0x04006EBC RID: 28348
	LoadScene,
	// Token: 0x04006EBD RID: 28349
	CurrentRoundIx,
	// Token: 0x04006EBE RID: 28350
	TimeOfDayIncPerSec,
	// Token: 0x04006EBF RID: 28351
	EnemyCount,
	// Token: 0x04006EC0 RID: 28352
	AnimalCount,
	// Token: 0x04006EC1 RID: 28353
	ShowAllPlayersOnMap,
	// Token: 0x04006EC2 RID: 28354
	ShowFriendPlayerOnMap,
	// Token: 0x04006EC3 RID: 28355
	ShowSpawnWindow,
	// Token: 0x04006EC4 RID: 28356
	UNUSED_ShowZombieCounter,
	// Token: 0x04006EC5 RID: 28357
	IsCreativeMenuEnabled,
	// Token: 0x04006EC6 RID: 28358
	IsTeleportEnabled,
	// Token: 0x04006EC7 RID: 28359
	IsFlyingEnabled,
	// Token: 0x04006EC8 RID: 28360
	IsPlayerDamageEnabled,
	// Token: 0x04006EC9 RID: 28361
	IsPlayerCollisionEnabled,
	// Token: 0x04006ECA RID: 28362
	PlayerKillingMode,
	// Token: 0x04006ECB RID: 28363
	IsSpawnEnemies,
	// Token: 0x04006ECC RID: 28364
	IsSpawnNearOtherPlayer,
	// Token: 0x04006ECD RID: 28365
	IsSaveSupplyCrates,
	// Token: 0x04006ECE RID: 28366
	IsResetMapOnRestart,
	// Token: 0x04006ECF RID: 28367
	ScoreZombieKillMultiplier,
	// Token: 0x04006ED0 RID: 28368
	ScorePlayerKillMultiplier,
	// Token: 0x04006ED1 RID: 28369
	ScoreDiedMultiplier,
	// Token: 0x04006ED2 RID: 28370
	IsVersionCheckDone,
	// Token: 0x04006ED3 RID: 28371
	ZombieHordeMeter,
	// Token: 0x04006ED4 RID: 28372
	DropOnDeath,
	// Token: 0x04006ED5 RID: 28373
	DropOnQuit,
	// Token: 0x04006ED6 RID: 28374
	DeathPenalty,
	// Token: 0x04006ED7 RID: 28375
	LootTimer,
	// Token: 0x04006ED8 RID: 28376
	GameDifficulty,
	// Token: 0x04006ED9 RID: 28377
	UNUSED_GameDifficultyBonus,
	// Token: 0x04006EDA RID: 28378
	BloodMoonEnemyCount,
	// Token: 0x04006EDB RID: 28379
	EnemySpawnMode,
	// Token: 0x04006EDC RID: 28380
	EnemyDifficulty,
	// Token: 0x04006EDD RID: 28381
	DayLightLength,
	// Token: 0x04006EDE RID: 28382
	LandClaimCount,
	// Token: 0x04006EDF RID: 28383
	LandClaimSize,
	// Token: 0x04006EE0 RID: 28384
	LandClaimDeadZone,
	// Token: 0x04006EE1 RID: 28385
	LandClaimExpiryTime,
	// Token: 0x04006EE2 RID: 28386
	LandClaimDecayMode,
	// Token: 0x04006EE3 RID: 28387
	LandClaimOnlineDurabilityModifier,
	// Token: 0x04006EE4 RID: 28388
	LandClaimOfflineDurabilityModifier,
	// Token: 0x04006EE5 RID: 28389
	LandClaimOfflineDelay,
	// Token: 0x04006EE6 RID: 28390
	AirDropFrequency,
	// Token: 0x04006EE7 RID: 28391
	GlobalMessageToShow,
	// Token: 0x04006EE8 RID: 28392
	AirDropMarker,
	// Token: 0x04006EE9 RID: 28393
	PartySharedKillRange,
	// Token: 0x04006EEA RID: 28394
	ChunkStabilityEnabled,
	// Token: 0x04006EEB RID: 28395
	AutoParty,
	// Token: 0x04006EEC RID: 28396
	OptionsPOICulling,
	// Token: 0x04006EED RID: 28397
	BloodMoonDay,
	// Token: 0x04006EEE RID: 28398
	BlockDamagePlayer,
	// Token: 0x04006EEF RID: 28399
	XPMultiplier,
	// Token: 0x04006EF0 RID: 28400
	BloodMoonWarning,
	// Token: 0x04006EF1 RID: 28401
	AllowedViewDistance,
	// Token: 0x04006EF2 RID: 28402
	BedrollExpiryTime,
	// Token: 0x04006EF3 RID: 28403
	TwitchBloodMoonAllowed,
	// Token: 0x04006EF4 RID: 28404
	QuestProgressionDailyLimit,
	// Token: 0x04006EF5 RID: 28405
	BiomeProgression,
	// Token: 0x04006EF6 RID: 28406
	StormFreq,
	// Token: 0x04006EF7 RID: 28407
	CameraRestrictionMode,
	// Token: 0x04006EF8 RID: 28408
	JarRefund,
	// Token: 0x04006EF9 RID: 28409
	SandboxPreset,
	// Token: 0x04006EFA RID: 28410
	SandboxCode,
	// Token: 0x04006EFB RID: 28411
	DayNightLength,
	// Token: 0x04006EFC RID: 28412
	BlockDamageAI,
	// Token: 0x04006EFD RID: 28413
	BlockDamageAIBM,
	// Token: 0x04006EFE RID: 28414
	LootAbundance,
	// Token: 0x04006EFF RID: 28415
	LootRespawnDays,
	// Token: 0x04006F00 RID: 28416
	GlobalGSModifier,
	// Token: 0x04006F01 RID: 28417
	BiomeGSModifier,
	// Token: 0x04006F02 RID: 28418
	GlobalLSModifier,
	// Token: 0x04006F03 RID: 28419
	BiomeLSModifier,
	// Token: 0x04006F04 RID: 28420
	Last
}
