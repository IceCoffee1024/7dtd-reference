using System;
using System.Collections.Generic;

// Token: 0x02001221 RID: 4641
public class GSRequestData
{
	// Token: 0x060093F3 RID: 37875 RVA: 0x0001FF22 File Offset: 0x0001E122
	public GSRequestData GetGSData(string _key)
	{
		return null;
	}

	// Token: 0x060093F4 RID: 37876 RVA: 0x0037FDA0 File Offset: 0x0037DFA0
	public int? GetInt(string _key)
	{
		return null;
	}

	// Token: 0x060093F5 RID: 37877 RVA: 0x0037FDB8 File Offset: 0x0037DFB8
	public float? GetFloat(string _key)
	{
		return null;
	}

	// Token: 0x060093F6 RID: 37878 RVA: 0x000027FC File Offset: 0x000009FC
	public void Add(string _key, object _value)
	{
	}

	// Token: 0x060093F7 RID: 37879 RVA: 0x000027FC File Offset: 0x000009FC
	public void AddNumber(string _key, double _value)
	{
	}

	// Token: 0x060093F8 RID: 37880 RVA: 0x000027FC File Offset: 0x000009FC
	public void AddNumber(string _key, int _value)
	{
	}

	// Token: 0x060093F9 RID: 37881 RVA: 0x000027FC File Offset: 0x000009FC
	public void AddString(string _key, string _value)
	{
	}

	// Token: 0x060093FA RID: 37882 RVA: 0x000027FC File Offset: 0x000009FC
	public void AddBoolean(string _key, bool _value)
	{
	}

	// Token: 0x060093FB RID: 37883 RVA: 0x000027FC File Offset: 0x000009FC
	public void AddObject(string _key, GSRequestData _value)
	{
	}

	// Token: 0x04006E69 RID: 28265
	public IEnumerable<KeyValuePair<string, object>> BaseData;

	// Token: 0x04006E6A RID: 28266
	public string JSON;
}
