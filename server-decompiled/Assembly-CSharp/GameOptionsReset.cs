using System;
using System.Collections.Generic;

// Token: 0x02001208 RID: 4616
public static class GameOptionsReset
{
	// Token: 0x06009371 RID: 37745 RVA: 0x0037B374 File Offset: 0x00379574
	public static void Init()
	{
		GameOptionsReset.Audio = new GameOptionsReset.AudioGroup();
		GameOptionsReset.Graphics = new GameOptionsReset.GraphicsGroup();
		GameOptionsReset.Controls = new GameOptionsReset.ControlsGroup();
		GameOptionsReset.Controller = new GameOptionsReset.ControllerGroup();
		GameOptionsReset.Bindings = new GameOptionsReset.BindingsGroup();
		GameOptionsReset.groups = new List<GameOptionsReset.IGroup>
		{
			GameOptionsReset.Audio,
			GameOptionsReset.Graphics,
			GameOptionsReset.Controls,
			GameOptionsReset.Controller,
			GameOptionsReset.Bindings
		};
	}

	// Token: 0x06009372 RID: 37746 RVA: 0x0037B3F4 File Offset: 0x003795F4
	public static string GetGroupId(EnumGamePrefs enumGamePref)
	{
		return GameOptionsReset.GetGroupId(enumGamePref.ToStringCached<EnumGamePrefs>());
	}

	// Token: 0x06009373 RID: 37747 RVA: 0x0037B404 File Offset: 0x00379604
	public static string GetGroupId(string prefName)
	{
		foreach (GameOptionsReset.IGroup group in GameOptionsReset.groups)
		{
			if (group.HasPref(prefName))
			{
				return group.VersionId;
			}
		}
		return GameOptionsReset.defaultGroupId;
	}

	// Token: 0x06009374 RID: 37748 RVA: 0x0037B468 File Offset: 0x00379668
	[PublicizedFrom(EAccessModifier.Private)]
	public static PrefType EnumTypeToPrefType(GamePrefs.EnumType enumType)
	{
		switch (enumType)
		{
		case GamePrefs.EnumType.Int:
			return PrefType.Int;
		case GamePrefs.EnumType.Float:
			return PrefType.Float;
		case GamePrefs.EnumType.String:
			return PrefType.String;
		case GamePrefs.EnumType.Bool:
			return PrefType.Int;
		case GamePrefs.EnumType.Binary:
			return PrefType.String;
		default:
			throw new Exception(string.Format("Unmapped {0} for {1}: {2}", "PrefType", "EnumType", enumType));
		}
	}

	// Token: 0x06009375 RID: 37749 RVA: 0x0037B4BC File Offset: 0x003796BC
	public static bool TryGetPrefType(EnumGamePrefs enumGamePref, out PrefType prefType)
	{
		GamePrefs.EnumType? prefType2 = GamePrefs.GetPrefType(enumGamePref);
		if (prefType2 == null)
		{
			Log.Error(string.Format("Unknown enum type for {0}", enumGamePref));
			prefType = PrefType.Float;
			return false;
		}
		prefType = GameOptionsReset.EnumTypeToPrefType(prefType2.Value);
		return true;
	}

	// Token: 0x06009376 RID: 37750 RVA: 0x0037B502 File Offset: 0x00379702
	public static bool NeedsResetGame()
	{
		return 13 != GamePrefs.GetInt(EnumGamePrefs.LastGameResetRevision);
	}

	// Token: 0x06009377 RID: 37751 RVA: 0x0037B514 File Offset: 0x00379714
	public static void ResetGame(PrefVersionStore versionedPrefs)
	{
		GamePrefs.PropertyDecl[] propertyList = GamePrefs.GetPropertyList();
		for (int i = 0; i < propertyList.Length; i++)
		{
			GameOptionsReset.ResetPref(propertyList[i].name, versionedPrefs);
		}
		GameOptionsReset.Graphics.Reset(versionedPrefs);
		GameOptionsReset.Controls.Reset(versionedPrefs);
		GameOptionsReset.Bindings.Reset(versionedPrefs);
		GamePrefs.Set(EnumGamePrefs.LastGameResetRevision, 13);
	}

	// Token: 0x06009378 RID: 37752 RVA: 0x0037B574 File Offset: 0x00379774
	[PublicizedFrom(EAccessModifier.Private)]
	public static void ResetPref(EnumGamePrefs enumGamePref, PrefVersionStore versionedPrefs)
	{
		object @default;
		if (versionedPrefs == null || !versionedPrefs.TryGetGamePref(enumGamePref, out @default))
		{
			@default = GamePrefs.GetDefault(enumGamePref);
		}
		GamePrefs.SetObject(enumGamePref, @default);
	}

