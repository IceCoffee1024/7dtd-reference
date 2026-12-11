using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000A16 RID: 2582
public class PrefVersionStore
{
	// Token: 0x06004C9A RID: 19610 RVA: 0x001DB885 File Offset: 0x001D9A85
	public PrefVersionStore(string saveDir)
	{
		this.saveDir = saveDir;
	}

	// Token: 0x06004C9B RID: 19611 RVA: 0x001DB8B8 File Offset: 0x001D9AB8
	public void AddPref(string id, string prefName, PrefType type)
	{
		if (this.prefNameToFile.ContainsKey(prefName))
		{
			throw new ArgumentException(prefName + " already exists in another group");
		}
		ISaveDataPrefs saveDataPrefs;
		if (!this.idToFile.TryGetValue(id, out saveDataPrefs))
		{
			saveDataPrefs = new SaveDataPrefsFile(Path.Combine(this.saveDir, id) + ".cfg");
			this.idToFile.Add(id, saveDataPrefs);
		}
		List<ValueTuple<string, PrefType>> list;
		if (!this.prefs.TryGetValue(id, out list))
		{
			list = new List<ValueTuple<string, PrefType>>();
			this.prefs.Add(id, list);
		}
		list.Add(new ValueTuple<string, PrefType>(prefName, type));
		this.prefNameToFile[prefName] = saveDataPrefs;
	}

	// Token: 0x06004C9C RID: 19612 RVA: 0x001DB95C File Offset: 0x001D9B5C
	public void Save()
	{
		foreach (KeyValuePair<string, List<ValueTuple<string, PrefType>>> keyValuePair in this.prefs)
		{
			string text;
			List<ValueTuple<string, PrefType>> list;
			keyValuePair.Deconstruct(out text, out list);
			string text2 = text;
			List<ValueTuple<string, PrefType>> list2 = list;
			ISaveDataPrefs saveDataPrefs;
			if (!this.idToFile.TryGetValue(text2, out saveDataPrefs))
			{
				Log.Error("Expected to have pref file for " + text2);
			}
			else
			{
				foreach (ValueTuple<string, PrefType> valueTuple in list2)
				{
					switch (valueTuple.Item2)
					{
					case PrefType.Float:
						saveDataPrefs.SetFloat(valueTuple.Item1, SdPlayerPrefs.GetFloat(valueTuple.Item1));
						break;
					case PrefType.Int:
						saveDataPrefs.SetInt(valueTuple.Item1, SdPlayerPrefs.GetInt(valueTuple.Item1));
						break;
					case PrefType.String:
						saveDataPrefs.SetString(valueTuple.Item1, SdPlayerPrefs.GetString(valueTuple.Item1));
						break;
					}
				}
				saveDataPrefs.Save();
			}
		}
	}

