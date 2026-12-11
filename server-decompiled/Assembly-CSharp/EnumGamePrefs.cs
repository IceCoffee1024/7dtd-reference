using System;

// Token: 0x02001210 RID: 4624
public enum EnumGamePrefs
{
	// Token: 0x04006CC6 RID: 27846
	CreateLevelName,
	// Token: 0x04006CC7 RID: 27847
	CreateLevelDim,
	// Token: 0x04006CC8 RID: 27848
	OptionsAmbientVolumeLevel,
	// Token: 0x04006CC9 RID: 27849
	OptionsMusicVolumeLevel,
	// Token: 0x04006CCA RID: 27850
	OptionsMenuMusicVolumeLevel,
	// Token: 0x04006CCB RID: 27851
	OptionsOverallAudioVolumeLevel,
	// Token: 0x04006CCC RID: 27852
	OptionsGfxAASharpness,
	// Token: 0x04006CCD RID: 27853
	OptionsGfxWaterQuality,
	// Token: 0x04006CCE RID: 27854
	OptionsGfxViewDistance,
	// Token: 0x04006CCF RID: 27855
	OptionsGfxShadowDistance,
	// Token: 0x04006CD0 RID: 27856
	UNUSED_OptionsPlayerModel,
	// Token: 0x04006CD1 RID: 27857
	OptionsPlayerModelTexture,
	// Token: 0x04006CD2 RID: 27858
	OptionsGfxAA,
	// Token: 0x04006CD3 RID: 27859
	OptionsLookSensitivity,
	// Token: 0x04006CD4 RID: 27860
	OptionsZoomSensitivity,
	// Token: 0x04006CD5 RID: 27861
	OptionsInvertMouse,
	// Token: 0x04006CD6 RID: 27862
	OptionsGfxFOV,
	// Token: 0x04006CD7 RID: 27863
	UNUSED_OptionsFieldOfViewNew,
	// Token: 0x04006CD8 RID: 27864
	ServerPort,
	// Token: 0x04006CD9 RID: 27865
	ServerIP,
	// Token: 0x04006CDA RID: 27866
	ServerPassword,
	// Token: 0x04006CDB RID: 27867
	ServerName,
	// Token: 0x04006CDC RID: 27868
	ServerDescription,
	// Token: 0x04006CDD RID: 27869
	ServerWebsiteURL,
	// Token: 0x04006CDE RID: 27870
	ServerPasswordCache,
	// Token: 0x04006CDF RID: 27871
	ServerIsPublic,
	// Token: 0x04006CE0 RID: 27872
	ServerMaxPlayerCount,
	// Token: 0x04006CE1 RID: 27873
	ServerAllowCrossplay,
	// Token: 0x04006CE2 RID: 27874
	ServerEACPeerToPeer,
	// Token: 0x04006CE3 RID: 27875
	GameMode,
	// Token: 0x04006CE4 RID: 27876
	GameDifficulty,
	// Token: 0x04006CE5 RID: 27877
	GameName,
	// Token: 0x04006CE6 RID: 27878
	GameNameClient,
	// Token: 0x04006CE7 RID: 27879
	GameWorld,
	// Token: 0x04006CE8 RID: 27880
	GameVersion,
	// Token: 0x04006CE9 RID: 27881
	ConnectToServerIP,
	// Token: 0x04006CEA RID: 27882
	ConnectToServerPort,
	// Token: 0x04006CEB RID: 27883
	PlayerName,
	// Token: 0x04006CEC RID: 27884
	UNUSED_PlayerId,
	// Token: 0x04006CED RID: 27885
	PlayerPassword,
	// Token: 0x04006CEE RID: 27886
	PlayerAutologin,
	// Token: 0x04006CEF RID: 27887
	PlayerToken,
	// Token: 0x04006CF0 RID: 27888
	PlayerSafeZoneHours,
	// Token: 0x04006CF1 RID: 27889
	PlayerSafeZoneLevel,
	// Token: 0x04006CF2 RID: 27890
	DebugMenuShowTasks,
	// Token: 0x04006CF3 RID: 27891
	DebugMenuEnabled,
	// Token: 0x04006CF4 RID: 27892
	DebugStopEnemiesMoving,
	// Token: 0x04006CF5 RID: 27893
	CreativeMenuEnabled,
	// Token: 0x04006CF6 RID: 27894
	FavoriteServersList,
	// Token: 0x04006CF7 RID: 27895
	UNUSED_ControlPanelPort,
	// Token: 0x04006CF8 RID: 27896
	UNUSED_ControlPanelPassword,
	// Token: 0x04006CF9 RID: 27897
	DynamicSpawner,
	// Token: 0x04006CFA RID: 27898
	PlayerKillingMode,
	// Token: 0x04006CFB RID: 27899
	MatchLength,
	// Token: 0x04006CFC RID: 27900
	FragLimit,
	// Token: 0x04006CFD RID: 27901
	RebuildMap,
	// Token: 0x04006CFE RID: 27902
	JoiningOptions,
	// Token: 0x04006CFF RID: 27903
	ZombiePlayers,
	// Token: 0x04006D00 RID: 27904
	BuildCreate,
	// Token: 0x04006D01 RID: 27905
	DayCount,
	// Token: 0x04006D02 RID: 27906
	DayNightLength,
	// Token: 0x04006D03 RID: 27907
	DayLightLength,
	// Token: 0x04006D04 RID: 27908
	BloodMoonFrequency,
	// Token: 0x04006D05 RID: 27909
	BloodMoonRange,
	// Token: 0x04006D06 RID: 27910
	BloodMoonWarning,
	// Token: 0x04006D07 RID: 27911
	ShowFriendPlayerOnMap,
	// Token: 0x04006D08 RID: 27912
	AdminFileName,
	// Token: 0x04006D09 RID: 27913
	UNUSED_ControlPanelEnabled,
	// Token: 0x04006D0A RID: 27914
	TelnetEnabled,
	// Token: 0x04006D0B RID: 27915
	TelnetPort,
	// Token: 0x04006D0C RID: 27916
	ZombieFeralSense,
	// Token: 0x04006D0D RID: 27917
	UNUSED_OptionsSSAO,
	// Token: 0x04006D0E RID: 27918
	ZombieMove,
	// Token: 0x04006D0F RID: 27919
	ZombieMoveNight,
	// Token: 0x04006D10 RID: 27920
	ZombieFeralMove,
	// Token: 0x04006D11 RID: 27921
	ZombieBMMove,
	// Token: 0x04006D12 RID: 27922
	OptionsGfxLODDistance,
	// Token: 0x04006D13 RID: 27923
	DropOnDeath,
	// Token: 0x04006D14 RID: 27924
	DropOnQuit,
	// Token: 0x04006D15 RID: 27925
	DeathPenalty,
	// Token: 0x04006D16 RID: 27926
	LootTimer,
	// Token: 0x04006D17 RID: 27927
	BloodMoonEnemyCount,
	// Token: 0x04006D18 RID: 27928
	EnemySpawnMode,
	// Token: 0x04006D19 RID: 27929
	EnemyDifficulty,
	// Token: 0x04006D1A RID: 27930
	BlockDamagePlayer,
	// Token: 0x04006D1B RID: 27931
	BlockDamageAI,
	// Token: 0x04006D1C RID: 27932
	BlockDamageAIBM,
	// Token: 0x04006D1D RID: 27933
	LootAbundance,
	// Token: 0x04006D1E RID: 27934
	LootRespawnDays,
	// Token: 0x04006D1F RID: 27935
	TelnetPassword,
	// Token: 0x04006D20 RID: 27936
	LandClaimCount,
	// Token: 0x04006D21 RID: 27937
	LandClaimSize,
	// Token: 0x04006D22 RID: 27938
	LandClaimDeadZone,
	// Token: 0x04006D23 RID: 27939
	LandClaimExpiryTime,
	// Token: 0x04006D24 RID: 27940
	LandClaimDecayMode,
	// Token: 0x04006D25 RID: 27941
	LandClaimOnlineDurabilityModifier,
	// Token: 0x04006D26 RID: 27942
	LandClaimOfflineDurabilityModifier,
	// Token: 0x04006D27 RID: 27943
	LandClaimOfflineDelay,
	// Token: 0x04006D28 RID: 27944
	AirDropFrequency,
	// Token: 0x04006D29 RID: 27945
	MaxSpawnedZombies,
	// Token: 0x04006D2A RID: 27946
	PartySharedKillRange,
	// Token: 0x04006D2B RID: 27947
	UNUSED_SaveGameFolder,
	// Token: 0x04006D2C RID: 27948
	OptionsMicVolumeLevel,
	// Token: 0x04006D2D RID: 27949
	OptionsVoiceVolumeLevel,
	// Token: 0x04006D2E RID: 27950
	OptionsVoiceChatEnabled,
	// Token: 0x04006D2F RID: 27951
	OptionsGfxTexQuality,
	// Token: 0x04006D30 RID: 27952
	AutopilotMode,
	// Token: 0x04006D31 RID: 27953
	SelectionOperationMode,
	// Token: 0x04006D32 RID: 27954
	SelectionContextMode,
	// Token: 0x04006D33 RID: 27955
	EACEnabled,
	// Token: 0x04006D34 RID: 27956
	PersistentPlayerProfiles,
	// Token: 0x04006D35 RID: 27957
	XPMultiplier,
	// Token: 0x04006D36 RID: 27958
	OptionsAudioOcclusion,
	// Token: 0x04006D37 RID: 27959
	LastGameResetRevision,
	// Token: 0x04006D38 RID: 27960
	OptionsGfxResolution,
	// Token: 0x04006D39 RID: 27961
	OptionsGfxVsync,
	// Token: 0x04006D3A RID: 27962
	OptionsGfxReflectQuality,
	// Token: 0x04006D3B RID: 27963
	OptionsGfxResetRevision,
	// Token: 0x04006D3C RID: 27964
	OptionsGfxSignQuality,
	// Token: 0x04006D3D RID: 27965
	UNUSED_OptionsReflectionCullList,
	// Token: 0x04006D3E RID: 27966
	UNUSED_OptionsReflectionFarClip,
	// Token: 0x04006D3F RID: 27967
	UNUSED_OptionsReflectionShadowDistance,
	// Token: 0x04006D40 RID: 27968
	UNUSED_OptionsReflectionBounces,
	// Token: 0x04006D41 RID: 27969
	UNUSED_OptionsReflectionTimeSlicingMode,
	// Token: 0x04006D42 RID: 27970
	UNUSED_OptionsReflectionRefreshMode,
	// Token: 0x04006D43 RID: 27971
	OptionsGfxObjQuality,
	// Token: 0x04006D44 RID: 27972
	OptionsGfxGrassDistance,
	// Token: 0x04006D45 RID: 27973
	UNUSED_OptionsMotionBlur,
	// Token: 0x04006D46 RID: 27974
	UNUSED_OptionsObjectBlur,
	// Token: 0x04006D47 RID: 27975
	MaxSpawnedAnimals,
	// Token: 0x04006D48 RID: 27976
	UNUSED_OptionsBloom,
	// Token: 0x04006D49 RID: 27977
	UNUSED_OptionsSunShafts,
	// Token: 0x04006D4A RID: 27978
	UNUSED_OptionsDOF,
	// Token: 0x04006D4B RID: 27979
	OptionsGfxReflectShadows,
	// Token: 0x04006D4C RID: 27980
	OptionsAllowController,
	// Token: 0x04006D4D RID: 27981
	OptionsGfxQualityPreset,
	// Token: 0x04006D4E RID: 27982
	OptionsScreenBoundsValue,
	// Token: 0x04006D4F RID: 27983
	OptionsInterfaceSensitivity,
	// Token: 0x04006D50 RID: 27984
	OptionsControllerVibration,
	// Token: 0x04006D51 RID: 27985
	NoGraphicsMode,
	// Token: 0x04006D52 RID: 27986
	OptionsHudSize,
	// Token: 0x04006D53 RID: 27987
	OptionsHudOpacity,
	// Token: 0x04006D54 RID: 27988
	OptionsShowCrosshair,
	// Token: 0x04006D55 RID: 27989
	OptionsShowCompass,
	// Token: 0x04006D56 RID: 27990
	ServerDisabledNetworkProtocols,
	// Token: 0x04006D57 RID: 27991
	OptionsBackgroundGlobalOpacity,
	// Token: 0x04006D58 RID: 27992
	OptionsForegroundGlobalOpacity,
	// Token: 0x04006D59 RID: 27993
	UNUSED_OptionsGamma,
	// Token: 0x04006D5A RID: 27994
	OptionsStabSpawnBlocksOnGround,
	// Token: 0x04006D5B RID: 27995
	OptionsTempCelsius,
	// Token: 0x04006D5C RID: 27996
	AirDropMarker,
	// Token: 0x04006D5D RID: 27997
	OptionsGfxWaterPtlLimiter,
	// Token: 0x04006D5E RID: 27998
	UNUSED_OptionsGfxUMATexQuality,
	// Token: 0x04006D5F RID: 27999
	HideCommandExecutionLog,
	// Token: 0x04006D60 RID: 28000
	MaxUncoveredMapChunksPerPlayer,
	// Token: 0x04006D61 RID: 28001
	ServerReservedSlots,
	// Token: 0x04006D62 RID: 28002
	ServerReservedSlotsPermission,
	// Token: 0x04006D63 RID: 28003
	ServerAdminSlots,
	// Token: 0x04006D64 RID: 28004
	ServerAdminSlotsPermission,
	// Token: 0x04006D65 RID: 28005
	GameGuidClient,
	// Token: 0x04006D66 RID: 28006
	BedrollDeadZoneSize,
	// Token: 0x04006D67 RID: 28007
	LastLoadedPrefab,
	// Token: 0x04006D68 RID: 28008
	UNUSED_LastLoadedPrefabSize,
	// Token: 0x04006D69 RID: 28009
	OptionsJournalPopup,
	// Token: 0x04006D6A RID: 28010
	OptionsFilterProfanity,
	// Token: 0x04006D6B RID: 28011
	TelnetFailedLoginLimit,
	// Token: 0x04006D6C RID: 28012
	TelnetFailedLoginsBlocktime,
	// Token: 0x04006D6D RID: 28013
	TerminalWindowEnabled,
	// Token: 0x04006D6E RID: 28014
	ServerEnabled,
	// Token: 0x04006D6F RID: 28015
	ServerVisibility,
	// Token: 0x04006D70 RID: 28016
	ServerLoginConfirmationText,
	// Token: 0x04006D71 RID: 28017
	WorldGenSeed,
	// Token: 0x04006D72 RID: 28018
	WorldGenSize,
	// Token: 0x04006D73 RID: 28019
	OptionsGfxTreeDistance,
	// Token: 0x04006D74 RID: 28020
	OptionsPOICulling,
	// Token: 0x04006D75 RID: 28021
	OptionsDynamicMusicEnabled,
	// Token: 0x04006D76 RID: 28022
	OptionsDynamicMusicDailyTime,
	// Token: 0x04006D77 RID: 28023
	OptionsPlayChanceFrequency,
	// Token: 0x04006D78 RID: 28024
	OptionsPlayChanceProbability,
	// Token: 0x04006D79 RID: 28025
	UNUSED_UserDataFolder,
	// Token: 0x04006D7A RID: 28026
	OptionsGfxStreamMipmaps,
	// Token: 0x04006D7B RID: 28027
	UNUSED_OptionsStreamingMipmapsBudget,
	// Token: 0x04006D7C RID: 28028
	OptionsGfxBloom,
	// Token: 0x04006D7D RID: 28029
	OptionsGfxDOF,
	// Token: 0x04006D7E RID: 28030
	OptionsGfxMotionBlur,
	// Token: 0x04006D7F RID: 28031
	OptionsGfxSSAO,
	// Token: 0x04006D80 RID: 28032
	OptionsGfxSSReflections,
	// Token: 0x04006D81 RID: 28033
	OptionsGfxSunShafts,
	// Token: 0x04006D82 RID: 28034
	OptionsDisableChunkLODs,
	// Token: 0x04006D83 RID: 28035
	ServerMaxWorldTransferSpeedKiBs,
	// Token: 0x04006D84 RID: 28036
	ServerMaxAllowedViewDistance,
	// Token: 0x04006D85 RID: 28037
	OptionsGfxOcclusion,
	// Token: 0x04006D86 RID: 28038
	BedrollExpiryTime,
	// Token: 0x04006D87 RID: 28039
	OptionsGfxTexFilter,
	// Token: 0x04006D88 RID: 28040
	OptionsGfxTerrainQuality,
	// Token: 0x04006D89 RID: 28041
	OptionsGfxBrightness,
	// Token: 0x04006D8A RID: 28042
	LastLoadingTipRead,
	// Token: 0x04006D8B RID: 28043
	OptionsGfxDynamicMode,
	// Token: 0x04006D8C RID: 28044
	OptionsGfxDynamicMinFPS,
	// Token: 0x04006D8D RID: 28045
	OptionsGfxDynamicScale,
	// Token: 0x04006D8E RID: 28046
	OptionsUiFpsScaling,
	// Token: 0x04006D8F RID: 28047
	OptionsControlsResetRevision,
	// Token: 0x04006D90 RID: 28048
	OptionsWeaponAiming,
	// Token: 0x04006D91 RID: 28049
	DynamicMeshEnabled,
	// Token: 0x04006D92 RID: 28050
	DynamicMeshDistance,
	// Token: 0x04006D93 RID: 28051
	DynamicMeshLandClaimOnly,
	// Token: 0x04006D94 RID: 28052
	DynamicMeshLandClaimBuffer,
	// Token: 0x04006D95 RID: 28053
	DynamicMeshUseImposters,
	// Token: 0x04006D96 RID: 28054
	DynamicMeshMaxRegionCache,
	// Token: 0x04006D97 RID: 28055
	DynamicMeshMaxItemCache,
	// Token: 0x04006D98 RID: 28056
	TwitchBloodMoonAllowed,
	// Token: 0x04006D99 RID: 28057
	TwitchServerPermission,
	// Token: 0x04006D9A RID: 28058
	OptionsVehicleLookSensitivity,
	// Token: 0x04006D9B RID: 28059
	OptionsSelectionBoxAlphaMultiplier,
	// Token: 0x04006D9C RID: 28060
	PlaytestBiome,
	// Token: 0x04006D9D RID: 28061
	Language,
	// Token: 0x04006D9E RID: 28062
	LanguageBrowser,
	// Token: 0x04006D9F RID: 28063
	Region,
	// Token: 0x04006DA0 RID: 28064
	ServerHistoryCache,
	// Token: 0x04006DA1 RID: 28065
	OptionsVoiceInputDevice,
	// Token: 0x04006DA2 RID: 28066
	OptionsVoiceOutputDevice,
	// Token: 0x04006DA3 RID: 28067
	MaxChunkAge,
	// Token: 0x04006DA4 RID: 28068
	SaveDataLimit,
	// Token: 0x04006DA5 RID: 28069
	OptionsSubtitlesEnabled,
	// Token: 0x04006DA6 RID: 28070
	OptionsIntroMovieEnabled,
	// Token: 0x04006DA7 RID: 28071
	AllowSpawnNearBackpack,
	// Token: 0x04006DA8 RID: 28072
	OptionsZoomAccel,
	// Token: 0x04006DA9 RID: 28073
	UNUSED_NewGameSetDefaults,
	// Token: 0x04006DAA RID: 28074
	UNUSED_OptionsGfxGameplayResolutionWidth,
	// Token: 0x04006DAB RID: 28075
	UNUSED_OptionsGfxGameplayResolutionHeight,
	// Token: 0x04006DAC RID: 28076
	OptionsMumblePositionalAudioSupport,
	// Token: 0x04006DAD RID: 28077
	WebDashboardEnabled,
	// Token: 0x04006DAE RID: 28078
	WebDashboardPort,
	// Token: 0x04006DAF RID: 28079
	WebDashboardUrl,
	// Token: 0x04006DB0 RID: 28080
	EnableMapRendering,
	// Token: 0x04006DB1 RID: 28081
	OptionsAutoPartyWithFriends,
	// Token: 0x04006DB2 RID: 28082
	OptionsQuestsAutoShare,
	// Token: 0x04006DB3 RID: 28083
	OptionsQuestsAutoAccept,
	// Token: 0x04006DB4 RID: 28084
	OptionsControllerTriggerEffects,
	// Token: 0x04006DB5 RID: 28085
	MaxQueuedMeshLayers,
	// Token: 0x04006DB6 RID: 28086
	OptionsControllerSensitivityX,
	// Token: 0x04006DB7 RID: 28087
	OptionsControllerSensitivityY,
	// Token: 0x04006DB8 RID: 28088
	OptionsControllerLookInvert,
	// Token: 0x04006DB9 RID: 28089
	OptionsControllerJoystickLayout,
	// Token: 0x04006DBA RID: 28090
	OptionsControllerLookAcceleration,
	// Token: 0x04006DBB RID: 28091
	OptionsControllerZoomSensitivity,
	// Token: 0x04006DBC RID: 28092
	OptionsControllerLookAxisDeadzone,
	// Token: 0x04006DBD RID: 28093
	OptionsControllerMoveAxisDeadzone,
	// Token: 0x04006DBE RID: 28094
	OptionsControllerCursorSnap,
	// Token: 0x04006DBF RID: 28095
	OptionsControllerCursorHoverSensitivity,
	// Token: 0x04006DC0 RID: 28096
	OptionsControllerVehicleSensitivity,
	// Token: 0x04006DC1 RID: 28097
	OptionsControllerWeaponAiming,
	// Token: 0x04006DC2 RID: 28098
	OptionsControllerAimAssists,
	// Token: 0x04006DC3 RID: 28099
	OptionsChatCommunication,
	// Token: 0x04006DC4 RID: 28100
	OptionsControlsSprintLock,
	// Token: 0x04006DC5 RID: 28101
	OptionsDisableXmlEvents,
	// Token: 0x04006DC6 RID: 28102
	DebugPanelsEnabled,
	// Token: 0x04006DC7 RID: 28103
	OptionsControllerVibrationStrength,
	// Token: 0x04006DC8 RID: 28104
	EulaVersionAccepted,
	// Token: 0x04006DC9 RID: 28105
	EulaLatestVersion,
	// Token: 0x04006DCA RID: 28106
	OptionsGfxMotionBlurEnabled,
	// Token: 0x04006DCB RID: 28107
	IgnoreEOSSanctions,
	// Token: 0x04006DCC RID: 28108
	SkipSpawnButton,
	// Token: 0x04006DCD RID: 28109
	OptionsUiCompassUseEnglishCardinalDirections,
	// Token: 0x04006DCE RID: 28110
	OptionsGfxShadowQuality,
	// Token: 0x04006DCF RID: 28111
	QuestProgressionDailyLimit,
	// Token: 0x04006DD0 RID: 28112
	OptionsControllerIconStyle,
	// Token: 0x04006DD1 RID: 28113
	OptionsShowConsoleButton,
	// Token: 0x04006DD2 RID: 28114
	SaveDataLimitType,
	// Token: 0x04006DD3 RID: 28115
	OptionsCrossplay,
	// Token: 0x04006DD4 RID: 28116
	AllowSpawnNearFriend,
	// Token: 0x04006DD5 RID: 28117
	BiomeProgression,
	// Token: 0x04006DD6 RID: 28118
	ServerMatchmakingGroup,
	// Token: 0x04006DD7 RID: 28119
	OptionsGfxUpscalerMode,
	// Token: 0x04006DD8 RID: 28120
	OptionsGfxFSRPreset,
	// Token: 0x04006DD9 RID: 28121
	StormFreq,
	// Token: 0x04006DDA RID: 28122
	OptionsGfxFOV3P,
	// Token: 0x04006DDB RID: 28123
	OptionsGfxDefaultFirstPersonCamera,
	// Token: 0x04006DDC RID: 28124
	OptionsGfx3PCameraMode,
	// Token: 0x04006DDD RID: 28125
	OptionsPoiVolumesSkipDeleteConfirmation,
	// Token: 0x04006DDE RID: 28126
	CameraRestrictionMode,
	// Token: 0x04006DDF RID: 28127
	OptionsGfxCameraDistance3P,
	// Token: 0x04006DE0 RID: 28128
	AISmellMode,
	// Token: 0x04006DE1 RID: 28129
	OptionsControlsDefaultQuickAction,
	// Token: 0x04006DE2 RID: 28130
	OptionsBindingsResetRevision,
	// Token: 0x04006DE3 RID: 28131
	JarRefund,
	// Token: 0x04006DE4 RID: 28132
	OptionsCrosshairEnabled,
	// Token: 0x04006DE5 RID: 28133
	OptionsCrosshairScale,
	// Token: 0x04006DE6 RID: 28134
	OptionsCrosshairColor,
	// Token: 0x04006DE7 RID: 28135
	OptionsCrosshairOpacity,
	// Token: 0x04006DE8 RID: 28136
	OptionsCrosshairADS,
	// Token: 0x04006DE9 RID: 28137
	OptionsCrosshairDot3P,
	// Token: 0x04006DEA RID: 28138
	OptionsCrosshairThickness,
	// Token: 0x04006DEB RID: 28139
	OptionsCrosshairRangedEnabled,
	// Token: 0x04006DEC RID: 28140
	GameSaveStorageType,
	// Token: 0x04006DED RID: 28141
	SandboxPreset,
	// Token: 0x04006DEE RID: 28142
	SandboxCode,
	// Token: 0x04006DEF RID: 28143
	UserWorldStorageType,
	// Token: 0x04006DF0 RID: 28144
	DiscordFirstTimeInfoShown,
	// Token: 0x04006DF1 RID: 28145
	DiscordDisabled,
	// Token: 0x04006DF2 RID: 28146
	DiscordLastAccountType,
	// Token: 0x04006DF3 RID: 28147
	DiscordAccessToken,
	// Token: 0x04006DF4 RID: 28148
	DiscordRefreshToken,
	// Token: 0x04006DF5 RID: 28149
	DiscordSelectedOutputDevice,
	// Token: 0x04006DF6 RID: 28150
	DiscordSelectedInputDevice,
	// Token: 0x04006DF7 RID: 28151
	DiscordOutputVolume,
	// Token: 0x04006DF8 RID: 28152
	DiscordInputVolume,
	// Token: 0x04006DF9 RID: 28153
	DiscordVoiceModePtt,
	// Token: 0x04006DFA RID: 28154
	DiscordVoiceVadModeAuto,
	// Token: 0x04006DFB RID: 28155
	DiscordVoiceVadThreshold,
	// Token: 0x04006DFC RID: 28156
	DiscordDmPrivacyMode,
	// Token: 0x04006DFD RID: 28157
	DiscordAutoJoinVoiceMode,
	// Token: 0x04006DFE RID: 28158
	ResetUnprotectedChunks,
	// Token: 0x04006DFF RID: 28159
	GameWorldLocationType,
	// Token: 0x04006E00 RID: 28160
	OptionsGfxLimitFpsInGame,
	// Token: 0x04006E01 RID: 28161
	DiscordMuteDmNotifications,
	// Token: 0x04006E02 RID: 28162
	Last
}
