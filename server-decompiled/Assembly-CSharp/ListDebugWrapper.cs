using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200140E RID: 5134
public sealed class ListDebugWrapper<T> : CollectionDebugWrapper<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	// Token: 0x0600A0C8 RID: 41160 RVA: 0x003CAA13 File Offset: 0x003C8C13
	public ListDebugWrapper()
		: this(new List<T>())
	{
	}

	// Token: 0x0600A0C9 RID: 41161 RVA: 0x003CAA20 File Offset: 0x003C8C20
	public ListDebugWrapper(IList<T> list)
		: this(null, list)
	{
	}

	// Token: 0x0600A0CA RID: 41162 RVA: 0x003CAA2A File Offset: 0x003C8C2A
	public ListDebugWrapper(DebugWrapper parent, IList<T> list)
		: base(parent, list)
	{
		this.m_list = list;
	}

	// Token: 0x0600A0CB RID: 41163 RVA: 0x003CAA3C File Offset: 0x003C8C3C
	public int IndexOf(T item)
	{
		int num;
		using (base.DebugReadScope())
		{
			num = this.m_list.IndexOf(item);
		}
		return num;
	}

	// Token: 0x0600A0CC RID: 41164 RVA: 0x003CAA7C File Offset: 0x003C8C7C
	public void Insert(int index, T item)
	{
		using (base.DebugReadWriteScope())
		{
			this.m_list.Insert(index, item);
		}
	}

	// Token: 0x0600A0CD RID: 41165 RVA: 0x003CAABC File Offset: 0x003C8CBC
	public void RemoveAt(int index)
	{
		using (base.DebugReadWriteScope())
		{
			this.m_list.RemoveAt(index);
		}
	}

	// Token: 0x1700132F RID: 4911
	public T this[int index]
	{
		get
		{
			T t;
			using (base.DebugReadScope())
			{
				t = this.m_list[index];
			}
			return t;
		}
		set
		{
			using (base.DebugReadWriteScope())
			{
				this.m_list[index] = value;
			}
		}
	}

	// Token: 0x040079B8 RID: 31160
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IList<T> m_list;
}
