using System;
using System.Collections.Generic;
using System.Globalization;
using Platform;
using SandboxOptions;
using SDF;
using UnityEngine;

// Token: 0x0200121A RID: 4634
public class GamePrefs
{
	// Token: 0x06009398 RID: 37784 RVA: 0x0037B990 File Offset: 0x00379B90
	[PublicizedFrom(EAccessModifier.Private)]
	public static void initPropertyDecl()
	{
		int num = 131072;
		if (!GameManager.IsDedicatedServer)
		{
			num = 524288;
		}
		GamePrefs.s_propertyList = new GamePrefs.PropertyDecl[]
		{
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsAmbientVolumeLevel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsDynamicMusicEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsDynamicMusicDailyTime, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.45f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsPlayChanceFrequency, DeviceFlag.None, GamePrefs.EnumType.Float, 3f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsPlayChanceProbability, DeviceFlag.None, GamePrefs.EnumType.Float, 0.983f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsMusicVolumeLevel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.6f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsMenuMusicVolumeLevel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.7f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsMicVolumeLevel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.75f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsVoiceVolumeLevel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.75f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsOverallAudioVolumeLevel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsVoiceChatEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsVoiceInputDevice, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsVoiceOutputDevice, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsMumblePositionalAudioSupport, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsAudioOcclusion, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxResetRevision, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControlsResetRevision, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxWaterQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxViewDistance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 6, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxShadowDistance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxResolution, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxDynamicMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxDynamicMinFPS, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 30, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxDynamicScale, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxVsync, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxAA, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxAASharpness, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Float, 0f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxLODDistance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxFOV, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, Constants.cDefaultCameraFieldOfView, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxTexQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxTexFilter, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxReflectQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxStreamMipmaps, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxTerrainQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxObjQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxGrassDistance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxQualityPreset, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 2, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxOcclusion, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxBloom, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxDOF, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxMotionBlur, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxSSAO, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxSSReflections, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxSunShafts, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxSignQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 2, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxReflectShadows, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsHudSize, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsHudOpacity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsShowCrosshair, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsShowCompass, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsBackgroundGlobalOpacity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.95f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsForegroundGlobalOpacity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxBrightness, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxWaterPtlLimiter, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsPOICulling, DeviceFlag.None, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsDisableChunkLODs, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.UNUSED_OptionsPlayerModel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "playerMale", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsPlayerModelTexture, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "Player/Male/Player_male", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsLookSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsZoomSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.3f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsZoomAccel, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsVehicleLookSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsWeaponAiming, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsInvertMouse, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsAllowController, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsStabSpawnBlocksOnGround, DeviceFlag.None, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameName, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "My Game", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameNameClient, DeviceFlag.None, GamePrefs.EnumType.String, "My Game", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, GameModeSurvival.TypeName, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameDifficulty, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameWorld, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, null, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameVersion, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, Constants.cVersionInformation.LongStringNoBuild, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerIP, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerPort, DeviceFlag.None, GamePrefs.EnumType.Int, Constants.cDefaultPort, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerMaxPlayerCount, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 8, null, null, new Dictionary<DeviceFlag, object>
			{
				{
					DeviceFlag.PS5,
					4
				},
				{
					DeviceFlag.XBoxSeriesX,
					4
				},
				{
					DeviceFlag.XBoxSeriesS,
					2
				}
			}),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerPasswordCache, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Binary, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerIsPublic, DeviceFlag.None, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerPassword, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerName, DeviceFlag.None, GamePrefs.EnumType.String, "Default Server", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerDescription, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerWebsiteURL, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerMaxWorldTransferSpeedKiBs, DeviceFlag.None, GamePrefs.EnumType.Int, 512, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerMaxAllowedViewDistance, DeviceFlag.None, GamePrefs.EnumType.Int, 12, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerAllowCrossplay, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ConnectToServerIP, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "127.0.0.1", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ConnectToServerPort, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, Constants.cDefaultPort, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.FavoriteServersList, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.UNUSED_ControlPanelPort, DeviceFlag.None, GamePrefs.EnumType.Int, 8080, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.UNUSED_ControlPanelPassword, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.CreateLevelName, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "My Level", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.CreateLevelDim, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "4096", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DebugMenuShowTasks, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DebugMenuEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DebugStopEnemiesMoving, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.CreativeMenuEnabled, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerName, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "Player", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.UNUSED_PlayerId, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerPassword, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Binary, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerAutologin, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerToken, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerSafeZoneHours, DeviceFlag.None, GamePrefs.EnumType.Int, 7, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerSafeZoneLevel, DeviceFlag.None, GamePrefs.EnumType.Int, 5, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicSpawner, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlayerKillingMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, EnumPlayerKillingMode.KillStrangersOnly, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.MatchLength, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 10, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.FragLimit, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 20, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.RebuildMap, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.JoiningOptions, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ZombiePlayers, DeviceFlag.None, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DayCount, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DayNightLength, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 60, 10, 120, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DayLightLength, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 18, 12, 18, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BloodMoonFrequency, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 7, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BloodMoonRange, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BloodMoonWarning, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 8, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ShowFriendPlayerOnMap, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AdminFileName, DeviceFlag.None, GamePrefs.EnumType.String, "serveradmin.xml", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.UNUSED_ControlPanelEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TelnetEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TelnetPort, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 25003, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TelnetPassword, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ZombieFeralSense, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ZombieMove, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ZombieMoveNight, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ZombieFeralMove, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ZombieBMMove, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DeathPenalty, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1, 1, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DropOnDeath, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1, 1, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DropOnQuit, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, 0, 1, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BloodMoonEnemyCount, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 8, 8, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.EnemySpawnMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, true, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.EnemyDifficulty, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BlockDamagePlayer, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, 100, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BlockDamageAI, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, 100, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BlockDamageAIBM, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, 100, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LootRespawnDays, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 7, 7, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LootAbundance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, 100, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimCount, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 5, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimSize, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 41, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimDeadZone, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 30, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimExpiryTime, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 7, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimDecayMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimOnlineDurabilityModifier, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 4, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimOfflineDurabilityModifier, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 4, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LandClaimOfflineDelay, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AirDropFrequency, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, 0, 6, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AirDropMarker, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PartySharedKillRange, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.MaxSpawnedZombies, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 64, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.MaxSpawnedAnimals, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 50, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AutopilotMode, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SelectionOperationMode, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SelectionContextMode, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.EACEnabled, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BuildCreate, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, false, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PersistentPlayerProfiles, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.XPMultiplier, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, 100, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LastGameResetRevision, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.NoGraphicsMode, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsTempCelsius, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsDisableXmlEvents, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerDisabledNetworkProtocols, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsScreenBoundsValue, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsUiFpsScaling, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsInterfaceSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerVibration, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerTriggerEffects, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, TriggerEffectManager.SettingDefaultValue(), null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.HideCommandExecutionLog, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.MaxUncoveredMapChunksPerPlayer, DeviceFlag.None, GamePrefs.EnumType.Int, num, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerReservedSlots, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerReservedSlotsPermission, DeviceFlag.None, GamePrefs.EnumType.Int, 100, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerAdminSlots, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerAdminSlotsPermission, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameGuidClient, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BedrollDeadZoneSize, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 15, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BedrollExpiryTime, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 45, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LastLoadedPrefab, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsJournalPopup, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsFilterProfanity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsQuestsAutoShare, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsQuestsAutoAccept, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsAutoPartyWithFriends, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TelnetFailedLoginLimit, DeviceFlag.None, GamePrefs.EnumType.Int, 10, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TelnetFailedLoginsBlocktime, DeviceFlag.None, GamePrefs.EnumType.Int, 10, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TerminalWindowEnabled, DeviceFlag.None, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerVisibility, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 2, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerLoginConfirmationText, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.WorldGenSeed, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.WorldGenSize, DeviceFlag.None, GamePrefs.EnumType.Int, 8192, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxTreeDistance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 4, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LastLoadingTipRead, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, -1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshDistance, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1000, 100, 3000, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshLandClaimOnly, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshLandClaimBuffer, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, 1, 5, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshUseImposters, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshMaxRegionCache, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1, 1, 3, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DynamicMeshMaxItemCache, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, 1, 6, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TwitchServerPermission, DeviceFlag.None, GamePrefs.EnumType.Int, 90, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.TwitchBloodMoonAllowed, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsSelectionBoxAlphaMultiplier, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.4f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsPoiVolumesSkipDeleteConfirmation, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.PlaytestBiome, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.Language, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.LanguageBrowser, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.Region, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerHistoryCache, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Binary, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.MaxChunkAge, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, -1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ResetUnprotectedChunks, DeviceFlag.None, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SaveDataLimit, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, -1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsSubtitlesEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsIntroMovieEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AllowSpawnNearBackpack, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AllowSpawnNearFriend, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 2, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.WebDashboardEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.WebDashboardPort, DeviceFlag.None, GamePrefs.EnumType.Int, 8080, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.WebDashboardUrl, DeviceFlag.None, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.EnableMapRendering, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.MaxQueuedMeshLayers, DeviceFlag.None, GamePrefs.EnumType.Int, 40, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerSensitivityX, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.35f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerSensitivityY, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.25f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerLookInvert, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerJoystickLayout, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerLookAcceleration, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 4f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerZoomSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerLookAxisDeadzone, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerMoveAxisDeadzone, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerCursorSnap, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerCursorHoverSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.5f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerVehicleSensitivity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerWeaponAiming, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerAimAssists, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsChatCommunication, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrossplay, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControlsSprintLock, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DebugPanelsEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "-", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerVibrationStrength, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 2, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.EulaVersionAccepted, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, -1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.EulaLatestVersion, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxMotionBlurEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.IgnoreEOSSanctions, DeviceFlag.None, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SkipSpawnButton, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsUiCompassUseEnglishCardinalDirections, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxShadowQuality, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.QuestProgressionDailyLimit, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 4, -1, 8, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControllerIconStyle, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsShowConsoleButton, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SaveDataLimitType, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, SaveDataLimitType.Unlimited.ToStringCached<SaveDataLimitType>(), null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerEACPeerToPeer, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.BiomeProgression, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.StormFreq, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 100, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.JarRefund, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 60, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SandboxPreset, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.SandboxCode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.ServerMatchmakingGroup, DeviceFlag.None, GamePrefs.EnumType.String, string.Empty, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxUpscalerMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, GameOptionsPlatforms.DefaultUpscalerMode, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxFSRPreset, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 2, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxFOV3P, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, Constants.cDefaultCameraFieldOfView, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxDefaultFirstPersonCamera, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfx3PCameraMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.CameraRestrictionMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxCameraDistance3P, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.25f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsGfxLimitFpsInGame, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX, GamePrefs.EnumType.Int, -1, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.AISmellMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 3, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsControlsDefaultQuickAction, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsBindingsResetRevision, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairScale, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairColor, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairOpacity, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairADS, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairDot3P, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairThickness, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 0.2f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.OptionsCrosshairRangedEnabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameSaveStorageType, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, UserDataStorageType.DeviceLocal, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.UserWorldStorageType, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, UserDataStorageType.DeviceLocal, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordFirstTimeInfoShown, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordDisabled, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordLastAccountType, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordAccessToken, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, null, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordRefreshToken, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, null, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordSelectedOutputDevice, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "default", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordSelectedInputDevice, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.String, "default", null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordOutputVolume, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordInputVolume, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Float, 1f, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordVoiceModePtt, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, false, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordVoiceVadModeAuto, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordVoiceVadThreshold, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, -60, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordDmPrivacyMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordMuteDmNotifications, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Bool, true, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.DiscordAutoJoinVoiceMode, DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5, GamePrefs.EnumType.Int, 0, null, null, null),
			new GamePrefs.PropertyDecl(EnumGamePrefs.GameWorldLocationType, DeviceFlag.None, GamePrefs.EnumType.Int, PathAbstractions.EAbstractedLocationType.None, null, null, null)
		};
	}

	// Token: 0x140000F8 RID: 248
	// (add) Token: 0x06009399 RID: 37785 RVA: 0x0037DDC0 File Offset: 0x0037BFC0
	// (remove) Token: 0x0600939A RID: 37786 RVA: 0x0037DDF4 File Offset: 0x0037BFF4
	public static event Action<EnumGamePrefs> OnGamePrefChanged;

	// Token: 0x170011CE RID: 4558
	// (get) Token: 0x0600939B RID: 37787 RVA: 0x0037DE27 File Offset: 0x0037C027
	public static GamePrefs Instance
	{
		get
		{
			if (GamePrefs.m_Instance == null)
			{
				throw new InvalidOperationException("GamePrefs is being accessed before it is ready.");
			}
			return GamePrefs.m_Instance;
		}
	}

	// Token: 0x0600939C RID: 37788 RVA: 0x0037DE40 File Offset: 0x0037C040
	public static void InitPropertyDeclarations()
	{
		if (GamePrefs.s_propertyList != null)
		{
			throw new InvalidOperationException("GamePrefs' property declarations should only be initialized once.");
		}
		GamePrefs.initPropertyDecl();
	}

	// Token: 0x0600939D RID: 37789 RVA: 0x0037DE59 File Offset: 0x0037C059
	public static void InitPrefs()
	{
		if (GamePrefs.m_Instance != null)
		{
			throw new InvalidOperationException("GamePrefs should only be initialized and loaded once.");
		}
		GamePrefs.m_Instance = new GamePrefs();
		GamePrefs.m_Instance.Load();
	}

	// Token: 0x0600939E RID: 37790 RVA: 0x0037DE81 File Offset: 0x0037C081
	public static GamePrefs.PropertyDecl[] GetPropertyList()
	{
		return GamePrefs.s_propertyList;
	}

	// Token: 0x0600939F RID: 37791 RVA: 0x0037DE88 File Offset: 0x0037C088
	[PublicizedFrom(EAccessModifier.Private)]
	public void Load()
	{
		foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
		{
			string text = propertyDecl.name.ToStringCached<EnumGamePrefs>();
			EnumGamePrefs name = propertyDecl.name;
			if (!propertyDecl.IsPersistent || !SdPlayerPrefs.HasKey(text))
			{
				this.SetObjectInternal(propertyDecl.name, propertyDecl.defaultValue);
			}
			else
			{
				switch (propertyDecl.type)
				{
				case GamePrefs.EnumType.Int:
					this.SetObjectInternal(propertyDecl.name, SdPlayerPrefs.GetInt(text));
					break;
				case GamePrefs.EnumType.Float:
					this.SetObjectInternal(propertyDecl.name, SdPlayerPrefs.GetFloat(text));
					break;
				case GamePrefs.EnumType.String:
				{
					string @string = SdPlayerPrefs.GetString(text);
					this.SetObjectInternal(propertyDecl.name, (@string != null) ? @string : propertyDecl.defaultValue);
					break;
				}
				case GamePrefs.EnumType.Bool:
					this.SetObjectInternal(propertyDecl.name, SdPlayerPrefs.GetInt(text) != 0);
					break;
				case GamePrefs.EnumType.Binary:
				{
					string string2 = SdPlayerPrefs.GetString(text);
					this.SetObjectInternal(propertyDecl.name, (string2 != null) ? Utils.FromBase64(string2) : propertyDecl.defaultValue);
					break;
				}
				}
			}
		}
	}

	// Token: 0x060093A0 RID: 37792 RVA: 0x0037DFBC File Offset: 0x0037C1BC
	public void Load(string sdfFileName)
	{
		try
		{
			SdfFile sdfFile = new SdfFile(sdfFileName);
			sdfFile.Load();
			string[] storedGamePrefs = sdfFile.GetStoredGamePrefs();
			int i = 0;
			while (i < storedGamePrefs.Length)
			{
				string text = storedGamePrefs[i];
				EnumGamePrefs enumGamePrefs = EnumGamePrefs.Last;
				try
				{
					enumGamePrefs = EnumUtils.Parse<EnumGamePrefs>(text, false);
				}
				catch (ArgumentException)
				{
					Log.Warning("Savegame contains unknown option '{0}'. Probably an outdated savegame, ignoring this option!", new object[] { text });
					goto IL_014B;
				}
				goto IL_004B;
				IL_014B:
				i++;
				continue;
				IL_004B:
				int num = GamePrefs.find(enumGamePrefs);
				if (num == -1)
				{
					return;
				}
				switch (GamePrefs.s_propertyList[num].type)
				{
				case GamePrefs.EnumType.Int:
				{
					int? @int = sdfFile.GetInt(enumGamePrefs.ToStringCached<EnumGamePrefs>());
					if (@int != null)
					{
						GamePrefs.Set(enumGamePrefs, @int.Value);
						goto IL_014B;
					}
					goto IL_014B;
				}
				case GamePrefs.EnumType.Float:
				{
					float? @float = sdfFile.GetFloat(enumGamePrefs.ToStringCached<EnumGamePrefs>());
					if (@float != null)
					{
						GamePrefs.Set(enumGamePrefs, @float.Value);
						goto IL_014B;
					}
					goto IL_014B;
				}
				case GamePrefs.EnumType.String:
				{
					string @string = sdfFile.GetString(enumGamePrefs.ToStringCached<EnumGamePrefs>());
					if (@string != null)
					{
						GamePrefs.Set(enumGamePrefs, @string);
						goto IL_014B;
					}
					goto IL_014B;
				}
				case GamePrefs.EnumType.Bool:
				{
					bool? @bool = sdfFile.GetBool(enumGamePrefs.ToStringCached<EnumGamePrefs>());
					if (@bool != null)
					{
						GamePrefs.Set(enumGamePrefs, @bool.Value);
						goto IL_014B;
					}
					goto IL_014B;
				}
				case GamePrefs.EnumType.Binary:
				{
					string string2 = sdfFile.GetString(enumGamePrefs.ToStringCached<EnumGamePrefs>(), true);
					if (string2 != null)
					{
						GamePrefs.Set(enumGamePrefs, string2);
						goto IL_014B;
					}
					goto IL_014B;
				}
				default:
					goto IL_014B;
				}
			}
			if (GamePrefs.GetInt(EnumGamePrefs.MaxChunkAge) == 0)
			{
				GamePrefs.Set(EnumGamePrefs.MaxChunkAge, (int)GamePrefs.GetDefault(EnumGamePrefs.MaxChunkAge));
			}
		}
		catch (Exception ex)
		{
			Log.Error(ex.Message + "\n" + ex.StackTrace);
		}
	}

	// Token: 0x060093A1 RID: 37793 RVA: 0x0037E1A0 File Offset: 0x0037C3A0
	public void Save(string sdfFileName)
	{
		List<EnumGamePrefs> list = new List<EnumGamePrefs>();
		foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
		{
			list.Add(propertyDecl.name);
		}
		this.Save(sdfFileName, list);
	}

	// Token: 0x060093A2 RID: 37794 RVA: 0x0037E1E4 File Offset: 0x0037C3E4
	public void Save(string sdfFileName, List<EnumGamePrefs> prefsToSave)
	{
		try
		{
			SdfFile sdfFile = new SdfFile(sdfFileName);
			sdfFile.Load();
			foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
			{
				if (prefsToSave.Contains(propertyDecl.name))
				{
					switch (propertyDecl.type)
					{
					case GamePrefs.EnumType.Int:
						sdfFile.Set(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetInt(propertyDecl.name));
						break;
					case GamePrefs.EnumType.Float:
						sdfFile.Set(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetFloat(propertyDecl.name));
						break;
					case GamePrefs.EnumType.String:
						sdfFile.Set(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetString(propertyDecl.name));
						break;
					case GamePrefs.EnumType.Bool:
						sdfFile.Set(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetBool(propertyDecl.name));
						break;
					case GamePrefs.EnumType.Binary:
						sdfFile.Set(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetString(propertyDecl.name), true);
						break;
					}
				}
			}
			sdfFile.Save();
		}
		catch (Exception ex)
		{
			Log.Error(ex.Message + "\n" + ex.StackTrace);
		}
	}

	// Token: 0x060093A3 RID: 37795 RVA: 0x0037E334 File Offset: 0x0037C534
	public void Save()
	{
		foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
		{
			if (propertyDecl.IsPersistent)
			{
				switch (propertyDecl.type)
				{
				case GamePrefs.EnumType.Int:
					SdPlayerPrefs.SetInt(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetInt(propertyDecl.name));
					break;
				case GamePrefs.EnumType.Float:
					SdPlayerPrefs.SetFloat(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetFloat(propertyDecl.name));
					break;
				case GamePrefs.EnumType.String:
					SdPlayerPrefs.SetString(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetString(propertyDecl.name));
					break;
				case GamePrefs.EnumType.Bool:
					SdPlayerPrefs.SetInt(propertyDecl.name.ToStringCached<EnumGamePrefs>(), GamePrefs.GetBool(propertyDecl.name) ? 1 : 0);
					break;
				case GamePrefs.EnumType.Binary:
					SdPlayerPrefs.SetString(propertyDecl.name.ToStringCached<EnumGamePrefs>(), Utils.ToBase64(GamePrefs.GetString(propertyDecl.name)));
					break;
				}
			}
		}
		SdPlayerPrefs.Save();
		SaveDataUtils.SaveDataManager.CommitAsync();
		Log.Out("Persistent GamePrefs saved");
	}

	// Token: 0x060093A4 RID: 37796 RVA: 0x0037E44C File Offset: 0x0037C64C
	public static object Parse(EnumGamePrefs _enum, string _val)
	{
		int num = GamePrefs.find(_enum);
		if (num == -1)
		{
			return null;
		}
		switch (GamePrefs.s_propertyList[num].type)
		{
		case GamePrefs.EnumType.Int:
		{
			int num2;
			if (!int.TryParse(_val, out num2))
			{
				num2 = 0;
			}
			return num2;
		}
		case GamePrefs.EnumType.Float:
			return StringParsers.ParseFloat(_val, 0, -1, NumberStyles.Any);
		case GamePrefs.EnumType.String:
			return _val;
		case GamePrefs.EnumType.Bool:
			return StringParsers.ParseBool(_val, 0, -1, true);
		case GamePrefs.EnumType.Binary:
			return _val;
		default:
			return null;
		}
	}

	// Token: 0x060093A5 RID: 37797 RVA: 0x0037E4D0 File Offset: 0x0037C6D0
	public static string GetString(EnumGamePrefs _eProperty)
	{
		string text;
		try
		{
			text = (string)GamePrefs.GetObject(_eProperty);
		}
		catch (InvalidCastException ex)
		{
			Log.Exception(ex, "GetString: InvalidCastException " + _eProperty.ToStringCached<EnumGamePrefs>(), "GamePrefs", new SdtdErrorCodes?(SdtdErrorCodes.InvalidCast));
			text = string.Empty;
		}
		return text;
	}

	// Token: 0x060093A6 RID: 37798 RVA: 0x0037E528 File Offset: 0x0037C728
	public static float GetFloat(EnumGamePrefs _eProperty)
	{
		float num;
		try
		{
			BaseSandboxOption baseSandboxOption = GamePrefs.sandboxReferences[(int)_eProperty];
			if (baseSandboxOption != null)
			{
				num = baseSandboxOption.GetFloatValue();
			}
			else
			{
				object obj = GamePrefs.GetObject(_eProperty);
				if (obj != null)
				{
					num = (float)obj;
				}
				else
				{
					obj = GamePrefs.GetDefault(_eProperty);
					if (obj != null)
					{
						num = (float)obj;
					}
					else
					{
						Log.Error(string.Format("GetFloat: GamePref {0}/{1} does not have a value/default", (int)_eProperty, _eProperty.ToStringCached<EnumGamePrefs>()));
						num = 0f;
					}
				}
			}
		}
		catch (InvalidCastException ex)
		{
			Log.Exception(ex, "GetFloat: InvalidCastException " + _eProperty.ToStringCached<EnumGamePrefs>(), "GamePrefs", new SdtdErrorCodes?(SdtdErrorCodes.InvalidCast));
			num = (float)GamePrefs.GetDefault(_eProperty);
		}
		return num;
	}

	// Token: 0x060093A7 RID: 37799 RVA: 0x0037E5D8 File Offset: 0x0037C7D8
	public static int GetInt(EnumGamePrefs _eProperty)
	{
		int num;
		try
		{
			BaseSandboxOption baseSandboxOption = GamePrefs.sandboxReferences[(int)_eProperty];
			if (baseSandboxOption != null)
			{
				num = baseSandboxOption.GetIntValue();
			}
			else
			{
				object obj = GamePrefs.GetObject(_eProperty);
				if (obj != null)
				{
					num = (int)obj;
				}
				else
				{
					obj = GamePrefs.GetDefault(_eProperty);
					if (obj != null)
					{
						num = (int)obj;
					}
					else
					{
						Log.Error(string.Format("GetInt: GamePref {0}/{1} does not have a value/default", (int)_eProperty, _eProperty.ToStringCached<EnumGamePrefs>()));
						num = 0;
					}
				}
			}
		}
		catch (InvalidCastException ex)
		{
			Log.Exception(ex, "GetInt: InvalidCastException " + _eProperty.ToStringCached<EnumGamePrefs>(), "GamePrefs", new SdtdErrorCodes?(SdtdErrorCodes.InvalidCast));
			num = 0;
		}
		return num;
	}

	// Token: 0x060093A8 RID: 37800 RVA: 0x0037E678 File Offset: 0x0037C878
	public static bool GetBool(EnumGamePrefs _eProperty)
	{
		bool flag;
		try
		{
			BaseSandboxOption baseSandboxOption = GamePrefs.sandboxReferences[(int)_eProperty];
			if (baseSandboxOption != null)
			{
				flag = baseSandboxOption.GetBoolValue();
			}
			else
			{
				object obj = GamePrefs.GetObject(_eProperty);
				if (obj != null)
				{
					flag = (bool)obj;
				}
				else
				{
					obj = GamePrefs.GetDefault(_eProperty);
					if (obj != null)
					{
						flag = (bool)obj;
					}
					else
					{
						Log.Error(string.Format("GetBool: GamePref {0}/{1} does not have a value/default", (int)_eProperty, _eProperty.ToStringCached<EnumGamePrefs>()));
						flag = false;
					}
				}
			}
		}
		catch (InvalidCastException ex)
		{
			Log.Exception(ex, "GetBool: InvalidCastException " + _eProperty.ToStringCached<EnumGamePrefs>(), "GamePrefs", new SdtdErrorCodes?(SdtdErrorCodes.InvalidCast));
			flag = false;
		}
		return flag;
	}

	// Token: 0x060093A9 RID: 37801 RVA: 0x0037E718 File Offset: 0x0037C918
	public static void SetupSandboxReferences()
	{
		GamePrefs.sandboxReferences = new BaseSandboxOption[316];
		for (int i = 0; i < GamePrefs.s_propertyList.Length; i++)
		{
			GamePrefs.PropertyDecl propertyDecl = GamePrefs.s_propertyList[i];
			global::SandboxOptions.SandboxOptions sandboxOptions;
			if (Enum.TryParse<global::SandboxOptions.SandboxOptions>(propertyDecl.name.ToString(), out sandboxOptions))
			{
				GamePrefs.sandboxReferences[(int)propertyDecl.name] = SandboxOptionManager.GetOption(sandboxOptions);
			}
		}
	}

	// Token: 0x060093AA RID: 37802 RVA: 0x0037E780 File Offset: 0x0037C980
	public static object GetObject(EnumGamePrefs _eProperty)
	{
		int num = (int)_eProperty;
		if (num >= GamePrefs.Instance.propertyValues.Length)
		{
			Log.Error("GamePrefs: Trying to access non-existing pref " + num.ToString());
			return null;
		}
		return GamePrefs.Instance.propertyValues[(int)_eProperty];
	}

	// Token: 0x060093AB RID: 37803 RVA: 0x0037E7C4 File Offset: 0x0037C9C4
	[PublicizedFrom(EAccessModifier.Private)]
	public static int find(EnumGamePrefs _eProperty)
	{
		for (int i = 0; i < GamePrefs.s_propertyList.Length; i++)
		{
			if (GamePrefs.s_propertyList[i].name == _eProperty)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060093AC RID: 37804 RVA: 0x0037E7F9 File Offset: 0x0037C9F9
	public static bool Exists(EnumGamePrefs _eProperty)
	{
		return GamePrefs.find(_eProperty) != -1;
	}

	// Token: 0x060093AD RID: 37805 RVA: 0x0037E808 File Offset: 0x0037CA08
	public static void SetPersistent(EnumGamePrefs _eProperty, bool _bPersistent)
	{
		int num = GamePrefs.find(_eProperty);
		if (num == -1)
		{
			Log.Error("Property value " + _eProperty.ToStringCached<EnumGamePrefs>() + " not found!");
			return;
		}
		if (_bPersistent)
		{
			GamePrefs.s_propertyList[num].bPersistent = DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
			return;
		}
		GamePrefs.s_propertyList[num].bPersistent = DeviceFlag.None;
	}

	// Token: 0x060093AE RID: 37806 RVA: 0x0037E864 File Offset: 0x0037CA64
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetObjectInternal(EnumGamePrefs _eProperty, object _value)
	{
		int num = (int)_eProperty;
		if (num >= this.propertyValues.Length)
		{
			Log.Error("GamePrefs: Trying to set non-existing pref " + num.ToString());
			return;
		}
		if (this.propertyValues[num] == null && _value == null)
		{
			return;
		}
		if (object.Equals(this.propertyValues[num], _value))
		{
			return;
		}
		this.propertyValues[num] = _value;
		GamePrefs.notifyListeners(_eProperty);
	}

	// Token: 0x060093AF RID: 37807 RVA: 0x0037E8C3 File Offset: 0x0037CAC3
	public static void SetObject(EnumGamePrefs _eProperty, object _value)
	{
		GamePrefs.Instance.SetObjectInternal(_eProperty, _value);
	}

	// Token: 0x060093B0 RID: 37808 RVA: 0x0037E8D1 File Offset: 0x0037CAD1
	public static void Set(EnumGamePrefs _eProperty, int _value)
	{
		GamePrefs.SetObject(_eProperty, _value);
	}

	// Token: 0x060093B1 RID: 37809 RVA: 0x0037E8DF File Offset: 0x0037CADF
	public static void Set(EnumGamePrefs _eProperty, float _value)
	{
		GamePrefs.SetObject(_eProperty, _value);
	}

	// Token: 0x060093B2 RID: 37810 RVA: 0x0037E8ED File Offset: 0x0037CAED
	public static void Set(EnumGamePrefs _eProperty, string _value)
	{
		GamePrefs.SetObject(_eProperty, _value);
	}

	// Token: 0x060093B3 RID: 37811 RVA: 0x0037E8F6 File Offset: 0x0037CAF6
	public static void Set(EnumGamePrefs _eProperty, bool _value)
	{
		GamePrefs.SetObject(_eProperty, _value);
	}

	// Token: 0x060093B4 RID: 37812 RVA: 0x0037E904 File Offset: 0x0037CB04
	public static object[] GetSettingsCopy()
	{
		object[] array = new object[GamePrefs.Instance.propertyValues.Length];
		Array.Copy(GamePrefs.Instance.propertyValues, array, array.Length);
		return array;
	}

	// Token: 0x060093B5 RID: 37813 RVA: 0x0037E937 File Offset: 0x0037CB37
	public static void ApplySettingsCopy(object[] _settings)
	{
		Array.Copy(_settings, GamePrefs.Instance.propertyValues, _settings.Length);
	}

	// Token: 0x060093B6 RID: 37814 RVA: 0x0037E94C File Offset: 0x0037CB4C
	public static bool IsDefault(EnumGamePrefs _eProperty)
	{
		int num = (int)_eProperty;
		if (num >= GamePrefs.Instance.propertyValues.Length)
		{
			Log.Error("GamePrefs: Trying to get default of non-existing pref " + num.ToString());
			return true;
		}
		return GamePrefs.Instance.propertyValues[num] != null && GamePrefs.Instance.propertyValues[num].Equals(GamePrefs.GetDefault(_eProperty));
	}

	// Token: 0x060093B7 RID: 37815 RVA: 0x0037E9AC File Offset: 0x0037CBAC
	public static object GetDefault(EnumGamePrefs _eProperty)
	{
		foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
		{
			if (propertyDecl.name == _eProperty)
			{
				return propertyDecl.defaultValue;
			}
		}
		return null;
	}

	// Token: 0x060093B8 RID: 37816 RVA: 0x0037E9E8 File Offset: 0x0037CBE8
	public static GamePrefs.EnumType? GetPrefType(EnumGamePrefs _eProperty)
	{
		foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
		{
			if (propertyDecl.name == _eProperty)
			{
				return new GamePrefs.EnumType?(propertyDecl.type);
			}
		}
		return null;
	}

	// Token: 0x060093B9 RID: 37817 RVA: 0x0037EA30 File Offset: 0x0037CC30
	[PublicizedFrom(EAccessModifier.Private)]
	public static void PrintNonStockWarning(GamePrefs.PropertyDecl prop, object curVal, object allowedMin, object allowedMax = null)
	{
		if (allowedMax != null)
		{
			Log.Out(string.Format("Setting for '{0}' not within the default range (server will go to the modded category): current = {1}, default = {2} - {3}", new object[]
			{
				prop.name.ToStringCached<EnumGamePrefs>(),
				curVal.ToString(),
				allowedMin.ToString(),
				allowedMax.ToString()
			}));
			return;
		}
		Log.Out(string.Format("Setting for '{0}' does not match the default (server will go to the modded category): current = {1}, default = {2}", prop.name.ToStringCached<EnumGamePrefs>(), curVal.ToString(), allowedMin.ToString()));
	}

	// Token: 0x060093BA RID: 37818 RVA: 0x0037EAA8 File Offset: 0x0037CCA8
	public static bool HasStockSettings()
	{
		bool flag = true;
		foreach (GamePrefs.PropertyDecl propertyDecl in GamePrefs.s_propertyList)
		{
			if (propertyDecl.minStockValue != null)
			{
				switch (propertyDecl.type)
				{
				case GamePrefs.EnumType.Int:
				{
					int @int = GamePrefs.GetInt(propertyDecl.name);
					int num = (int)propertyDecl.minStockValue;
					if (propertyDecl.maxStockValue == null)
					{
						if (@int != num)
						{
							GamePrefs.PrintNonStockWarning(propertyDecl, @int, num, null);
							flag = false;
						}
					}
					else
					{
						int num2 = (int)propertyDecl.maxStockValue;
						if (@int < num || @int > num2)
						{
							GamePrefs.PrintNonStockWarning(propertyDecl, @int, num, num2);
							flag = false;
						}
					}
					break;
				}
				case GamePrefs.EnumType.Float:
				{
					float @float = GamePrefs.GetFloat(propertyDecl.name);
					float num3 = (float)propertyDecl.minStockValue;
					if (propertyDecl.maxStockValue == null)
					{
						if (!Mathf.Approximately(@float, num3))
						{
							GamePrefs.PrintNonStockWarning(propertyDecl, @float, num3, null);
							flag = false;
						}
					}
					else
					{
						float num4 = (float)propertyDecl.maxStockValue;
						if (@float < num3 || @float > num4)
						{
							GamePrefs.PrintNonStockWarning(propertyDecl, @float, num3, num4);
							flag = false;
						}
					}
					break;
				}
				case GamePrefs.EnumType.String:
				case GamePrefs.EnumType.Binary:
				{
					string @string = GamePrefs.GetString(propertyDecl.name);
					string text = (string)propertyDecl.minStockValue;
					if (!@string.Equals(text))
					{
						GamePrefs.PrintNonStockWarning(propertyDecl, @string, text, null);
						flag = false;
					}
					break;
				}
				case GamePrefs.EnumType.Bool:
				{
					bool @bool = GamePrefs.GetBool(propertyDecl.name);
					bool flag2 = (bool)propertyDecl.minStockValue;
					if (@bool != flag2)
					{
						GamePrefs.PrintNonStockWarning(propertyDecl, @bool, flag2, null);
						flag = false;
					}
					break;
				}
				}
			}
		}
		return flag;
	}

	// Token: 0x060093BB RID: 37819 RVA: 0x0037EC84 File Offset: 0x0037CE84
	public static void AddChangeListener(IGamePrefsChangedListener _listener)
	{
		GamePrefs.listeners.Add(_listener);
	}

	// Token: 0x060093BC RID: 37820 RVA: 0x0037EC91 File Offset: 0x0037CE91
	public static void RemoveChangeListener(IGamePrefsChangedListener _listener)
	{
		GamePrefs.listeners.Remove(_listener);
	}

	// Token: 0x060093BD RID: 37821 RVA: 0x0037ECA0 File Offset: 0x0037CEA0
	[PublicizedFrom(EAccessModifier.Private)]
	public static void notifyListeners(EnumGamePrefs _enum)
	{
		for (int i = 0; i < GamePrefs.listeners.Count; i++)
		{
			GamePrefs.listeners[i].OnGamePrefChanged(_enum);
		}
		Action<EnumGamePrefs> onGamePrefChanged = GamePrefs.OnGamePrefChanged;
		if (onGamePrefChanged == null)
		{
			return;
		}
		onGamePrefChanged(_enum);
	}

	// Token: 0x04006E25 RID: 28197
	[PublicizedFrom(EAccessModifier.Private)]
	public static GamePrefs.PropertyDecl[] s_propertyList;

	// Token: 0x04006E26 RID: 28198
	[PublicizedFrom(EAccessModifier.Private)]
	public object[] propertyValues = new object[316];

	// Token: 0x04006E27 RID: 28199
	[PublicizedFrom(EAccessModifier.Private)]
	public static BaseSandboxOption[] sandboxReferences;

	// Token: 0x04006E28 RID: 28200
	[PublicizedFrom(EAccessModifier.Private)]
	public static GamePrefs m_Instance;

	// Token: 0x04006E29 RID: 28201
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<IGamePrefsChangedListener> listeners = new List<IGamePrefsChangedListener>();

	// Token: 0x0200121B RID: 4635
	public enum EnumType
	{
		// Token: 0x04006E2C RID: 28204
		Int,
		// Token: 0x04006E2D RID: 28205
		Float,
		// Token: 0x04006E2E RID: 28206
		String,
		// Token: 0x04006E2F RID: 28207
		Bool,
		// Token: 0x04006E30 RID: 28208
		Binary
	}

	// Token: 0x0200121C RID: 4636
	public struct PropertyDecl
	{
		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x060093C0 RID: 37824 RVA: 0x0037ED07 File Offset: 0x0037CF07
		public bool IsPersistent
		{
			get
			{
				return this.bPersistent.HasFlag(DeviceFlag.StandaloneWindows);
			}
		}

		// Token: 0x060093C1 RID: 37825 RVA: 0x0037ED20 File Offset: 0x0037CF20
		public PropertyDecl(EnumGamePrefs _name, DeviceFlag _bPersistent, GamePrefs.EnumType _type, object _defaultValue, object _minStockValue, object _maxStockValue, Dictionary<DeviceFlag, object> _deviceDefaults = null)
		{
			this.name = _name;
			this.type = _type;
			this.bPersistent = _bPersistent;
			this.minStockValue = _minStockValue;
			this.maxStockValue = _maxStockValue;
			if (_deviceDefaults != null && _deviceDefaults.ContainsKey(DeviceFlag.StandaloneWindows))
			{
				this.defaultValue = _deviceDefaults[DeviceFlag.StandaloneWindows];
				return;
			}
			this.defaultValue = _defaultValue;
		}

		// Token: 0x04006E31 RID: 28209
		public EnumGamePrefs name;

		// Token: 0x04006E32 RID: 28210
		public GamePrefs.EnumType type;

		// Token: 0x04006E33 RID: 28211
		public object defaultValue;

		// Token: 0x04006E34 RID: 28212
		public DeviceFlag bPersistent;

		// Token: 0x04006E35 RID: 28213
		public object minStockValue;

		// Token: 0x04006E36 RID: 28214
		public object maxStockValue;
	}
}
