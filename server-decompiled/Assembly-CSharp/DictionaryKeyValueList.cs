using System;
using System.Collections.Generic;

// Token: 0x02001416 RID: 5142
public class DictionaryKeyValueList<T, S>
{
	// Token: 0x0600A0EC RID: 41196 RVA: 0x003CB20C File Offset: 0x003C940C
	public void Add(T _key, S _value)
	{
		this.dict.Add(_key, _value);
		this.keyList.Add(_key);
		this.valueList.Add(_value);
	}

	// Token: 0x0600A0ED RID: 41197 RVA: 0x003CB233 File Offset: 0x003C9433
	public void Set(T _key, S _value)
	{
		if (this.dict.ContainsKey(_key))
		{
			this.Remove(_key);
		}
		this.Add(_key, _value);
	}

	// Token: 0x0600A0EE RID: 41198 RVA: 0x003CB254 File Offset: 0x003C9454
	public void Remove(T _key)
	{
		int num = this.keyList.IndexOf(_key);
		if (num >= 0)
		{
			this.keyList.RemoveAt(num);
			this.valueList.RemoveAt(num);
			this.dict.Remove(_key);
		}
	}

	// Token: 0x0600A0EF RID: 41199 RVA: 0x003CB297 File Offset: 0x003C9497
	public void Clear()
	{
		this.keyList.Clear();
		this.valueList.Clear();
		this.dict.Clear();
	}

	// Token: 0x040079C6 RID: 31174
	public Dictionary<T, S> dict = new Dictionary<T, S>();

	// Token: 0x040079C7 RID: 31175
	public List<S> valueList = new List<S>();

	// Token: 0x040079C8 RID: 31176
	public List<T> keyList = new List<T>();
}