	// Token: 0x04006CBC RID: 27836
	public static GameOptionsReset.AudioGroup Audio;

	// Token: 0x04006CBD RID: 27837
	public static GameOptionsReset.GraphicsGroup Graphics;

	// Token: 0x04006CBE RID: 27838
	public static GameOptionsReset.ControlsGroup Controls;

	// Token: 0x04006CBF RID: 27839
	public static GameOptionsReset.ControllerGroup Controller;

	// Token: 0x04006CC0 RID: 27840
	public static GameOptionsReset.BindingsGroup Bindings;

	// Token: 0x04006CC1 RID: 27841
	public static List<GameOptionsReset.IGroup> groups;

	// Token: 0x04006CC2 RID: 27842
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string defaultGroupId = string.Format("DefaultGroup_{0}", 13);

	// Token: 0x02001209 RID: 4617
	public interface IGroup
	{
		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x0600937A RID: 37754
		string VersionId { get; }

		// Token: 0x0600937B RID: 37755
		bool HasPref(string prefName);

		// Token: 0x0600937C RID: 37756
		bool NeedsReset();

		// Token: 0x0600937D RID: 37757
		void Reset(PrefVersionStore versionedPrefs);
	}

	// Token: 0x0200120A RID: 4618
	public abstract class EnumGamePrefGroup : GameOptionsReset.IGroup
	{
		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x0600937E RID: 37758
		public abstract string VersionId { get; }

		// Token: 0x0600937F RID: 37759 RVA: 0x0037B5B8 File Offset: 0x003797B8
		[PublicizedFrom(EAccessModifier.Protected)]
		public EnumGamePrefGroup(params EnumGamePrefs[] enumGamePrefs)
		{
			foreach (EnumGamePrefs enumGamePrefs2 in enumGamePrefs)
			{
				this.AddEnumGamePref(enumGamePrefs2);
			}
		}

		// Token: 0x06009380 RID: 37760 RVA: 0x0037B5FC File Offset: 0x003797FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public void AddEnumGamePref(EnumGamePrefs enumGamePref)
		{
			if (!this.EnumPrefs.Add(enumGamePref))
			{
				return;
			}
			this.PrefNames.Add(enumGamePref.ToStringCached<EnumGamePrefs>());
		}

		// Token: 0x06009381 RID: 37761 RVA: 0x0037B61F File Offset: 0x0037981F
		public virtual bool HasPref(string prefName)
		{
			return this.PrefNames.Contains(prefName);
		}

		// Token: 0x06009382 RID: 37762 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool NeedsReset()
		{
			return false;
		}

		// Token: 0x06009383 RID: 37763 RVA: 0x0037B630 File Offset: 0x00379830
		public virtual void Reset(PrefVersionStore versionedPrefs)
		{
			foreach (EnumGamePrefs enumGamePrefs in this.EnumPrefs)
			{
				GameOptionsReset.ResetPref(enumGamePrefs, versionedPrefs);
			}
		}

		// Token: 0x04006CC3 RID: 27843
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly HashSet<EnumGamePrefs> EnumPrefs = new HashSet<EnumGamePrefs>();

		// Token: 0x04006CC4 RID: 27844
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly HashSet<string> PrefNames = new HashSet<string>();
	}

	// Token: 0x0200120B RID: 4619
	public class AudioGroup : GameOptionsReset.EnumGamePrefGroup
	{
		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x06009384 RID: 37764 RVA: 0x0037B684 File Offset: 0x00379884
		public override string VersionId
		{
			get
			{
				return string.Format("Audio_{0}_0", 13);
			}
		}

		// Token: 0x06009385 RID: 37765 RVA: 0x0037B697 File Offset: 0x00379897
		public AudioGroup()
			: base(new EnumGamePrefs[]
			{
				EnumGamePrefs.OptionsAmbientVolumeLevel,
				EnumGamePrefs.OptionsMusicVolumeLevel,
				EnumGamePrefs.OptionsMenuMusicVolumeLevel,
				EnumGamePrefs.OptionsDynamicMusicEnabled,
				EnumGamePrefs.OptionsDynamicMusicDailyTime,
				EnumGamePrefs.OptionsMicVolumeLevel,
				EnumGamePrefs.OptionsVoiceVolumeLevel,
				EnumGamePrefs.OptionsOverallAudioVolumeLevel,
				EnumGamePrefs.OptionsVoiceChatEnabled,
				EnumGamePrefs.OptionsAudioOcclusion,
				EnumGamePrefs.OptionsSubtitlesEnabled
			})
		{
		}

