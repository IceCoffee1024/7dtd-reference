using System;
using System.Collections.Generic;

// Token: 0x02001450 RID: 5200
public class HashSetList<T>
{
	// Token: 0x0600A2E5 RID: 41701 RVA: 0x003D36A3 File Offset: 0x003D18A3
	public void Add(T _value)
	{
		if (this.hashSet.Add(_value))
		{
			this.list.Add(_value);
		}
	}

	// Token: 0x0600A2E6 RID: 41702 RVA: 0x003D36BF File Offset: 0x003D18BF
	public void Remove(T _value)
	{
		if (this.hashSet.Remove(_value))
		{
			this.list.Remove(_value);
		}
	}

	// Token: 0x0600A2E7 RID: 41703 RVA: 0x003D36DC File Offset: 0x003D18DC
	public void Clear()
	{
		this.list.Clear();
		this.hashSet.Clear();
	}

	// Token: 0x04007A85 RID: 31365
	public HashSet<T> hashSet = new HashSet<T>();

	// Token: 0x04007A86 RID: 31366
	public List<T> list = new List<T>();
}