	// Token: 0x06004C9D RID: 19613 RVA: 0x001DBA98 File Offset: 0x001D9C98
	public void Apply()
	{
		foreach (KeyValuePair<string, List<ValueTuple<string, PrefType>>> keyValuePair in this.prefs)
		{
			string text;
			List<ValueTuple<string, PrefType>> list;
			keyValuePair.Deconstruct(out text, out list);
			string text2 = text;
			List<ValueTuple<string, PrefType>> list2 = list;
			ISaveDataPrefs saveDataPrefs;
			if (!this.idToFile.TryGetValue(text2, out saveDataPrefs))
			{
				Log.Error("Expected to have pref file for " + text2);
			}
			else
			{
				foreach (ValueTuple<string, PrefType> valueTuple in list2)
				{
					if (saveDataPrefs.HasKey(valueTuple.Item1))
					{
						switch (valueTuple.Item2)
						{
						case PrefType.Float:
							SdPlayerPrefs.SetFloat(valueTuple.Item1, saveDataPrefs.GetFloat(valueTuple.Item1));
							break;
						case PrefType.Int:
							SdPlayerPrefs.SetInt(valueTuple.Item1, saveDataPrefs.GetInt(valueTuple.Item1));
							break;
						case PrefType.String:
							SdPlayerPrefs.SetString(valueTuple.Item1, saveDataPrefs.GetString(valueTuple.Item1));
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x06004C9E RID: 19614 RVA: 0x001DBBF8 File Offset: 0x001D9DF8
	public bool HasKey(string key)
	{
		return this.prefNameToFile.ContainsKey(key);
	}

	// Token: 0x06004C9F RID: 19615 RVA: 0x001DBC08 File Offset: 0x001D9E08
	public bool TryGetFloat(string key, out float value)
	{
		ISaveDataPrefs saveDataPrefs;
		if (this.prefNameToFile.TryGetValue(key, out saveDataPrefs) && saveDataPrefs.HasKey(key))
		{
			value = saveDataPrefs.GetFloat(key);
			return true;
		}
		value = 0f;
		return false;
	}

	// Token: 0x06004CA0 RID: 19616 RVA: 0x001DBC44 File Offset: 0x001D9E44
	public bool TryGetInt(string key, out int value)
	{
		ISaveDataPrefs saveDataPrefs;
		if (this.prefNameToFile.TryGetValue(key, out saveDataPrefs) && saveDataPrefs.HasKey(key))
		{
			value = saveDataPrefs.GetInt(key);
			return true;
		}
		value = 0;
		return false;
	}

	// Token: 0x06004CA1 RID: 19617 RVA: 0x001DBC7C File Offset: 0x001D9E7C
	public bool TryGetString(string key, out string value)
	{
		ISaveDataPrefs saveDataPrefs;
		if (this.prefNameToFile.TryGetValue(key, out saveDataPrefs) && saveDataPrefs.HasKey(key))
		{
			value = saveDataPrefs.GetString(key);
			return true;
		}
		value = null;
		return false;
	}

	// Token: 0x06004CA2 RID: 19618 RVA: 0x001DBCB4 File Offset: 0x001D9EB4
	public bool TryGetGamePref(EnumGamePrefs enumGamePref, out object value)
	{
		GamePrefs.EnumType? prefType = GamePrefs.GetPrefType(enumGamePref);
		if (prefType == null)
		{
			Log.Error(string.Format("Unknown enum type for {0}", enumGamePref));
			value = null;
			return false;
		}
		string text = enumGamePref.ToStringCached<EnumGamePrefs>();
		switch (prefType.Value)
		{
		case GamePrefs.EnumType.Int:
		{
			int num;
			if (this.TryGetInt(text, out num))
			{
				value = num;
				return true;
			}
			break;
		}
		case GamePrefs.EnumType.Float:
		{
			float num2;
			if (this.TryGetFloat(text, out num2))
			{
				value = num2;
				return true;
			}
			break;
		}
		case GamePrefs.EnumType.String:
		{
			string text2;
			if (this.TryGetString(text, out text2))
			{
				value = text2;
				return true;
			}
			break;
		}
		case GamePrefs.EnumType.Bool:
		{
			int num3;
			if (this.TryGetInt(text, out num3))
			{
				value = num3 != 0;
				return true;
			}
			break;
		}
		case GamePrefs.EnumType.Binary:
		{
			string text3;
			if (this.TryGetString(text, out text3))
			{
				value = Utils.FromBase64(text3);
				return true;
			}
			break;
		}
		}
		value = null;
		return false;
	}

	// Token: 0x04003C29 RID: 15401
	[PublicizedFrom(EAccessModifier.Private)]
	public const string ext = ".cfg";

	// Token: 0x04003C2A RID: 15402
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string saveDir;

	// Token: 0x04003C2B RID: 15403
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, List<ValueTuple<string, PrefType>>> prefs = new Dictionary<string, List<ValueTuple<string, PrefType>>>();

	// Token: 0x04003C2C RID: 15404
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, ISaveDataPrefs> idToFile = new Dictionary<string, ISaveDataPrefs>();

	// Token: 0x04003C2D RID: 15405
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, ISaveDataPrefs> prefNameToFile = new Dictionary<string, ISaveDataPrefs>();
}
