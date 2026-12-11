using System;
using System.Collections.Generic;
using System.Reflection;
using Platform;

// Token: 0x020011F7 RID: 4599
public abstract class GameMode
{
	// Token: 0x060092CA RID: 37578
	public abstract GameMode.ModeGamePref[] GetSupportedGamePrefsInfo();

	// Token: 0x060092CB RID: 37579 RVA: 0x003773E8 File Offset: 0x003755E8
	public Dictionary<EnumGamePrefs, GameMode.ModeGamePref> GetGamePrefs()
	{
		if (this.gamePrefs == null)
		{
			this.gamePrefs = new EnumDictionary<EnumGamePrefs, GameMode.ModeGamePref>();
			GameMode.ModeGamePref[] supportedGamePrefsInfo = this.GetSupportedGamePrefsInfo();
			int length = supportedGamePrefsInfo.GetLength(0);
			for (int i = 0; i < length; i++)
			{
				EnumGamePrefs gamePref = supportedGamePrefsInfo[i].GamePref;
				GamePrefs.EnumType valueType = supportedGamePrefsInfo[i].ValueType;
				object defaultValue = supportedGamePrefsInfo[i].DefaultValue;
				this.gamePrefs.Add(gamePref, new GameMode.ModeGamePref(gamePref, valueType, defaultValue, null));
			}
		}
		return this.gamePrefs;
	}

	// Token: 0x060092CC RID: 37580
	public abstract void ResetGamePrefs();

	// Token: 0x060092CD RID: 37581
	public abstract string GetDescription();

	// Token: 0x060092CE RID: 37582
	public abstract int GetID();

	// Token: 0x060092CF RID: 37583
	public abstract void Init();

	// Token: 0x060092D0 RID: 37584
	public abstract string GetName();

	// Token: 0x060092D1 RID: 37585 RVA: 0x00377469 File Offset: 0x00375669
	public string GetTypeName()
	{
		if (this.cachedTypeName == null)
		{
			this.cachedTypeName = base.GetType().Name;
		}
		return this.cachedTypeName;
	}

	// Token: 0x060092D2 RID: 37586
	public abstract int GetRoundCount();

	// Token: 0x060092D3 RID: 37587
	public abstract void StartRound(int _idx);

	// Token: 0x060092D4 RID: 37588
	public abstract void EndRound(int _idx);

	// Token: 0x060092D5 RID: 37589 RVA: 0x0004E578 File Offset: 0x0004C778
	public virtual string GetAdditionalGameInfo(World _world)
	{
		return string.Empty;
	}

	// Token: 0x060092D6 RID: 37590 RVA: 0x0037748C File Offset: 0x0037568C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void InitGameModeDict()
	{
		if (GameMode.gameModes == null)
		{
			GameMode.gameModes = new Dictionary<int, GameMode>();
			Type typeFromHandle = typeof(GameMode);
			foreach (Type type in Assembly.GetCallingAssembly().GetTypes())
			{
				if (!type.IsAbstract && typeFromHandle.IsAssignableFrom(type))
				{
					GameMode gameMode = Activator.CreateInstance(type) as GameMode;
					GameMode.gameModes.Add(gameMode.GetID(), gameMode);
				}
			}
		}
	}

	// Token: 0x060092D7 RID: 37591 RVA: 0x00377503 File Offset: 0x00375703
	public static GameMode GetGameModeForId(int _id)
	{
		GameMode.InitGameModeDict();
		if (GameMode.gameModes.ContainsKey(_id))
		{
			return GameMode.gameModes[_id];
		}
		return null;
	}

	// Token: 0x060092D8 RID: 37592 RVA: 0x00377524 File Offset: 0x00375724
	public static GameMode GetGameModeForName(string _name)
	{
		GameMode.InitGameModeDict();
		foreach (KeyValuePair<int, GameMode> keyValuePair in GameMode.gameModes)
		{
			if (keyValuePair.Value.GetTypeName().EqualsCaseInsensitive(_name))
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x060092D9 RID: 37593 RVA: 0x00377598 File Offset: 0x00375798
	public override string ToString()
	{
		if (this.localizedName == null)
		{
			this.localizedName = Localization.Get(this.GetName(), false, null);
		}
		return this.localizedName;
	}

	// Token: 0x060092DA RID: 37594 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public GameMode()
	{
	}

	// Token: 0x04006C87 RID: 27783
	public static GameMode[] AvailGameModes = new GameMode[]
	{
		new GameModeSurvival()
	};

	// Token: 0x04006C88 RID: 27784
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<EnumGamePrefs, GameMode.ModeGamePref> gamePrefs;

	// Token: 0x04006C89 RID: 27785
	[PublicizedFrom(EAccessModifier.Private)]
	public string cachedTypeName;

	// Token: 0x04006C8A RID: 27786
	[PublicizedFrom(EAccessModifier.Private)]
	public string localizedName;

	// Token: 0x04006C8B RID: 27787
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<int, GameMode> gameModes;

	// Token: 0x020011F8 RID: 4600
	public struct ModeGamePref
	{
		// Token: 0x060092DC RID: 37596 RVA: 0x003775D0 File Offset: 0x003757D0
		public ModeGamePref(EnumGamePrefs _gamePref, GamePrefs.EnumType _valueType, object _defaultValue, Dictionary<DeviceFlag, object> _deviceDefaults = null)
		{
			this.GamePref = _gamePref;
			this.ValueType = _valueType;
			if (_deviceDefaults != null && _deviceDefaults.ContainsKey(DeviceFlag.StandaloneWindows))
			{
				this.DefaultValue = _deviceDefaults[DeviceFlag.StandaloneWindows];
				return;
			}
			this.DefaultValue = _defaultValue;
		}

		// Token: 0x04006C8C RID: 27788
		public EnumGamePrefs GamePref;

		// Token: 0x04006C8D RID: 27789
		public GamePrefs.EnumType ValueType;

		// Token: 0x04006C8E RID: 27790
		public object DefaultValue;
	}
}
