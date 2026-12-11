using System;
using System.Collections.Generic;
using InControl;
using Platform;
using TriggerEffects;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.Serialization;

// Token: 0x02001514 RID: 5396
[global::UnityEngine.Scripting.Preserve]
public class TriggerEffectManager : IDisposable
{
	// Token: 0x170013FE RID: 5118
	// (get) Token: 0x0600A8F6 RID: 43254 RVA: 0x003EF81B File Offset: 0x003EDA1B
	// (set) Token: 0x0600A8F7 RID: 43255 RVA: 0x003EF823 File Offset: 0x003EDA23
	public bool Enabled
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this._enabled;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this._enabled = value;
			this._stateChanged = true;
		}
	}

	// Token: 0x0600A8F8 RID: 43256 RVA: 0x003EF834 File Offset: 0x003EDA34
	public TriggerEffectManager()
	{
		this.PollSetting();
		this._stateChanged = false;
		for (int i = 0; i < this.vibrationAudioSources.Length; i++)
		{
			this.vibrationAudioSources[i] = new AudioGamepadRumbleSource();
		}
		this.Init();
		InputManager.OnDeviceAttached += this.OnControllerConnected;
	}

	// Token: 0x0600A8F9 RID: 43257 RVA: 0x003EF8A3 File Offset: 0x003EDAA3
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnControllerConnected(InputDevice device)
	{
		this.Shutdown();
		this.PollSetting();
		this.Init();
		this._stateChanged = true;
		GameManager.Instance.triggerEffectManager.EnableVibration();
	}

	// Token: 0x0600A8FA RID: 43258 RVA: 0x003EF8CD File Offset: 0x003EDACD
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnGamePrefChanged(EnumGamePrefs _pref)
	{
		if (_pref == EnumGamePrefs.OptionsControllerTriggerEffects)
		{
			TriggerEffectManager.SetEnabled(GamePrefs.GetBool(_pref));
			return;
		}
		if (_pref != EnumGamePrefs.OptionsControllerVibrationStrength)
		{
			return;
		}
		TriggerEffectManager.UpdateControllerVibrationStrength();
	}

	// Token: 0x0600A8FB RID: 43259 RVA: 0x003EF8F4 File Offset: 0x003EDAF4
	public void Init()
	{
		try
		{
			TriggerEffectDualsensePC.InitTriggerEffectManager(ref this._controllersConnected);
		}
		catch (DllNotFoundException ex)
		{
			Log.Warning(string.Format("[TriggerEffectManager] Failed to load ControllerExt, disabling. Details: {0}", ex));
			GamePrefs.Set(EnumGamePrefs.OptionsControllerTriggerEffects, false);
			return;
		}
		TriggerEffectDualsense.InitTriggerEffectManager();
		TriggerEffectManager.UpdateControllerVibrationStrength();
		this.EnableVibration();
		this.InitializeLightbarGradient();
		PlatformManager.NativePlatform.Input.OnLastInputStyleChanged += this.OnLastInputStyleChanged;
		GamePrefs.OnGamePrefChanged += this.OnGamePrefChanged;
	}

	// Token: 0x0600A8FC RID: 43260 RVA: 0x003EF980 File Offset: 0x003EDB80
	public void EnableVibration()
	{
		TriggerEffectDualsensePC.EnableVibration();
		TriggerEffectDualsense.EnableVibration();
	}

	// Token: 0x0600A8FD RID: 43261 RVA: 0x003EF98C File Offset: 0x003EDB8C
	[PublicizedFrom(EAccessModifier.Private)]
	public void InitializeLightbarGradient()
	{
		TriggerEffectManager.lightbarGradients = Resources.Load<LightbarGradients>("Data/LightBarGradients");
	}

	// Token: 0x0600A8FE RID: 43262 RVA: 0x003EF99D File Offset: 0x003EDB9D
	public static void SetEnabled(bool _enabled)
	{
		GameManager.Instance.triggerEffectManager.Enabled = _enabled;
	}

	// Token: 0x0600A8FF RID: 43263 RVA: 0x003EF9AF File Offset: 0x003EDBAF
	[PublicizedFrom(EAccessModifier.Private)]
	public byte FloatToByte(float value)
	{
		return (byte)(Mathf.Clamp01(value) * 255f);
	}

	// Token: 0x0600A900 RID: 43264 RVA: 0x003EF9C0 File Offset: 0x003EDBC0
	public void Update()
	{
		if (GameManager.Instance.World != null && TriggerEffectManager.audioRumbleStrength > 0f && !GameManager.Instance.IsPaused() && PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard)
		{
			int num = 0;
			int num2 = 0;
			this.targetLeftAudioStrength = 0f;
			this.targetRightAudioStrength = 0f;
			Transform transform;
			if (GameManager.Instance.World != null)
			{
				EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
				transform = ((primaryPlayer != null) ? primaryPlayer.cameraTransform : null);
			}
			else
			{
				transform = LocalPlayerUI.primaryUI.uiCamera.transform;
			}
			foreach (AudioGamepadRumbleSource audioGamepadRumbleSource in this.vibrationAudioSources)
			{
				if (audioGamepadRumbleSource.audioSrc != null)
				{
					if (audioGamepadRumbleSource.audioSrc.isPlaying)
					{
						float num3 = audioGamepadRumbleSource.GetSample(0);
						if (audioGamepadRumbleSource.locationBased)
						{
							float num4 = 1f - Vector3.Distance(transform.position, audioGamepadRumbleSource.audioSrc.transform.position) / audioGamepadRumbleSource.audioSrc.maxDistance;
							if (num4 < 0.9f)
							{
								goto IL_0184;
							}
							num3 *= num4;
						}
						num3 *= audioGamepadRumbleSource.strengthMultiplier * audioGamepadRumbleSource.audioSrc.pitch * TriggerEffectManager.audioRumbleStrength;
						if (num3 > 0f)
						{
							num2++;
							this.targetRightAudioStrength += num3;
						}
						else if (num3 < 0f)
						{
							num++;
							this.targetLeftAudioStrength += num3;
						}
					}
					else
					{
						audioGamepadRumbleSource.Clear();
					}
				}
				IL_0184:;
			}
			if (num > 0 || num2 > 0)
			{
				if (num > 0)
				{
					this.targetLeftAudioStrength /= (float)num;
				}
				if (num2 > 0)
				{
					this.targetRightAudioStrength /= (float)num2;
				}
				this.leftAudioStrength = Mathf.Lerp(this.leftAudioStrength, this.targetLeftAudioStrength, Time.deltaTime * 15f);
				this.rightAudioStrength = Mathf.Lerp(this.rightAudioStrength, this.targetRightAudioStrength, Time.deltaTime * 15f);
				InputManager.ActiveDevice.Vibrate(-this.leftAudioStrength, this.rightAudioStrength);
				this.SetGamepadVibration(-this.leftAudioStrength + this.rightAudioStrength);
				this.SetDualSenseVibration(this.FloatToByte(-this.leftAudioStrength * 0.25f), this.FloatToByte(this.rightAudioStrength * 0.25f));
			}
			else
			{
				this.SetDualSenseVibration(0, 0);
				InputManager.ActiveDevice.StopVibration();
				this.SetGamepadVibration(0f);
			}
		}
		TriggerEffectDualsensePC.PCConnectedUpdate(ref this._controllersConnected, this._currentEffectLeft.DualsenseEffect, this._currentEffectRight.DualsenseEffect);
		TriggerEffectDualsense.ConnectedUpdate(this._currentEffectLeft.DualsenseEffect, this._currentEffectRight.DualsenseEffect);
		if (this.Enabled && !this.inUI)
		{
			TriggerEffectDualsensePC.PCTriggerUpdate(this._stateChanged, this._currentEffectLeft.DualsenseEffect, this._currentEffectRight.DualsenseEffect);
			TriggerEffectDualsense.Update(this._currentEffectLeft.DualsenseEffect, this._currentEffectRight.DualsenseEffect);
		}
		else if (this._stateChanged && (!this.Enabled || this.inUI))
		{
			this.SetGamepadTriggerEffectOff(TriggerEffectManager.GamepadTrigger.RightTrigger);
			this.SetGamepadTriggerEffectOff(TriggerEffectManager.GamepadTrigger.LeftTrigger);
			TriggerEffectDualsensePC.DualsensePCSetEffectToOff();
			TriggerEffectDualsense.SetEffectToOff();
			this._stateChanged = true;
		}
		this._triggerSetLeft = false;
		this._triggerSetRight = false;
		this._stateChanged = false;
	}

	// Token: 0x0600A901 RID: 43265 RVA: 0x003EFD21 File Offset: 0x003EDF21
	public void SetGamepadTriggerEffectOff(TriggerEffectManager.GamepadTrigger trigger)
	{
		if (trigger != TriggerEffectManager.GamepadTrigger.LeftTrigger)
		{
			if (trigger != TriggerEffectManager.GamepadTrigger.RightTrigger)
			{
				throw new ArgumentOutOfRangeException("trigger", trigger, null);
			}
			this._currentEffectRight = TriggerEffectManager.NoneEffect;
		}
		else
		{
			this._currentEffectLeft = TriggerEffectManager.NoneEffect;
		}
		this._stateChanged = true;
	}

	// Token: 0x0600A902 RID: 43266 RVA: 0x003EFD5F File Offset: 0x003EDF5F
	public void SetWeaponEffect(int userID, TriggerEffectManager.GamepadTrigger trigger, byte startPosition, byte endPosition, byte strength)
	{
		if (!this.Enabled)
		{
			return;
		}
		TriggerEffectDualsensePC.SetWeaponEffect(userID, trigger, startPosition, endPosition, strength);
		TriggerEffectDualsense.SetWeaponEffect(userID, trigger, startPosition, endPosition, strength);
		this._stateChanged = true;
	}

	// Token: 0x0600A903 RID: 43267 RVA: 0x003EFD89 File Offset: 0x003EDF89
	public void ResetControllerIdentification()
	{
		TriggerEffectDualsensePC.ResetControllerIdentification();
		TriggerEffectDualsense.ResetControllerIdentification();
		this._stateChanged = true;
	}

	// Token: 0x0600A904 RID: 43268 RVA: 0x003EFD9C File Offset: 0x003EDF9C
	public void SetControllerIdentification()
	{
		TriggerEffectDualsensePC.SetControllerIdentification();
		TriggerEffectDualsense.SetControllerIdentification();
		this._stateChanged = true;
	}

	// Token: 0x0600A905 RID: 43269 RVA: 0x003EFDAF File Offset: 0x003EDFAF
	public void SetTriggerEffectVibration(int userID, TriggerEffectManager.GamepadTrigger trigger, byte position, byte amplitude, byte frequency)
	{
		if (!this.Enabled)
		{
			return;
		}
		TriggerEffectDualsensePC.SetTriggerEffectVibration(userID, trigger, position, amplitude, frequency);
		TriggerEffectDualsense.SetTriggerEffectVibration(userID, trigger, position, amplitude, frequency);
		this._stateChanged = true;
	}

	// Token: 0x0600A906 RID: 43270 RVA: 0x003EFDD9 File Offset: 0x003EDFD9
	public void SetTriggerEffectVibrationMultiplePosition(int userID, TriggerEffectManager.GamepadTrigger trigger, byte[] amplitudes, byte frequency)
	{
		if (!this.Enabled)
		{
			return;
		}
		TriggerEffectDualsensePC.SetTriggerEffectVibrationMultiplePosition(userID, trigger, amplitudes, frequency);
		TriggerEffectDualsense.SetTriggerEffectVibrationMultiplePosition(userID, trigger, amplitudes, frequency);
		this._stateChanged = true;
	}

	// Token: 0x0600A907 RID: 43271 RVA: 0x003EFE00 File Offset: 0x003EE000
	public void Shutdown()
	{
		this.StopGamepadVibration(true);
		TriggerEffectManager.LibShutdown();
		TriggerEffectDualsense.ResetControllerIdentification();
		TriggerEffectDualsensePC.ResetControllerIdentification();
		for (int i = 1; i < 5; i++)
		{
			this._controllersConnected[i - 1] = false;
		}
		PlatformManager.NativePlatform.Input.OnLastInputStyleChanged -= this.OnLastInputStyleChanged;
		GamePrefs.OnGamePrefChanged -= this.OnGamePrefChanged;
		this.Enabled = false;
	}

	// Token: 0x0600A908 RID: 43272 RVA: 0x003EFE6D File Offset: 0x003EE06D
	[PublicizedFrom(EAccessModifier.Private)]
	public static void LibShutdown()
	{
		TriggerEffectDualsensePC.LibShutdown();
	}

	// Token: 0x0600A909 RID: 43273 RVA: 0x003EFE74 File Offset: 0x003EE074
	public void Dispose()
	{
		this.Shutdown();
		InputManager.OnDeviceAttached -= this.OnControllerConnected;
	}

	// Token: 0x0600A90A RID: 43274 RVA: 0x003EFE8D File Offset: 0x003EE08D
	public void PollSetting()
	{
		this.Enabled = GamePrefs.GetBool(EnumGamePrefs.OptionsControllerTriggerEffects);
	}

	// Token: 0x170013FF RID: 5119
	// (get) Token: 0x0600A90B RID: 43275 RVA: 0x003EFE9F File Offset: 0x003EE09F
	// (set) Token: 0x0600A90C RID: 43276 RVA: 0x003EFEA7 File Offset: 0x003EE0A7
	public bool inUI
	{
		get
		{
			return this._inUI;
		}
		set
		{
			if (this._inUI != value)
			{
				this._inUI = value;
				this._stateChanged = true;
			}
		}
	}

	// Token: 0x0600A90D RID: 43277 RVA: 0x003EFEC0 File Offset: 0x003EE0C0
	public void SetGamepadVibration(float strength)
	{
		this._currentControllerVibrationStrength = strength;
		this._stateChanged = true;
	}

	// Token: 0x0600A90E RID: 43278 RVA: 0x003EFED0 File Offset: 0x003EE0D0
	public void StopGamepadVibration(bool clearSources = false)
	{
		if (clearSources)
		{
			AudioGamepadRumbleSource[] array = this.vibrationAudioSources;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Clear();
			}
		}
		this._currentControllerVibrationStrength = 0f;
		this._stateChanged = true;
		this.SetDualSenseVibration(0, 0);
		InputManager.ActiveDevice.StopVibration();
	}

	// Token: 0x0600A90F RID: 43279 RVA: 0x003EFF21 File Offset: 0x003EE121
	public void SetTriggerEffect(TriggerEffectManager.ControllerTriggerEffect effect)
	{
		if (!this.Enabled)
		{
			return;
		}
		this.SetTriggerEffect(TriggerEffectManager.GamepadTrigger.LeftTrigger, effect, false);
		this.SetTriggerEffect(TriggerEffectManager.GamepadTrigger.RightTrigger, effect, false);
	}

	// Token: 0x0600A910 RID: 43280 RVA: 0x003EFF40 File Offset: 0x003EE140
	public void SetTriggerEffect(TriggerEffectManager.GamepadTrigger trigger, TriggerEffectManager.ControllerTriggerEffect effect, bool asap = false)
	{
		if (!this.Enabled)
		{
			return;
		}
		this._stateChanged = true;
		if (trigger == TriggerEffectManager.GamepadTrigger.LeftTrigger)
		{
			this._currentEffectLeft.DualsenseEffect = effect.DualsenseEffect;
			if (asap)
			{
				TriggerEffectDualsensePC.ApplyImmediate(trigger, this._currentEffectLeft);
			}
			this._triggerSetLeft = true;
			return;
		}
		if (trigger != TriggerEffectManager.GamepadTrigger.RightTrigger)
		{
			return;
		}
		this._currentEffectRight.DualsenseEffect = effect.DualsenseEffect;
		if (asap)
		{
			TriggerEffectDualsensePC.ApplyImmediate(trigger, this._currentEffectRight);
		}
		this._triggerSetRight = true;
	}

	// Token: 0x0600A911 RID: 43281 RVA: 0x003EFFB4 File Offset: 0x003EE1B4
	public static TriggerEffectManager.ControllerTriggerEffect GetTriggerEffect(ValueTuple<string, string> triggerEffectNames)
	{
		if (string.IsNullOrEmpty(triggerEffectNames.Item1) || string.IsNullOrEmpty(triggerEffectNames.Item2) || (triggerEffectNames.Item1.Contains("NoEffect") && triggerEffectNames.Item2.Contains("NoEffect")) || (triggerEffectNames.Item1.Contains("NoneEffect") && triggerEffectNames.Item2.Contains("NoneEffect")))
		{
			return TriggerEffectManager.NoneEffect;
		}
		TriggerEffectManager.ControllerTriggerEffect controllerTriggerEffect = new TriggerEffectManager.ControllerTriggerEffect
		{
			DualsenseEffect = TriggerEffectManager.NoneEffectDs,
			XboxTriggerEffect = TriggerEffectManager.NoneEffectXb
		};
		TriggerEffectManager.TriggerEffectDS triggerEffectDS;
		if (TriggerEffectManager.ControllerTriggerEffectsDS.TryGetValue(triggerEffectNames.Item1, out triggerEffectDS))
		{
			controllerTriggerEffect.DualsenseEffect = triggerEffectDS;
		}
		else
		{
			Log.Warning("Failed to find trigger effect DS: " + triggerEffectNames.Item1);
		}
		TriggerEffectManager.TriggerEffectXB triggerEffectXB;
		if (TriggerEffectManager.ControllerTriggerEffectsXb.TryGetValue(triggerEffectNames.Item2, out triggerEffectXB))
		{
			controllerTriggerEffect.XboxTriggerEffect = triggerEffectXB;
		}
		else
		{
			Log.Warning("Failed to find trigger effect XB: " + triggerEffectNames.Item2);
		}
		return controllerTriggerEffect;
	}

	// Token: 0x0600A912 RID: 43282 RVA: 0x003F00B4 File Offset: 0x003EE2B4
	public static TriggerEffectManager.ControllerTriggerEffect GetTriggerEffect(string dualsenseTrigger, string impulseTrigger)
	{
		if (string.IsNullOrEmpty(dualsenseTrigger) || string.IsNullOrEmpty(impulseTrigger) || (dualsenseTrigger.Contains("NoEffect") && impulseTrigger.Contains("NoEffect")) || (dualsenseTrigger.Contains("NoneEffect") && impulseTrigger.Contains("NoneEffect")))
		{
			return TriggerEffectManager.NoneEffect;
		}
		TriggerEffectManager.ControllerTriggerEffect controllerTriggerEffect = new TriggerEffectManager.ControllerTriggerEffect
		{
			DualsenseEffect = TriggerEffectManager.NoneEffectDs,
			XboxTriggerEffect = TriggerEffectManager.NoneEffectXb
		};
		TriggerEffectManager.TriggerEffectDS triggerEffectDS;
		if (TriggerEffectManager.ControllerTriggerEffectsDS.TryGetValue(dualsenseTrigger, out triggerEffectDS))
		{
			controllerTriggerEffect.DualsenseEffect = triggerEffectDS;
		}
		else
		{
			Log.Warning("Failed to find trigger effect DS: " + dualsenseTrigger);
		}
		TriggerEffectManager.TriggerEffectXB triggerEffectXB;
		if (TriggerEffectManager.ControllerTriggerEffectsXb.TryGetValue(impulseTrigger, out triggerEffectXB))
		{
			controllerTriggerEffect.XboxTriggerEffect = triggerEffectXB;
		}
		else
		{
			Log.Warning("Failed to find trigger effect XB: " + impulseTrigger);
		}
		return controllerTriggerEffect;
	}

	// Token: 0x0600A913 RID: 43283 RVA: 0x003F0180 File Offset: 0x003EE380
	public static ValueTuple<TriggerEffectManager.TriggerEffectDS, TriggerEffectManager.TriggerEffectXB> GetTriggerEffectAsTuple(ValueTuple<string, string> triggerEffectNames)
	{
		if (string.IsNullOrEmpty(triggerEffectNames.Item1) || string.IsNullOrEmpty(triggerEffectNames.Item2) || (triggerEffectNames.Item1.Contains("NoEffect") && triggerEffectNames.Item2.Contains("NoEffect")) || (triggerEffectNames.Item1.Contains("NoneEffect") && triggerEffectNames.Item2.Contains("NoneEffect")))
		{
			return new ValueTuple<TriggerEffectManager.TriggerEffectDS, TriggerEffectManager.TriggerEffectXB>(TriggerEffectManager.NoneEffect.DualsenseEffect, TriggerEffectManager.NoneEffect.XboxTriggerEffect);
		}
		ValueTuple<TriggerEffectManager.TriggerEffectDS, TriggerEffectManager.TriggerEffectXB> valueTuple = new ValueTuple<TriggerEffectManager.TriggerEffectDS, TriggerEffectManager.TriggerEffectXB>(TriggerEffectManager.NoneEffect.DualsenseEffect, TriggerEffectManager.NoneEffect.XboxTriggerEffect);
		TriggerEffectManager.TriggerEffectDS triggerEffectDS;
		if (TriggerEffectManager.ControllerTriggerEffectsDS.TryGetValue(triggerEffectNames.Item1, out triggerEffectDS))
		{
			valueTuple.Item1 = triggerEffectDS;
		}
		else
		{
			Log.Warning("Failed to find trigger effect DS: " + triggerEffectNames.Item1);
		}
		TriggerEffectManager.TriggerEffectXB triggerEffectXB;
		if (TriggerEffectManager.ControllerTriggerEffectsXb.TryGetValue(triggerEffectNames.Item2, out triggerEffectXB))
		{
			valueTuple.Item2 = triggerEffectXB;
		}
		else
		{
			Log.Warning("Failed to find trigger effect XB: " + triggerEffectNames.Item2);
		}
		return valueTuple;
	}

	// Token: 0x0600A914 RID: 43284 RVA: 0x003F028A File Offset: 0x003EE48A
	public static bool SettingDefaultValue()
	{
		return Application.platform == RuntimePlatform.PS5 || Application.platform == RuntimePlatform.GameCoreXboxSeries || Application.platform == RuntimePlatform.WindowsEditor;
	}

	// Token: 0x0600A915 RID: 43285 RVA: 0x003F02A8 File Offset: 0x003EE4A8
	public void SetAudioRumbleSource(AudioSource _audioSource, float _strengthMultiplier, bool _locationBased)
	{
		AudioGamepadRumbleSource audioGamepadRumbleSource = null;
		float num = float.MaxValue;
		foreach (AudioGamepadRumbleSource audioGamepadRumbleSource2 in this.vibrationAudioSources)
		{
			if (!(audioGamepadRumbleSource2.audioSrc != null))
			{
				audioGamepadRumbleSource2.SetAudioSource(_audioSource, _strengthMultiplier, _locationBased);
				return;
			}
			if (audioGamepadRumbleSource2.timeAdded < num)
			{
				audioGamepadRumbleSource = audioGamepadRumbleSource2;
				num = audioGamepadRumbleSource2.timeAdded;
			}
		}
		if (audioGamepadRumbleSource != null)
		{
			audioGamepadRumbleSource.SetAudioSource(_audioSource, _strengthMultiplier, _locationBased);
		}
	}

	// Token: 0x0600A916 RID: 43286 RVA: 0x003F0314 File Offset: 0x003EE514
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetDualSenseVibration(byte _smallMotor, byte _largeMotor)
	{
		TriggerEffectDualsense.SetDualSenseVibration(_smallMotor, _largeMotor);
		TriggerEffectDualsensePC.SetDualSenseVibration(_smallMotor, _largeMotor);
	}

	// Token: 0x0600A917 RID: 43287 RVA: 0x003F0324 File Offset: 0x003EE524
	public static void UpdateControllerVibrationStrength()
	{
		switch (GamePrefs.GetInt(EnumGamePrefs.OptionsControllerVibrationStrength))
		{
		case 0:
			TriggerEffectManager.audioRumbleStrength = 0f;
			return;
		case 1:
			TriggerEffectManager.audioRumbleStrength = 0.5f;
			return;
		case 2:
			TriggerEffectManager.audioRumbleStrength = 1f;
			return;
		case 3:
			TriggerEffectManager.audioRumbleStrength = 2f;
			return;
		default:
			return;
		}
	}

	// Token: 0x0600A918 RID: 43288 RVA: 0x003F037E File Offset: 0x003EE57E
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnLastInputStyleChanged(PlayerInputManager.InputStyle _style)
	{
		if (_style == PlayerInputManager.InputStyle.Keyboard)
		{
			this.StopGamepadVibration(false);
		}
	}

	// Token: 0x0600A919 RID: 43289 RVA: 0x003F038C File Offset: 0x003EE58C
	public static void UpdateDualSenseLightFromWeather(WeatherManager.BiomeWeather weather)
	{
		if (TriggerEffectManager.lightbarGradients == null || weather == null)
		{
			return;
		}
		float num = GameManager.Instance.World.GetWorldTime() % 24000UL;
		float num2 = SkyManager.GetDawnTime() * 1000f;
		float num3 = SkyManager.GetDuskTime() * 1000f;
		bool flag = num < num2 || num > num3;
		if (!flag && SkyManager.isAllTimeNight)
		{
			flag = true;
		}
		if (flag && SkyManager.isAllTimeDay)
		{
			flag = false;
		}
		float num6;
		if (flag)
		{
			float num4 = 24000f - num3;
			float num5 = num4 + num2;
			if (SkyManager.isAllTimeNight)
			{
				num6 = 0.5f;
			}
			else if (num >= num3 && num < 24000f)
			{
				num6 = (num - num3) / num5;
			}
			else
			{
				num6 = num4 / num5 + num / (num2 + num4);
			}
		}
		else if (SkyManager.isAllTimeDay)
		{
			num6 = 0.5f;
		}
		else
		{
			float num7 = num3 - num2;
			num6 = (num - num2) / num7;
		}
		Color color;
		if (SkyManager.BloodMoonVisiblePercent() == 1f)
		{
			float num8 = (1f + Mathf.Sin(Time.time)) / 2f;
			color = TriggerEffectManager.lightbarGradients.bloodmoonGradient.Evaluate(num8);
		}
		else if (weather.rainParam.value >= 0.5f || (weather.biomeDefinition != null && (weather.biomeDefinition.m_BiomeType == BiomeDefinition.BiomeType.Wasteland || weather.biomeDefinition.m_BiomeType == BiomeDefinition.BiomeType.burnt_forest)))
		{
			if (flag)
			{
				color = TriggerEffectManager.lightbarGradients.cloudNightGradient.Evaluate(num6);
			}
			else
			{
				color = TriggerEffectManager.lightbarGradients.cloudDayGradient.Evaluate(num6);
			}
		}
		else if (flag)
		{
			color = TriggerEffectManager.lightbarGradients.nightGradient.Evaluate(num6);
		}
		else
		{
			color = TriggerEffectManager.lightbarGradients.dayGradient.Evaluate(num6);
		}
		TriggerEffectManager.SetDualSenseLightbarColor(color);
	}

	// Token: 0x0600A91A RID: 43290 RVA: 0x003F0538 File Offset: 0x003EE738
	public static void SetDualSenseLightbarColor(Color color)
	{
		for (int i = 1; i < 5; i++)
		{
			TriggerEffectDualsense.SetLightbar(i, (byte)(color.r * 255f), (byte)(color.g * 255f), (byte)(color.b * 255f));
			TriggerEffectDualsensePC.SetLightbar(i, (byte)(color.r * 255f), (byte)(color.g * 255f), (byte)(color.b * 255f));
		}
	}

	// Token: 0x0600A91B RID: 43291 RVA: 0x003F05AB File Offset: 0x003EE7AB
	public static void SetMainMenuLightbarColor()
	{
		TriggerEffectManager.SetDualSenseLightbarColor(TriggerEffectManager.lightbarGradients.mainMenuColor);
	}

	// Token: 0x04007D49 RID: 32073
	public static readonly Dictionary<string, TriggerEffectManager.TriggerEffectDS> ControllerTriggerEffectsDS = new Dictionary<string, TriggerEffectManager.TriggerEffectDS>();

	// Token: 0x04007D4A RID: 32074
	public static readonly Dictionary<string, TriggerEffectManager.TriggerEffectXB> ControllerTriggerEffectsXb = new Dictionary<string, TriggerEffectManager.TriggerEffectXB>();

	// Token: 0x04007D4B RID: 32075
	[PublicizedFrom(EAccessModifier.Internal)]
	public static readonly TriggerEffectManager.TriggerEffectDS NoneEffectDs = new TriggerEffectManager.TriggerEffectDS
	{
		Effect = TriggerEffectManager.EffectDualsense.Off,
		AmplitudeEndStrength = 0,
		Frequency = 0,
		Position = 0,
		EndPosition = 0,
		Strength = 0,
		Strengths = Array.Empty<byte>()
	};

	// Token: 0x04007D4C RID: 32076
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly TriggerEffectManager.TriggerEffectXB NoneEffectXb = new TriggerEffectManager.TriggerEffectXB
	{
		Effect = TriggerEffectManager.EffectXbox.Off,
		Strength = 0f
	};

	// Token: 0x04007D4D RID: 32077
	public static readonly TriggerEffectManager.ControllerTriggerEffect NoneEffect = new TriggerEffectManager.ControllerTriggerEffect
	{
		DualsenseEffect = TriggerEffectManager.NoneEffectDs,
		XboxTriggerEffect = TriggerEffectManager.NoneEffectXb
	};

	// Token: 0x04007D4E RID: 32078
	[PublicizedFrom(EAccessModifier.Private)]
	public bool[] _controllersConnected = new bool[4];

	// Token: 0x04007D4F RID: 32079
	[PublicizedFrom(EAccessModifier.Private)]
	public float _currentControllerVibrationStrength;

	// Token: 0x04007D50 RID: 32080
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _enabled;

	// Token: 0x04007D51 RID: 32081
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _triggerSetLeft;

	// Token: 0x04007D52 RID: 32082
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _triggerSetRight;

	// Token: 0x04007D53 RID: 32083
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _stateChanged;

	// Token: 0x04007D54 RID: 32084
	[PublicizedFrom(EAccessModifier.Private)]
	public TriggerEffectManager.ControllerTriggerEffect _currentEffectLeft;

	// Token: 0x04007D55 RID: 32085
	[PublicizedFrom(EAccessModifier.Private)]
	public TriggerEffectManager.ControllerTriggerEffect _currentEffectRight;

	// Token: 0x04007D56 RID: 32086
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cAudioRumbleStrengthSubtle = 0.5f;

	// Token: 0x04007D57 RID: 32087
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cAudioRumbleStrengthStandard = 1f;

	// Token: 0x04007D58 RID: 32088
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cAudioRumbleStrengthStrong = 2f;

	// Token: 0x04007D59 RID: 32089
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cDualSenseRumbleStrengthMultiplier = 0.25f;

	// Token: 0x04007D5A RID: 32090
	[PublicizedFrom(EAccessModifier.Private)]
	public static float audioRumbleStrength = 1f;

	// Token: 0x04007D5B RID: 32091
	public AudioGamepadRumbleSource[] vibrationAudioSources = new AudioGamepadRumbleSource[5];

	// Token: 0x04007D5C RID: 32092
	[PublicizedFrom(EAccessModifier.Protected)]
	public static LightbarGradients lightbarGradients;

	// Token: 0x04007D5D RID: 32093
	[PublicizedFrom(EAccessModifier.Private)]
	public float leftAudioStrength;

	// Token: 0x04007D5E RID: 32094
	[PublicizedFrom(EAccessModifier.Private)]
	public float rightAudioStrength;

	// Token: 0x04007D5F RID: 32095
	[PublicizedFrom(EAccessModifier.Private)]
	public float targetLeftAudioStrength;

	// Token: 0x04007D60 RID: 32096
	[PublicizedFrom(EAccessModifier.Private)]
	public float targetRightAudioStrength;

	// Token: 0x04007D61 RID: 32097
	[PublicizedFrom(EAccessModifier.Private)]
	public bool _inUI;

	// Token: 0x02001515 RID: 5397
	public enum GamepadTrigger
	{
		// Token: 0x04007D63 RID: 32099
		LeftTrigger,
		// Token: 0x04007D64 RID: 32100
		RightTrigger
	}

	// Token: 0x02001516 RID: 5398
	public enum EffectDualsense
	{
		// Token: 0x04007D66 RID: 32102
		Off,
		// Token: 0x04007D67 RID: 32103
		WeaponSingle,
		// Token: 0x04007D68 RID: 32104
		WeaponMultipoint,
		// Token: 0x04007D69 RID: 32105
		FeedbackSingle,
		// Token: 0x04007D6A RID: 32106
		VibrationSingle,
		// Token: 0x04007D6B RID: 32107
		FeedbackSlope,
		// Token: 0x04007D6C RID: 32108
		VibrationSlope,
		// Token: 0x04007D6D RID: 32109
		FeedbackMultipoint,
		// Token: 0x04007D6E RID: 32110
		VibrationMultipoint
	}

	// Token: 0x02001517 RID: 5399
	public struct TriggerEffectDS
	{
		// Token: 0x04007D6F RID: 32111
		public TriggerEffectManager.EffectDualsense Effect;

		// Token: 0x04007D70 RID: 32112
		public byte Position;

		// Token: 0x04007D71 RID: 32113
		public byte EndPosition;

		// Token: 0x04007D72 RID: 32114
		public byte Frequency;

		// Token: 0x04007D73 RID: 32115
		public byte AmplitudeEndStrength;

		// Token: 0x04007D74 RID: 32116
		public byte Strength;

		// Token: 0x04007D75 RID: 32117
		public byte[] Strengths;
	}

	// Token: 0x02001518 RID: 5400
	public enum EffectXbox
	{
		// Token: 0x04007D77 RID: 32119
		Off,
		// Token: 0x04007D78 RID: 32120
		FeedbackSingle,
		// Token: 0x04007D79 RID: 32121
		VibrationSingle,
		// Token: 0x04007D7A RID: 32122
		FeedbackSlope,
		// Token: 0x04007D7B RID: 32123
		VibrationSlope
	}

	// Token: 0x02001519 RID: 5401
	public struct TriggerEffectXB
	{
		// Token: 0x04007D7C RID: 32124
		public TriggerEffectManager.EffectXbox Effect;

		// Token: 0x04007D7D RID: 32125
		public float Strength;

		// Token: 0x04007D7E RID: 32126
		[FormerlySerializedAs("endStrength")]
		[FormerlySerializedAs("Amplitude")]
		public float EndStrength;

		// Token: 0x04007D7F RID: 32127
		public float StartPosition;

		// Token: 0x04007D80 RID: 32128
		public float EndPosition;
	}

	// Token: 0x0200151A RID: 5402
	public struct ControllerTriggerEffect
	{
		// Token: 0x04007D81 RID: 32129
		public TriggerEffectManager.TriggerEffectDS DualsenseEffect;

		// Token: 0x04007D82 RID: 32130
		public TriggerEffectManager.TriggerEffectXB XboxTriggerEffect;
	}
}
