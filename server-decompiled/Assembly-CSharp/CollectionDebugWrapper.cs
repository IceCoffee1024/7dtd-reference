using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02001403 RID: 5123
public class CollectionDebugWrapper<T> : EnumerableDebugWrapper<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	// Token: 0x0600A08B RID: 41099 RVA: 0x003CA11B File Offset: 0x003C831B
	public CollectionDebugWrapper(ICollection<T> collection)
		: this(null, collection)
	{
	}

	// Token: 0x0600A08C RID: 41100 RVA: 0x003CA125 File Offset: 0x003C8325
	public CollectionDebugWrapper(DebugWrapper parent, ICollection<T> collection)
		: base(parent, collection)
	{
		this.m_collection = collection;
	}

	// Token: 0x0600A08D RID: 41101 RVA: 0x003CA138 File Offset: 0x003C8338
	public void Add(T item)
	{
		using (base.DebugReadWriteScope())
		{
			this.m_collection.Add(item);
		}
	}

	// Token: 0x0600A08E RID: 41102 RVA: 0x003CA174 File Offset: 0x003C8374
	public void Clear()
	{
		using (base.DebugReadWriteScope())
		{
			this.m_collection.Clear();
		}
	}

	// Token: 0x0600A08F RID: 41103 RVA: 0x003CA1B0 File Offset: 0x003C83B0
	public bool Contains(T item)
	{
		bool flag;
		using (base.DebugReadScope())
		{
			flag = this.m_collection.Contains(item);
		}
		return flag;
	}

	// Token: 0x0600A090 RID: 41104 RVA: 0x003CA1F0 File Offset: 0x003C83F0
	public void CopyTo(T[] array, int arrayIndex)
	{
		using (base.DebugReadScope())
		{
			this.m_collection.CopyTo(array, arrayIndex);
		}
	}

	// Token: 0x0600A091 RID: 41105 RVA: 0x003CA230 File Offset: 0x003C8430
	public bool Remove(T item)
	{
		bool flag;
		using (base.DebugReadWriteScope())
		{
			flag = this.m_collection.Remove(item);
		}
		return flag;
	}

	// Token: 0x17001324 RID: 4900
	// (get) Token: 0x0600A092 RID: 41106 RVA: 0x003CA270 File Offset: 0x003C8470
	public int Count
	{
		get
		{
			return this.m_collection.Count;
		}
	}

	// Token: 0x17001325 RID: 4901
	// (get) Token: 0x0600A093 RID: 41107 RVA: 0x003CA27D File Offset: 0x003C847D
	public bool IsReadOnly
	{
		get
		{
			return this.m_collection.IsReadOnly;
		}
	}

	// Token: 0x040079A3 RID: 31139
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ICollection<T> m_collection;
}
