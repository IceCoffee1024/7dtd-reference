using System;
using System.Collections.Generic;

// Token: 0x02001418 RID: 5144
public class DictionaryList<T, S>
{
	// Token: 0x0600A0F7 RID: 41207 RVA: 0x003CB3EF File Offset: 0x003C95EF
	public DictionaryList()
	{
		this.dict = new Dictionary<T, S>();
	}

	// Token: 0x0600A0F8 RID: 41208 RVA: 0x003CB40D File Offset: 0x003C960D
	public DictionaryList(IEqualityComparer<T> _comparer)
	{
		this.dict = new Dictionary<T, S>(_comparer);
	}

	// Token: 0x0600A0F9 RID: 41209 RVA: 0x003CB42C File Offset: 0x003C962C
	public void Add(T _key, S _value)
	{
		this.dict.Add(_key, _value);
		this.list.Add(_value);
	}

	// Token: 0x0600A0FA RID: 41210 RVA: 0x003CB447 File Offset: 0x003C9647
	public void Set(T _key, S _value)
	{
		if (this.dict.ContainsKey(_key))
		{
			this.Remove(_key);
		}
		this.Add(_key, _value);
	}

	// Token: 0x0600A0FB RID: 41211 RVA: 0x003CB468 File Offset: 0x003C9668
	public bool Remove(T _key)
	{
		if (this.dict.ContainsKey(_key))
		{
			S s = this.dict[_key];
			this.dict.Remove(_key);
			this.list.Remove(s);
			return true;
		}
		return false;
	}

	// Token: 0x0600A0FC RID: 41212 RVA: 0x003CB4B0 File Offset: 0x003C96B0
	public S Get(T _key)
	{
		S s;
		if (this.dict.TryGetValue(_key, out s))
		{
			return s;
		}
		return default(S);
	}

	// Token: 0x0600A0FD RID: 41213 RVA: 0x003CB4D8 File Offset: 0x003C96D8
	public void Clear()
	{
		this.list.Clear();
		this.dict.Clear();
	}

	// Token: 0x17001331 RID: 4913
	// (get) Token: 0x0600A0FE RID: 41214 RVA: 0x003CB4F0 File Offset: 0x003C96F0
	public int Count
	{
		get
		{
			return this.list.Count;
		}
	}

	// Token: 0x040079CC RID: 31180
	public Dictionary<T, S> dict;

	// Token: 0x040079CD RID: 31181
	public List<S> list = new List<S>();
}
