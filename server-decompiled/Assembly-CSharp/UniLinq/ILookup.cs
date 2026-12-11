using System;
using System.Collections;
using System.Collections.Generic;

namespace UniLinq
{
	// Token: 0x0200181F RID: 6175
	public interface ILookup<TKey, TElement> : IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x0600BF88 RID: 49032
		int Count { get; }

		// Token: 0x170017E9 RID: 6121
		IEnumerable<TElement> this[TKey key] { get; }

		// Token: 0x0600BF8A RID: 49034
		bool Contains(TKey key);
	}
}
