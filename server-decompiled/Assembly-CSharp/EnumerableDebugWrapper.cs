using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200140C RID: 5132
public class EnumerableDebugWrapper<T> : EnumerableDebugWrapper, IEnumerable<T>, IEnumerable
{
	// Token: 0x0600A0C2 RID: 41154 RVA: 0x003CA9B8 File Offset: 0x003C8BB8
	public EnumerableDebugWrapper(IEnumerable<T> enumerable)
		: this(null, enumerable)
	{
	}

	// Token: 0x0600A0C3 RID: 41155 RVA: 0x003CA9C2 File Offset: 0x003C8BC2
	public EnumerableDebugWrapper(DebugWrapper parent, IEnumerable<T> enumerable)
		: base(parent, enumerable)
	{
		this.m_enumerable = enumerable;
	}

	// Token: 0x0600A0C4 RID: 41156 RVA: 0x003CA9D3 File Offset: 0x003C8BD3
	public new IEnumerator<T> GetEnumerator()
	{
		return base.DebugEnumerator<T>(this.m_enumerable.GetEnumerator());
	}

	// Token: 0x040079B6 RID: 31158
	[PublicizedFrom(EAccessModifier.Private)]
	public new readonly IEnumerable<T> m_enumerable;
}
