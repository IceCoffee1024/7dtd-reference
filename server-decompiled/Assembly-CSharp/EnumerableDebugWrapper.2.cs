using System;
using System.Collections;

// Token: 0x0200140D RID: 5133
public class EnumerableDebugWrapper : DebugWrapper, IEnumerable
{
	// Token: 0x0600A0C5 RID: 41157 RVA: 0x003CA9E6 File Offset: 0x003C8BE6
	public EnumerableDebugWrapper(IEnumerable enumerable)
		: this(null, enumerable)
	{
	}

	// Token: 0x0600A0C6 RID: 41158 RVA: 0x003CA9F0 File Offset: 0x003C8BF0
	public EnumerableDebugWrapper(DebugWrapper parent, IEnumerable enumerable)
		: base(parent)
	{
		this.m_enumerable = enumerable;
	}

	// Token: 0x0600A0C7 RID: 41159 RVA: 0x003CAA00 File Offset: 0x003C8C00
	public IEnumerator GetEnumerator()
	{
		return base.DebugEnumerator(this.m_enumerable.GetEnumerator());
	}

	// Token: 0x040079B7 RID: 31159
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IEnumerable m_enumerable;
}
