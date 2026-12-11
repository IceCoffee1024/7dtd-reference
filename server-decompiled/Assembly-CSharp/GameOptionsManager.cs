using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Platform;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x02001204 RID: 4612
public static class GameOptionsManager
{
	// Token: 0x140000F3 RID: 243
	// (add) Token: 0x06009343 RID: 37699 RVA: 0x003797FC File Offset: 0x003779FC
	// (remove) Token: 0x06009344 RID: 37700 RVA: 0x00379830 File Offset: 0x00377A30
	public static event Action<int, int> ResolutionChanged;

	// Token: 0x140000F4 RID: 244
	// (add) Token: 0x06009345 RID: 37701 RVA: 0x00379864 File Offset: 0x00377A64
	// (remove) Token: 0x06009346 RID: 37702 RVA: 0x00379898 File Offset: 0x00377A98
	public static event Action<int> TextureQualityChanged;

	// Token: 0x140000F5 RID: 245
	// (add) Token: 0x06009347 RID: 37703 RVA: 0x003798CC File Offset: 0x00377ACC
	// (remove) Token: 0x06009348 RID: 37704 RVA: 0x00379900 File Offset: 0x00377B00
	public static event Action<int> TextureFilterChanged;

	// Token: 0x140000F6 RID: 246
	// (add) Token: 0x06009349 RID: 37705 RVA: 0x00379934 File Offset: 0x00377B34
	// (remove) Token: 0x0600934A RID: 37706 RVA: 0x00379968 File Offset: 0x00377B68
	public static event Action<int> ShadowDistanceChanged;

	// Token: 0x140000F7 RID: 247
	// (add) Token: 0x0600934B RID: 37707 RVA: 0x0037999C File Offset: 0x00377B9C
	// (remove) Token: 0x0600934C RID: 37708 RVA: 0x003799D0 File Offset: 0x00377BD0
	public static event Action OnGameOptionsApplied;

	// Token: 0x0600934D RID: 37709 RVA: 0x00379A04 File Offset: 0x00377C04
	[PublicizedFrom(EAccessModifier.Private)]
	static GameOptionsManager()
	{
		GameOptionsManager.initQualityPresets();
	}

	// Token: 0x0600934E RID: 37710 RVA: 0x00379ADF File Offset: 0x00377CDF
	public static void ValidateGamePrefs()
	{
		GamePrefs.OnGamePrefChanged += GameOptionsManager.OnGamePrefChanged;
		GameOptionsManager.ValidateFoV();
		GameOptionsManager.ValidateFoV3P();
		GameOptionsManager.ValidateTreeDistance();
		GameOptionsManager.ValidateHudSize();
		GameOptionsManager.ValidateShadowDistance();
	}

	// Token: 0x0600934F RID: 37711 RVA: 0x00379B0C File Offset: 0x00377D0C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void OnGamePrefChanged(EnumGamePrefs _pref)
	{
		if (_pref <= EnumGamePrefs.OptionsHudSize)
		{
			if (_pref <= EnumGamePrefs.OptionsGfxShadowDistance)
			{
				if (_pref == EnumGamePrefs.OptionsOverallAudioVolumeLevel)
				{
					AudioListener.volume = GamePrefs.GetFloat(EnumGamePrefs.OptionsOverallAudioVolumeLevel);
					return;
				}
				if (_pref != EnumGamePrefs.OptionsGfxShadowDistance)
				{
					return;
				}
				GameOptionsManager.ValidateShadowDistance();
				return;
			}
			else
			{
				if (_pref == EnumGamePrefs.OptionsGfxFOV)
				{
					GameOptionsManager.ValidateFoV();
					return;
				}
				if (_pref != EnumGamePrefs.OptionsHudSize)
				{
					return;
				}
				GameOptionsManager.ValidateHudSize();
				return;
			}
		}
		else if (_pref <= EnumGamePrefs.OptionsGfxTreeDistance)
		{
			if (_pref == EnumGamePrefs.OptionsGfxWaterPtlLimiter)
			{
				WaterSplashCubes.particleLimiter = GamePrefs.GetFloat(EnumGamePrefs.OptionsGfxWaterPtlLimiter);
				return;
			}
			if (_pref != EnumGamePrefs.OptionsGfxTreeDistance)
			{
				return;
			}
			GameOptionsManager.ValidateTreeDistance();
			return;
		}
		else
		{
			if (_pref == EnumGamePrefs.OptionsMumblePositionalAudioSupport)
			{
				GameOptionsManager.UpdateMumblePositionalAudioState();
				return;
			}
			if (_pref != EnumGamePrefs.OptionsGfxFOV3P)
			{
				return;
			}
			GameOptionsManager.ValidateFoV3P();
			return;
		}
	}

