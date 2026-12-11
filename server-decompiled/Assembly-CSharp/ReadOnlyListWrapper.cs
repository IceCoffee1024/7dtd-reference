using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020014C3 RID: 5315
public class ReadOnlyListWrapper<TIn, TOut> : IReadOnlyList<TOut>, IEnumerable<TOut>, IEnumerable, IReadOnlyCollection<TOut> where TIn : TOut
{
	// Token: 0x0600A65E RID: 42590 RVA: 0x003E0587 File Offset: 0x003DE787
	public ReadOnlyListWrapper(IList<TIn> list)
	{
		this.m_list = list;
	}

	// Token: 0x0600A65F RID: 42591 RVA: 0x003E0596 File Offset: 0x003DE796
	public IEnumerator<TOut> GetEnumerator()
	{
		return (IEnumerator<TOut>)this.m_list.GetEnumerator();
	}

	// Token: 0x0600A660 RID: 42592 RVA: 0x003E05A8 File Offset: 0x003DE7A8
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return this.m_list.GetEnumerator();
	}

	// Token: 0x170013BC RID: 5052
	// (get) Token: 0x0600A661 RID: 42593 RVA: 0x003E05B5 File Offset: 0x003DE7B5
	public int Count
	{
		get
		{
			return this.m_list.Count;
		}
	}

	// Token: 0x170013BD RID: 5053
	public TOut this[int index]
	{
		get
		{
			return (TOut)((object)this.m_list[index]);
		}
	}

	// Token: 0x04007BF7 RID: 31735
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IList<TIn> m_list;
}
