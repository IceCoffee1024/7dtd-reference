using System;

// Token: 0x02000A21 RID: 2593
public static class SdPlayerPrefs
{
	// Token: 0x06004D6E RID: 19822 RVA: 0x001DD874 File Offset: 0x001DBA74
	public static float GetFloat(string key)
	{
		float @float;
		try
		{
			@float = SaveDataUtils.SaveDataPrefs.GetFloat(key);
		}
		catch (Exception ex)
		{
			throw new Exception("GetFloat(\"" + key + "\")", ex);
		}
		return @float;
	}

	// Token: 0x06004D6F RID: 19823 RVA: 0x001DD8B8 File Offset: 0x001DBAB8
	public static float GetFloat(string key, float defaultValue)
	{
		float @float;
		try
		{
			@float = SaveDataUtils.SaveDataPrefs.GetFloat(key, defaultValue);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "GetFloat", key, defaultValue), ex);
		}
		return @float;
	}

	// Token: 0x06004D70 RID: 19824 RVA: 0x001DD904 File Offset: 0x001DBB04
	public static void SetFloat(string key, float value)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.SetFloat(key, value);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "SetFloat", key, value), ex);
		}
	}

	// Token: 0x06004D71 RID: 19825 RVA: 0x001DD950 File Offset: 0x001DBB50
	public static int GetInt(string key)
	{
		int @int;
		try
		{
			@int = SaveDataUtils.SaveDataPrefs.GetInt(key);
		}
		catch (Exception ex)
		{
			throw new Exception("GetInt(\"" + key + "\")", ex);
		}
		return @int;
	}

	// Token: 0x06004D72 RID: 19826 RVA: 0x001DD994 File Offset: 0x001DBB94
	public static int GetInt(string key, int defaultValue)
	{
		int @int;
		try
		{
			@int = SaveDataUtils.SaveDataPrefs.GetInt(key, defaultValue);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "GetInt", key, defaultValue), ex);
		}
		return @int;
	}

	// Token: 0x06004D73 RID: 19827 RVA: 0x001DD9E0 File Offset: 0x001DBBE0
	public static void SetInt(string key, int value)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.SetInt(key, value);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format("{0}(\"{1}\", {2})", "SetInt", key, value), ex);
		}
	}

	// Token: 0x06004D74 RID: 19828 RVA: 0x001DDA2C File Offset: 0x001DBC2C
	public static string GetString(string key)
	{
		string @string;
		try
		{
			@string = SaveDataUtils.SaveDataPrefs.GetString(key);
		}
		catch (Exception ex)
		{
			throw new Exception("GetString(\"" + key + "\")", ex);
		}
		return @string;
	}

	// Token: 0x06004D75 RID: 19829 RVA: 0x001DDA70 File Offset: 0x001DBC70
	public static string GetString(string key, string defaultValue)
	{
		string @string;
		try
		{
			@string = SaveDataUtils.SaveDataPrefs.GetString(key, defaultValue);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Concat(new string[] { "GetString(\"", key, "\", \"", defaultValue, "\")" }), ex);
		}
		return @string;
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x001DDAD0 File Offset: 0x001DBCD0
	public static void SetString(string key, string value)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.SetString(key, value);
		}
		catch (Exception ex)
		{
			throw new Exception(string.Concat(new string[] { "SetString(\"", key, "\", \"", value, "\")" }), ex);
		}
	}

	// Token: 0x06004D77 RID: 19831 RVA: 0x001DDB30 File Offset: 0x001DBD30
	public static bool HasKey(string key)
	{
		bool flag;
		try
		{
			flag = SaveDataUtils.SaveDataPrefs.HasKey(key);
		}
		catch (Exception ex)
		{
			throw new Exception("HasKey(\"" + key + "\")", ex);
		}
		return flag;
	}

	// Token: 0x06004D78 RID: 19832 RVA: 0x001DDB74 File Offset: 0x001DBD74
	public static void DeleteKey(string key)
	{
		try
		{
			SaveDataUtils.SaveDataPrefs.DeleteKey(key);
		}
		catch (Exception ex)
		{
			throw new Exception("DeleteKey(\"" + key + "\")", ex);
		}
	}

	// Token: 0x06004D79 RID: 19833 RVA: 0x001DDBB8 File Offset: 0x001DBDB8
	public static void DeleteAll()
	{
		SaveDataUtils.SaveDataPrefs.DeleteAll();
	}

	// Token: 0x06004D7A RID: 19834 RVA: 0x001DDBC4 File Offset: 0x001DBDC4
	public static void Save()
	{
		SaveDataUtils.SaveDataPrefs.Save();
		PrefVersionStore store = RoamingPrefs.Store;
		if (store == null)
		{
			return;
		}
		store.Save();
	}

	// Token: 0x06004D7B RID: 19835 RVA: 0x001DDBDF File Offset: 0x001DBDDF
	[PublicizedFrom(EAccessModifier.Internal)]
	public static void Load()
	{
		SaveDataUtils.SaveDataPrefs.Load();
	}

	// Token: 0x17000862 RID: 2146
	// (get) Token: 0x06004D7C RID: 19836 RVA: 0x001DDBEB File Offset: 0x001DBDEB
	public static bool CanLoad
	{
		[PublicizedFrom(EAccessModifier.Internal)]
		get
		{
			return SaveDataUtils.SaveDataPrefs.CanLoad;
		}
	}
}
