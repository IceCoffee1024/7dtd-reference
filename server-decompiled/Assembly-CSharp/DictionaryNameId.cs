using System;
using System.Collections.Generic;

// Token: 0x02001419 RID: 5145
public class DictionaryNameId<T>
{
	// Token: 0x0600A0FF RID: 41215 RVA: 0x003CB4FD File Offset: 0x003C96FD
	public DictionaryNameId(DictionaryNameIdMapping _mapping)
	{
		this.mapping = _mapping;
	}

	// Token: 0x0600A100 RID: 41216 RVA: 0x003CB518 File Offset: 0x003C9718
	public void Add(string _name, T _value)
	{
		int num = this.mapping.Add(_name);
		this.idsToValues[num] = _value;
	}

	// Token: 0x17001332 RID: 4914
	// (get) Token: 0x0600A101 RID: 41217 RVA: 0x003CB53F File Offset: 0x003C973F
	public int Count
	{
		get
		{
			return this.idsToValues.Count;
		}
	}

	// Token: 0x17001333 RID: 4915
	// (get) Token: 0x0600A102 RID: 41218 RVA: 0x003CB54C File Offset: 0x003C974C
	public Dictionary<int, T> Dict
	{
		get
		{
			return this.idsToValues;
		}
	}

	// Token: 0x0600A103 RID: 41219 RVA: 0x003CB554 File Offset: 0x003C9754
	public bool Contains(string _name)
	{
		int num = this.mapping.FindId(_name);
		return num != 0 && this.idsToValues.ContainsKey(num);
	}

	// Token: 0x0600A104 RID: 41220 RVA: 0x003CB580 File Offset: 0x003C9780
	public T Get(int _id)
	{
		T t;
		this.idsToValues.TryGetValue(_id, out t);
		return t;
	}

	// Token: 0x0600A105 RID: 41221 RVA: 0x003CB5A0 File Offset: 0x003C97A0
	public T Get(string _name)
	{
		int num = this.mapping.FindId(_name);
		if (num == 0)
		{
			return default(T);
		}
		T t;
		this.idsToValues.TryGetValue(num, out t);
		return t;
	}

	// Token: 0x040079CE RID: 31182
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly DictionaryNameIdMapping mapping;

	// Token: 0x040079CF RID: 31183
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<int, T> idsToValues = new Dictionary<int, T>();
}