		// Token: 0x06009386 RID: 37766 RVA: 0x0037B6B1 File Offset: 0x003798B1
		public override void Reset(PrefVersionStore versionedPrefs)
		{
			Log.Out("Resetting game options AudioGroup");
			base.Reset(versionedPrefs);
		}
	}

	// Token: 0x0200120C RID: 4620
	public class GraphicsGroup : GameOptionsReset.EnumGamePrefGroup
	{
		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x06009387 RID: 37767 RVA: 0x0037B6C4 File Offset: 0x003798C4
		public override string VersionId
		{
			get
			{
				return string.Format("Graphics_{0}_{1}", 13, 4);
			}
		}

		// Token: 0x06009388 RID: 37768 RVA: 0x0037B6E0 File Offset: 0x003798E0
		public GraphicsGroup()
			: base(new EnumGamePrefs[]
			{
				EnumGamePrefs.OptionsGfxResolution,
				EnumGamePrefs.OptionsGfxVsync,
				EnumGamePrefs.OptionsGfxDynamicMode,
				EnumGamePrefs.OptionsGfxUpscalerMode,
				EnumGamePrefs.OptionsGfxFSRPreset,
				EnumGamePrefs.OptionsGfxDynamicScale,
				EnumGamePrefs.OptionsGfxBrightness,
				EnumGamePrefs.OptionsGfxSignQuality,
				EnumGamePrefs.DynamicMeshEnabled,
				EnumGamePrefs.DynamicMeshDistance,
				EnumGamePrefs.NoGraphicsMode
			})
		{
			base.AddEnumGamePref(EnumGamePrefs.OptionsGfxQualityPreset);
			foreach (EnumGamePrefs enumGamePrefs in GameOptionsManager.QualityPresets.Keys)
			{
				base.AddEnumGamePref(enumGamePrefs);
			}
		}

		// Token: 0x06009389 RID: 37769 RVA: 0x0037B75C File Offset: 0x0037995C
		public override bool NeedsReset()
		{
			return 4 != GamePrefs.GetInt(EnumGamePrefs.OptionsGfxResetRevision);
		}

		// Token: 0x0600938A RID: 37770 RVA: 0x0037B76C File Offset: 0x0037996C
		public override void Reset(PrefVersionStore versionedPrefs)
		{
			Log.Out("Resetting game options GraphicsGroup");
			base.Reset(versionedPrefs);
			GameOptionsPlatforms.GfxPreset gfxPreset = GameOptionsPlatforms.CalcDefaultGfxPreset();
			GamePrefs.Set(EnumGamePrefs.OptionsGfxQualityPreset, (int)gfxPreset);
			GameOptionsManager.SetGraphicsQuality();
			GamePrefs.Set(EnumGamePrefs.OptionsGfxResetRevision, 4);
		}
	}

	// Token: 0x0200120D RID: 4621
	public class ControlsGroup : GameOptionsReset.EnumGamePrefGroup
	{
		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x0600938B RID: 37771 RVA: 0x0037B7A8 File Offset: 0x003799A8
		public override string VersionId
		{
			get
			{
				return string.Format("Controls_{0}_{1}", 13, 7);
			}
		}

		// Token: 0x0600938C RID: 37772 RVA: 0x0037B7C1 File Offset: 0x003799C1
		public ControlsGroup()
			: base(new EnumGamePrefs[]
			{
				EnumGamePrefs.OptionsLookSensitivity,
				EnumGamePrefs.OptionsZoomSensitivity,
				EnumGamePrefs.OptionsZoomAccel,
				EnumGamePrefs.OptionsInvertMouse,
				EnumGamePrefs.OptionsVehicleLookSensitivity,
				EnumGamePrefs.OptionsControlsSprintLock
			})
		{
		}

		// Token: 0x0600938D RID: 37773 RVA: 0x0037B7DA File Offset: 0x003799DA
		public override bool NeedsReset()
		{
			return 7 != GamePrefs.GetInt(EnumGamePrefs.OptionsControlsResetRevision);
		}

