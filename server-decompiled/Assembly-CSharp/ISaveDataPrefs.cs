using System;

// Token: 0x02000A15 RID: 2581
public interface ISaveDataPrefs
{
	// Token: 0x06004C8B RID: 19595 RVA: 0x001DB85F File Offset: 0x001D9A5F
	float GetFloat(string key)
	{
		return this.GetFloat(key, 0f);
	}

	// Token: 0x06004C8C RID: 19596
	float GetFloat(string key, float defaultValue);

	// Token: 0x06004C8D RID: 19597
	void SetFloat(string key, float value);

	// Token: 0x06004C8E RID: 19598 RVA: 0x001DB86D File Offset: 0x001D9A6D
	int GetInt(string key)
	{
		return this.GetInt(key, 0);
	}

	// Token: 0x06004C8F RID: 19599
	int GetInt(string key, int defaultValue);

	// Token: 0x06004C90 RID: 19600
	void SetInt(string key, int value);

	// Token: 0x06004C91 RID: 19601 RVA: 0x001DB877 File Offset: 0x001D9A77
	string GetString(string key)
	{
		return this.GetString(key, "");
	}

	// Token: 0x06004C92 RID: 19602
	string GetString(string key, string defaultValue);

	// Token: 0x06004C93 RID: 19603
	void SetString(string key, string value);

	// Token: 0x06004C94 RID: 19604
	bool HasKey(string key);

	// Token: 0x06004C95 RID: 19605
	void DeleteKey(string key);

	// Token: 0x06004C96 RID: 19606
	void DeleteAll();

	// Token: 0x06004C97 RID: 19607
	void Save();

	// Token: 0x06004C98 RID: 19608
	void Load();

	// Token: 0x1700084D RID: 2125
	// (get) Token: 0x06004C99 RID: 19609
	bool CanLoad { get; }
}
