using System;
using System.Collections.Generic;

// Token: 0x02001415 RID: 5141
public class DictionaryKeyList<T, S>
{
	// Token: 0x0600A0E7 RID: 41191 RVA: 0x003CB175 File Offset: 0x003C9375
	public void Add(T _key, S _value)
	{
		this.dict.Add(_key, _value);
		this.list.Add(_key);
	}

	// Token: 0x0600A0E8 RID: 41192 RVA: 0x003CB190 File Offset: 0x003C9390
	public void Remove(T _key)
	{
		this.list.Remove(_key);
		this.dict.Remove(_key);
	}

	// Token: 0x0600A0E9 RID: 41193 RVA: 0x003CB1AC File Offset: 0x003C93AC
	public void Replace(T _key, S _value)
	{
		if (this.dict.ContainsKey(_key))
		{
			this.Remove(_key);
		}
		this.Add(_key, _value);
	}

	// Token: 0x0600A0EA RID: 41194 RVA: 0x003CB1CB File Offset: 0x003C93CB
	public void Clear()
	{
		this.list.Clear();
		this.dict.Clear();
	}

	// Token: 0x040079C4 RID: 31172
	public Dictionary<T, S> dict = new Dictionary<T, S>();

	// Token: 0x040079C5 RID: 31173
	public List<T> list = new List<T>();
}