		// Token: 0x0600938E RID: 37774 RVA: 0x0037B7EC File Offset: 0x003799EC
		public override void Reset(PrefVersionStore versionedPrefs)
		{
			Log.Out("Resetting game options ControlsGroup");
			base.Reset(versionedPrefs);
			GamePrefs.Set(EnumGamePrefs.OptionsControlsResetRevision, 7);
		}
	}

	// Token: 0x0200120E RID: 4622
	public class ControllerGroup : GameOptionsReset.EnumGamePrefGroup
	{
		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x0600938F RID: 37775 RVA: 0x0037B80A File Offset: 0x00379A0A
		public override string VersionId
		{
			get
			{
				return string.Format("Controller_{0}_0", 13);
			}
		}

		// Token: 0x06009390 RID: 37776 RVA: 0x0037B81D File Offset: 0x00379A1D
		public ControllerGroup()
			: base(new EnumGamePrefs[]
			{
				EnumGamePrefs.OptionsAllowController,
				EnumGamePrefs.OptionsControllerVibration,
				EnumGamePrefs.OptionsInterfaceSensitivity,
				EnumGamePrefs.OptionsControllerSensitivityX,
				EnumGamePrefs.OptionsControllerSensitivityY,
				EnumGamePrefs.OptionsControllerLookInvert,
				EnumGamePrefs.OptionsControllerJoystickLayout,
				EnumGamePrefs.OptionsControllerLookAcceleration,
				EnumGamePrefs.OptionsControllerZoomSensitivity,
				EnumGamePrefs.OptionsControllerLookAxisDeadzone,
				EnumGamePrefs.OptionsControllerMoveAxisDeadzone,
				EnumGamePrefs.OptionsControllerCursorSnap,
				EnumGamePrefs.OptionsControllerCursorHoverSensitivity,
				EnumGamePrefs.OptionsControllerVehicleSensitivity,
				EnumGamePrefs.OptionsControllerAimAssists,
				EnumGamePrefs.OptionsControllerWeaponAiming,
				EnumGamePrefs.OptionsControlsSprintLock,
				EnumGamePrefs.OptionsControllerTriggerEffects,
				EnumGamePrefs.OptionsControllerIconStyle
			})
		{
		}

		// Token: 0x06009391 RID: 37777 RVA: 0x0037B837 File Offset: 0x00379A37
		public override void Reset(PrefVersionStore versionedPrefs)
		{
			Log.Out("Resetting game options ControllerGroup");
			base.Reset(versionedPrefs);
		}
	}

	// Token: 0x0200120F RID: 4623
	public class BindingsGroup : GameOptionsReset.IGroup
	{
		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06009392 RID: 37778 RVA: 0x0037B84A File Offset: 0x00379A4A
		public string VersionId
		{
			get
			{
				return string.Format("Bindings_{0}_{1}", 13, 1);
			}
		}

		// Token: 0x06009393 RID: 37779 RVA: 0x0037B864 File Offset: 0x00379A64
		public bool HasPref(string prefName)
		{
			if (prefName.Equals("Controls"))
			{
				return true;
			}
			if (prefName.Equals("ActionSetsSaved"))
			{
				return true;
			}
			if (!prefName.StartsWith("ActionSet_"))
			{
				return false;
			}
			foreach (ValueTuple<PlayerActionsBase, string> valueTuple in GameOptionsControls.ActionSetPrefs)
			{
				string item = valueTuple.Item2;
				if (prefName.Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06009394 RID: 37780 RVA: 0x0037B8EC File Offset: 0x00379AEC
		public bool NeedsReset()
		{
			return 1 != GamePrefs.GetInt(EnumGamePrefs.OptionsBindingsResetRevision);
		}

		// Token: 0x06009395 RID: 37781 RVA: 0x0037B900 File Offset: 0x00379B00
		public void Reset(PrefVersionStore versionedPrefs)
		{
			Log.Out("Resetting game options BindingsGroup");
			foreach (ValueTuple<PlayerActionsBase, string> valueTuple in GameOptionsControls.ActionSetPrefs)
			{
				PlayerActionsBase item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				string text;
				if (versionedPrefs != null && versionedPrefs.TryGetString(item2, out text) && !string.IsNullOrEmpty(text))
				{
					item.Load(text);
				}
				else
				{
					item.Reset();
				}
			}
			GameOptionsControls.Save();
			GamePrefs.Set(EnumGamePrefs.OptionsBindingsResetRevision, 1);
		}
	}
}
