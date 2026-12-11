using System;
using System.Collections;
using System.Collections.Generic;

namespace UniLinq
{
	// Token: 0x0200181E RID: 6174
	public interface IGrouping<TKey, TElement> : IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x170017E7 RID: 6119
		// (get) Token: 0x0600BF87 RID: 49031
		TKey Key { get; }
	}
}
