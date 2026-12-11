using System;

// Token: 0x02000A56 RID: 2646
public sealed class SaveDataPrefsUninitialized : ISaveDataPrefs
{
	// Token: 0x06004F5A RID: 20314 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public SaveDataPrefsUninitialized()
	{
	}

	// Token: 0x06004F5B RID: 20315 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public float GetFloat(string key, float defaultValue)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F5C RID: 20316 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void SetFloat(string key, float value)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F5D RID: 20317 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public int GetInt(string key, int defaultValue)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F5E RID: 20318 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void SetInt(string key, int value)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F5F RID: 20319 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public string GetString(string key, string defaultValue)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F60 RID: 20320 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void SetString(string key, string value)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F61 RID: 20321 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public bool HasKey(string key)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F62 RID: 20322 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void DeleteKey(string key)
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F63 RID: 20323 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void DeleteAll()
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void Save()
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public void Load()
	{
		throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
	}

	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x06004F66 RID: 20326 RVA: 0x001E4BDD File Offset: 0x001E2DDD
	public bool CanLoad
	{
		get
		{
			throw new NotSupportedException("SdPlayerPrefs is being accessed while the pref instance is not initialized.");
		}
	}

	// Token: 0x04003D4C RID: 15692
	public static readonly SaveDataPrefsUninitialized INSTANCE = new SaveDataPrefsUninitialized();

	// Token: 0x04003D4D RID: 15693
	[PublicizedFrom(EAccessModifier.Private)]
	public const string ERROR_MESSAGE = "SdPlayerPrefs is being accessed while the pref instance is not initialized.";
}
