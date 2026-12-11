using System;
using UnityEngine;

// Token: 0x02000A57 RID: 2647
public sealed class SaveDataPrefsUnity : ISaveDataPrefs
{
	// Token: 0x1700089D RID: 2205
	// (get) Token: 0x06004F68 RID: 20328 RVA: 0x001E4BF5 File Offset: 0x001E2DF5
	public static SaveDataPrefsUnity INSTANCE
	{
		get
		{
			SaveDataPrefsUnity saveDataPrefsUnity;
			if ((saveDataPrefsUnity = SaveDataPrefsUnity.s_instance) == null)
			{
				saveDataPrefsUnity = (SaveDataPrefsUnity.s_instance = new SaveDataPrefsUnity());
			}
			return saveDataPrefsUnity;
		}
	}

	// Token: 0x06004F69 RID: 20329 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public SaveDataPrefsUnity()
	{
	}

	// Token: 0x06004F6A RID: 20330 RVA: 0x001E4C0B File Offset: 0x001E2E0B
	public float GetFloat(string key, float defaultValue)
	{
		return PlayerPrefs.GetFloat(key, defaultValue);
	}

	// Token: 0x06004F6B RID: 20331 RVA: 0x001E4C14 File Offset: 0x001E2E14
	public void SetFloat(string key, float value)
	{
		PlayerPrefs.SetFloat(key, value);
	}

	// Token: 0x06004F6C RID: 20332 RVA: 0x001E4C1D File Offset: 0x001E2E1D
	public int GetInt(string key, int defaultValue)
	{
		return PlayerPrefs.GetInt(key, defaultValue);
	}

	// Token: 0x06004F6D RID: 20333 RVA: 0x001E4C26 File Offset: 0x001E2E26
	public void SetInt(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
	}

	// Token: 0x06004F6E RID: 20334 RVA: 0x001E4C2F File Offset: 0x001E2E2F
	public string GetString(string key, string defaultValue)
	{
		return PlayerPrefs.GetString(key, defaultValue);
	}

	// Token: 0x06004F6F RID: 20335 RVA: 0x001E4C38 File Offset: 0x001E2E38
	public void SetString(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	// Token: 0x06004F70 RID: 20336 RVA: 0x001E4C41 File Offset: 0x001E2E41
	public bool HasKey(string key)
	{
		return PlayerPrefs.HasKey(key);
	}

	// Token: 0x06004F71 RID: 20337 RVA: 0x001E4C49 File Offset: 0x001E2E49
	public void DeleteKey(string key)
	{
		PlayerPrefs.DeleteKey(key);
	}

	// Token: 0x06004F72 RID: 20338 RVA: 0x001E4C51 File Offset: 0x001E2E51
	public void DeleteAll()
	{
		PlayerPrefs.DeleteAll();
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x001E4C58 File Offset: 0x001E2E58
	public void Save()
	{
		PlayerPrefs.Save();
	}

	// Token: 0x06004F74 RID: 20340 RVA: 0x001E4C5F File Offset: 0x001E2E5F
	public void Load()
	{
		throw new NotSupportedException("Unity PlayerPrefs does not support explicit loading.");
	}

	// Token: 0x1700089E RID: 2206
	// (get) Token: 0x06004F75 RID: 20341 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool CanLoad
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04003D4E RID: 15694
	[PublicizedFrom(EAccessModifier.Private)]
	public static SaveDataPrefsUnity s_instance;
}