	// Token: 0x06009350 RID: 37712 RVA: 0x00379BA8 File Offset: 0x00377DA8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ValidateFoV()
	{
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxFOV);
		if (@int < Constants.cMinCameraFieldOfView)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxFOV, Constants.cMinCameraFieldOfView);
			return;
		}
		if (@int > Constants.cMaxCameraFieldOfView)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxFOV, Constants.cMaxCameraFieldOfView);
		}
	}

	// Token: 0x06009351 RID: 37713 RVA: 0x00379BE8 File Offset: 0x00377DE8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ValidateFoV3P()
	{
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxFOV3P);
		if (@int < Constants.cMinCameraFieldOfView)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxFOV3P, Constants.cMinCameraFieldOfView);
			return;
		}
		if (@int > Constants.cMaxCameraFieldOfView)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxFOV3P, Constants.cMaxCameraFieldOfView);
		}
	}

	// Token: 0x06009352 RID: 37714 RVA: 0x00379C2F File Offset: 0x00377E2F
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ValidateTreeDistance()
	{
		if (GamePrefs.GetInt(EnumGamePrefs.OptionsGfxTreeDistance) < 2)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxTreeDistance, 2);
		}
	}

	// Token: 0x06009353 RID: 37715 RVA: 0x00379C4C File Offset: 0x00377E4C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ValidateHudSize()
	{
		float @float = GamePrefs.GetFloat(EnumGamePrefs.OptionsHudSize);
		if ((double)@float < 0.01)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsHudSize, 1f);
			return;
		}
		if ((double)@float < 0.5)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsHudSize, 0.5f);
		}
	}

	// Token: 0x06009354 RID: 37716 RVA: 0x00379C9D File Offset: 0x00377E9D
	[PublicizedFrom(EAccessModifier.Private)]
	public static void UpdateMumblePositionalAudioState()
	{
		if (GamePrefs.GetBool(EnumGamePrefs.OptionsMumblePositionalAudioSupport))
		{
			MumblePositionalAudio.Init();
			return;
		}
		MumblePositionalAudio.Destroy();
	}

	// Token: 0x06009355 RID: 37717 RVA: 0x00379CB8 File Offset: 0x00377EB8
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ValidateShadowDistance()
	{
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxShadowDistance);
		if (@int >= 5 && @int < 20)
		{
			GamePrefs.Set(EnumGamePrefs.OptionsGfxShadowDistance, 20);
		}
	}

	// Token: 0x06009356 RID: 37718 RVA: 0x00379CE0 File Offset: 0x00377EE0
	public static void ApplyAllOptions(LocalPlayerUI _playerUi)
	{
		QualitySettings.antiAliasing = 0;
		float streamingMipmapBudget = GameOptionsPlatforms.GetStreamingMipmapBudget();
		QualitySettings.streamingMipmapsMemoryBudget = streamingMipmapBudget;
		Log.Out("ApplyAllOptions streaming budget {0} MB", new object[] { streamingMipmapBudget });
		QualitySettings.softParticles = GamePrefs.GetFloat(EnumGamePrefs.OptionsGfxWaterPtlLimiter) >= 0.51f;
		GameOptionsManager.ApplyScreenResolution();
		AudioListener.volume = Math.Min(GamePrefs.GetFloat(EnumGamePrefs.OptionsOverallAudioVolumeLevel), 1f);
		GameOptionsManager.ApplyShadowQuality();
		GameOptionsManager.ApplyTextureQuality(-1);
		GameOptionsManager.ApplyTextureFilter();
		GameOptionsManager.ApplyCameraOptions(null);
		Shader.globalMaximumLOD = 400 + GamePrefs.GetInt(EnumGamePrefs.OptionsGfxObjQuality) * 100;
		QualitySettings.lodBias = GameOptionsManager.GetLODBias();
		GameOptionsManager.ApplyTerrainOptions();
		MeshDescription.SetGrassQuality();
		MeshDescription.SetWaterQuality();
		Action onGameOptionsApplied = GameOptionsManager.OnGameOptionsApplied;
		if (onGameOptionsApplied == null)
		{
			return;
		}
		onGameOptionsApplied();
	}

	// Token: 0x06009357 RID: 37719 RVA: 0x00379DA0 File Offset: 0x00377FA0
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ApplyScreenResolution()
	{
		ValueTuple<int, int, FullScreenMode> screenOptions = PlatformApplicationManager.Application.ScreenOptions;
		int item = screenOptions.Item1;
		int item2 = screenOptions.Item2;
		FullScreenMode item3 = screenOptions.Item3;
		Resolution currentResolution = PlatformApplicationManager.Application.GetCurrentResolution();
		Log.Out("ApplyAllOptions current screen {0} x {1}, {2}hz, window {3} x {4}, mode {5}", new object[]
		{
			currentResolution.width,
			currentResolution.height,
			currentResolution.refreshRateRatio.value,
			Screen.width,
			Screen.height,
			Screen.fullScreenMode
		});
		GameOptionsManager.SetResolution(item, item2, item3);
	}

	// Token: 0x06009358 RID: 37720 RVA: 0x00379E4C File Offset: 0x0037804C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ApplyShadowQuality()
	{
		Vector3 vector = new Vector3(0.06f, 0.15f, 0.35f);
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxShadowDistance);
		switch (@int)
		{
		case 0:
			QualitySettings.shadowDistance = 35f;
			QualitySettings.shadowCascades = 2;
			QualitySettings.shadowCascade2Split = 0.33f;
			goto IL_00C8;
		case 1:
			QualitySettings.shadowDistance = 80f;
			QualitySettings.shadowCascades = 4;
			QualitySettings.shadowCascade4Split = vector;
			goto IL_00C8;
		case 2:
			QualitySettings.shadowDistance = 120f;
			QualitySettings.shadowCascades = 4;
			QualitySettings.shadowCascade4Split = vector;
			goto IL_00C8;
		case 3:
			QualitySettings.shadowDistance = 200f;
			QualitySettings.shadowCascades = 4;
			QualitySettings.shadowCascade4Split = vector * 0.8f;
			goto IL_00C8;
		}
		QualitySettings.shadowDistance = 300f;
		QualitySettings.shadowCascades = 4;
		QualitySettings.shadowCascade4Split = vector * 0.6f;
		IL_00C8:
		if (GameOptionsManager.ShadowDistanceChanged != null)
		{
			GameOptionsManager.ShadowDistanceChanged(@int);
		}
		switch (GamePrefs.GetInt(EnumGamePrefs.OptionsGfxShadowQuality))
		{
		case 0:
			QualitySettings.shadows = ShadowQuality.Disable;
			return;
		case 1:
			QualitySettings.shadows = ShadowQuality.HardOnly;
			QualitySettings.shadowResolution = ShadowResolution.Medium;
			return;
		case 2:
			QualitySettings.shadows = ShadowQuality.All;
			QualitySettings.shadowResolution = ShadowResolution.Medium;
			return;
		case 3:
			QualitySettings.shadows = ShadowQuality.All;
			QualitySettings.shadowResolution = ShadowResolution.High;
			return;
		case 4:
			QualitySettings.shadows = ShadowQuality.All;
			QualitySettings.shadowResolution = ShadowResolution.High;
			return;
		case 5:
			QualitySettings.shadows = ShadowQuality.All;
			QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
			return;
		default:
			return;
		}
	}

	// Token: 0x06009359 RID: 37721 RVA: 0x00379FA4 File Offset: 0x003781A4
	public static float GetLODBias()
	{
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxObjQuality);
		switch (@int)
		{
		case 0:
			return 0.5f;
		case 1:
			return 0.65f;
		case 2:
			return 0.8f;
		case 3:
			return 1.2f;
		case 4:
			return 1.7f;
		default:
			return (float)@int / 100f;
		}
	}

	// Token: 0x0600935A RID: 37722 RVA: 0x00379FFC File Offset: 0x003781FC
	public static void CheckResolution()
	{
		if (GameOptionsManager.screenExclusiveCheckDelay > 0 && --GameOptionsManager.screenExclusiveCheckDelay == 0)
		{
			GameOptionsManager.screenExclusiveCheckDelay = 10;
			if (Screen.width != GameOptionsManager.screenWidth || Screen.height != GameOptionsManager.screenHeight)
			{
				Log.Warning("Fullscreen Exclusive failed! Reverting to {0} x {1}", new object[]
				{
					GameOptionsManager.screenWidth,
					GameOptionsManager.screenHeight
				});
				GameOptionsManager.SetResolution(GameOptionsManager.screenWidth, GameOptionsManager.screenHeight, FullScreenMode.Windowed);
			}
		}
	}

	// Token: 0x0600935B RID: 37723 RVA: 0x0037A07C File Offset: 0x0037827C
	public static void SetResolution(int _width, int _height, FullScreenMode _fullscreen = FullScreenMode.Windowed)
	{
		if (Screen.width == _width && Screen.height == _height && Screen.fullScreenMode == _fullscreen)
		{
			return;
		}
		Resolution currentResolution = PlatformApplicationManager.Application.GetCurrentResolution();
		Log.Out("SetResolution was screen {0} x {1}, {2}hz, window {3} x {4}, mode {5}", new object[]
		{
			currentResolution.width,
			currentResolution.height,
			currentResolution.refreshRateRatio.value,
			Screen.width,
			Screen.height,
			Screen.fullScreenMode
		});
		Log.Out("SetResolution to {0} x {1}, mode {2}", new object[] { _width, _height, _fullscreen });
		GameOptionsManager.screenWidth = _width;
		GameOptionsManager.screenHeight = _height;
		GameOptionsManager.screenExclusiveCheckDelay = ((_fullscreen == FullScreenMode.ExclusiveFullScreen) ? 10 : 0);
		PlatformApplicationManager.Application.SetResolution(_width, _height, _fullscreen);
		if (GameOptionsManager.ResolutionChanged != null)
		{
			GameOptionsManager.ResolutionChanged(_width, _height);
		}
	}

	// Token: 0x0600935C RID: 37724 RVA: 0x0037A180 File Offset: 0x00378380
	public static int GetTextureQuality(int _overrideValue = -1)
	{
		if (_overrideValue != -1)
		{
			return _overrideValue;
		}
		int num = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxTexQuality);
		if (Constants.Is32BitOs && num < 2)
		{
			num = 2;
		}
		return Utils.FastMax(num, GameOptionsManager.CalcTextureQualityMin());
	}

	// Token: 0x0600935D RID: 37725 RVA: 0x0037A1B5 File Offset: 0x003783B5
	public static int CalcTextureQualityMin()
	{
		return GameOptionsPlatforms.CalcTextureQualityMin();
	}

	// Token: 0x0600935E RID: 37726 RVA: 0x0037A1BC File Offset: 0x003783BC
	public static void ApplyTextureQuality(int _overrideValue = -1)
	{
		int textureQuality = GameOptionsManager.GetTextureQuality(_overrideValue);
		QualitySettings.streamingMipmapsActive = true;
		QualitySettings.streamingMipmapsMaxLevelReduction = Math.Max(3, GameRenderManager.TextureMipmapLimit);
		GameRenderManager.TextureMipmapLimit = textureQuality;
		float num = 0.6776996f;
		if (textureQuality > 0)
		{
			if (textureQuality == 1)
			{
				num = 0.6f;
			}
			else if (textureQuality == 2)
			{
				num = 0.5f;
			}
			else if (textureQuality == 3)
			{
				num = 0.4f;
			}
		}
		Shader.SetGlobalFloat("_MipSlope", num);
		if (GameOptionsManager.TextureQualityChanged != null)
		{
			GameOptionsManager.TextureQualityChanged(textureQuality);
		}
		Log.Out("Texture quality is set to " + GameRenderManager.TextureMipmapLimit.ToString());
	}

	// Token: 0x0600935F RID: 37727 RVA: 0x0037A251 File Offset: 0x00378451
	public static int GetTextureFilter()
	{
		return GameOptionsPlatforms.ApplyTextureFilterLimit(GamePrefs.GetInt(EnumGamePrefs.OptionsGfxTexFilter));
	}

	// Token: 0x06009360 RID: 37728 RVA: 0x0037A264 File Offset: 0x00378464
	public static void ApplyTextureFilter()
	{
		int textureFilter = GameOptionsManager.GetTextureFilter();
		QualitySettings.anisotropicFiltering = ((textureFilter == 0) ? AnisotropicFiltering.Disable : ((textureFilter <= 3) ? AnisotropicFiltering.Enable : AnisotropicFiltering.ForceEnable));
		if (GameOptionsManager.TextureFilterChanged != null)
		{
			GameOptionsManager.TextureFilterChanged(textureFilter);
		}
		Log.Out("ApplyTextureFilter {0}, AF {1}", new object[]
		{
			textureFilter,
			QualitySettings.anisotropicFiltering
		});
	}

	// Token: 0x06009361 RID: 37729 RVA: 0x0037A2C4 File Offset: 0x003784C4
	public static void ApplyCameraOptions(EntityPlayerLocal _playerLocal = null)
	{
		bool flag = false;
		GameRenderManager.ApplyCameraOptions(_playerLocal);
		Camera[] array;
		if (_playerLocal)
		{
			array = _playerLocal.GetComponentsInChildren<Camera>();
		}
		else
		{
			array = Camera.allCameras;
		}
		foreach (Camera camera in array)
		{
			if ((camera.cullingMask & 4096) == 0)
			{
				DepthOfField depthOfField;
				if (camera.TryGetComponent<DepthOfField>(out depthOfField))
				{
					depthOfField.enabled = flag;
				}
				camera.allowHDR = true;
				int num = (GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled) ? GamePrefs.GetInt(EnumGamePrefs.OptionsGfxFOV) : Constants.cDefaultCameraFieldOfView);
				camera.fieldOfView = (float)num;
				camera.renderingPath = RenderingPath.DeferredShading;
				if (QualitySettings.antiAliasing != 0 && camera.actualRenderingPath == RenderingPath.DeferredShading)
				{
					Log.Warning("QualitySettings antialiasing has been enabled but the rendering path is set to deferred. This is incompatible and wastes memory and so will be disabled");
					QualitySettings.antiAliasing = 0;
				}
				camera.farClipPlane = 2000f;
			}
		}
	}

	// Token: 0x06009362 RID: 37730 RVA: 0x0037A384 File Offset: 0x00378584
	public static void ApplyTerrainOptions()
	{
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxTerrainQuality);
		if (@int <= 1)
		{
			Shader.EnableKeyword("GAME_TERRAINLOWQ");
		}
		else
		{
			Shader.DisableKeyword("GAME_TERRAINLOWQ");
		}
		if (@int == 0)
		{
			Shader.DisableKeyword("_MAX3LAYER");
			Shader.EnableKeyword("_MAX2LAYER");
		}
		else if (@int <= 1)
		{
			Shader.DisableKeyword("_MAX2LAYER");
			Shader.EnableKeyword("_MAX3LAYER");
		}
		else
		{
			Shader.DisableKeyword("_MAX2LAYER");
			Shader.DisableKeyword("_MAX3LAYER");
		}
		Log.Out("ApplyTerrainOptions {0}", new object[] { @int });
	}

	// Token: 0x06009363 RID: 37731 RVA: 0x0037A418 File Offset: 0x00378618
	[PublicizedFrom(EAccessModifier.Private)]
	public static void initQualityPresets()
	{
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxAA] = new List<object> { 0, 1, 2, 4, 4, null, 3, null, 3 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxAASharpness] = new List<object> { 0f, 0f, 0f, 0.5f, 0.6f, null, 0.85f, null, 0.85f };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxMotionBlur] = new List<object> { 0, 0, 1, 1, 2, null, 2, null, 2 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxTexQuality] = new List<object>
		{
			3,
			2,
			1,
			0,
			0,
			null,
			DeviceFlag.XBoxSeriesS.IsCurrent() ? 1 : 0,
			null,
			DeviceFlag.XBoxSeriesS.IsCurrent() ? 1 : 0
		};
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxTexFilter] = new List<object> { 0, 0, 1, 2, 3, null, 3, null, 3 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxReflectQuality] = new List<object> { 0, 0, 1, 2, 3, null, 3, null, 3 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxReflectShadows] = new List<object> { false, false, false, false, true, null, true, null, true };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxShadowDistance] = new List<object> { 0, 0, 1, 2, 3, null, 1, null, 3 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxShadowQuality] = new List<object>
		{
			0,
			1,
			2,
			3,
			4,
			null,
			2,
			null,
			DeviceFlag.XBoxSeriesS.IsCurrent() ? 2 : 3
		};
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxLODDistance] = new List<object> { 0f, 0.25f, 0.5f, 0.75f, 1f, null, 0.75f, null, 0.75f };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxTerrainQuality] = new List<object> { 0, 1, 2, 3, 4, null, 2, null, 4 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxObjQuality] = new List<object>
		{
			0,
			1,
			2,
			3,
			4,
			null,
			2,
			null,
			DeviceFlag.XBoxSeriesS.IsCurrent() ? 3 : 4
		};
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxGrassDistance] = new List<object> { 0, 1, 2, 3, 3, null, 2, null, 3 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxBloom] = new List<object> { false, false, true, true, true, null, true, null, true };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxDOF] = new List<object> { false, false, false, false, false, null, false, null, false };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxSSAO] = new List<object> { false, false, true, true, true, null, true, null, true };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxSSReflections] = new List<object> { 0, 1, 1, 2, 3, null, 1, null, 1 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxSunShafts] = new List<object> { false, false, true, true, true, null, true, null, true };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxWaterQuality] = new List<object> { 0, 0, 1, 1, 1, null, 1, null, 1 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxWaterPtlLimiter] = new List<object> { 0f, 0.2f, 0.5f, 0.75f, 1f, null, 0.75f, null, 0.75f };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxSignQuality] = new List<object> { 0, 1, 2, 3, 4, null, 2, null, 2 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxOcclusion] = new List<object> { false, true, true, true, true, null, true, null, true };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxViewDistance] = new List<object> { 5, 5, 6, 6, 7, null, 6, null, 6 };
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxDynamicScale] = new List<object>
		{
			null,
			null,
			null,
			null,
			null,
			null,
			DeviceFlag.XBoxSeriesS.IsCurrent() ? 0.6f : 0.5f,
			null,
			0.75f
		};
		GameOptionsManager.QualityPresets[EnumGamePrefs.OptionsGfxFSRPreset] = new List<object> { null, null, null, null, null, null, 0, null, 2 };
	}

	// Token: 0x06009364 RID: 37732 RVA: 0x0037AFEC File Offset: 0x003791EC
	public static void SetGraphicsQuality()
	{
		int @int = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxQualityPreset);
		if (@int < 0)
		{
			Log.Warning(string.Format("SetGraphicsQuality: Selected preset is negative ({0})", @int));
			return;
		}
		foreach (KeyValuePair<EnumGamePrefs, List<object>> keyValuePair in GameOptionsManager.QualityPresets)
		{
			EnumGamePrefs enumGamePrefs;
			List<object> list;
			keyValuePair.Deconstruct(out enumGamePrefs, out list);
			EnumGamePrefs enumGamePrefs2 = enumGamePrefs;
			List<object> list2 = list;
			if (@int >= list2.Count)
			{
				Log.Warning(string.Format("SetGraphicsQuality: Skipping GamePref {0}, selected preset ({1}) outside of defined values ({2})", enumGamePrefs2.ToStringCached<EnumGamePrefs>(), @int, list2.Count));
			}
			else
			{
				object obj = list2[@int];
				if (obj == null)
				{
					Log.Warning(string.Format("SetGraphicsQuality: Skipping GamePref {0}, selected preset ({1}) does not have a value defined for this setting", enumGamePrefs2.ToStringCached<EnumGamePrefs>(), @int));
				}
				else
				{
					GamePrefs.SetObject(enumGamePrefs2, obj);
				}
			}
		}
	}

	// Token: 0x06009365 RID: 37733 RVA: 0x0037B0D4 File Offset: 0x003792D4
	public static double GetUiSizeLimit(double _aspectRation)
	{
		int num = 0;
		while (_aspectRation > GameOptionsManager.uiScaleLimits[num].Item1)
		{
			num++;
		}
		return GameOptionsManager.uiScaleLimits[num].Item2;
	}

	// Token: 0x06009366 RID: 37734 RVA: 0x0037B10C File Offset: 0x0037930C
	public static double GetUiSizeLimit()
	{
		Vector2i currentScreenSize = GameOptionsManager.CurrentScreenSize;
		return GameOptionsManager.GetUiSizeLimit((double)currentScreenSize.x / (double)currentScreenSize.y);
	}

	// Token: 0x06009367 RID: 37735 RVA: 0x0037B134 File Offset: 0x00379334
	public static float GetActiveUiScale()
	{
		float num = (float)GameOptionsManager.GetUiSizeLimit();
		float @float = GamePrefs.GetFloat(EnumGamePrefs.OptionsHudSize);
		return Utils.FastMin(num, @float);
	}

	// Token: 0x170011C5 RID: 4549
	// (get) Token: 0x06009368 RID: 37736 RVA: 0x0037B158 File Offset: 0x00379358
	public static Vector2i CurrentScreenSize
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return new Vector2i(Screen.width, Screen.height);
		}
	}

	// Token: 0x04006CA3 RID: 27811
	[PublicizedFrom(EAccessModifier.Private)]
	public static int screenWidth;

	// Token: 0x04006CA4 RID: 27812
	[PublicizedFrom(EAccessModifier.Private)]
	public static int screenHeight;

	// Token: 0x04006CA5 RID: 27813
	[PublicizedFrom(EAccessModifier.Private)]
	public static int screenExclusiveCheckDelay;

	// Token: 0x04006CA6 RID: 27814
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cScreenExclusiveFrameWait = 10;

	// Token: 0x04006CA8 RID: 27816
	public static readonly EnumDictionary<EnumGamePrefs, List<object>> QualityPresets = new EnumDictionary<EnumGamePrefs, List<object>>();

	// Token: 0x04006CA9 RID: 27817
	[TupleElementNames(new string[] { "aspectLimit", "scaleLimit" })]
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ValueTuple<double, double>[] uiScaleLimits = new ValueTuple<double, double>[]
	{
		new ValueTuple<double, double>(1.2, 0.65),
		new ValueTuple<double, double>(1.26, 0.7),
		new ValueTuple<double, double>(1.34, 0.75),
		new ValueTuple<double, double>(1.51, 0.85),
		new ValueTuple<double, double>(1.61, 0.9),
		new ValueTuple<double, double>(1000.0, 1.0)
	};
}
