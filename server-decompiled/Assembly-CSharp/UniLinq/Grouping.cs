using System;
using System.Collections;
using System.Collections.Generic;

namespace UniLinq
{
	// Token: 0x0200181D RID: 6173
	[PublicizedFrom(EAccessModifier.Internal)]
	public class Grouping<K, T> : IGrouping<K, T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x0600BF82 RID: 49026 RVA: 0x0046A057 File Offset: 0x00468257
		public Grouping(K key, IEnumerable<T> group)
		{
			this.group = group;
			this.key = key;
		}

		// Token: 0x170017E6 RID: 6118
		// (get) Token: 0x0600BF83 RID: 49027 RVA: 0x0046A06D File Offset: 0x0046826D
		// (set) Token: 0x0600BF84 RID: 49028 RVA: 0x0046A075 File Offset: 0x00468275
		public K Key
		{
			get
			{
				return this.key;
			}
			set
			{
				this.key = value;
			}
		}

		// Token: 0x0600BF85 RID: 49029 RVA: 0x0046A07E File Offset: 0x0046827E
		public IEnumerator<T> GetEnumerator()
		{
			return this.group.GetEnumerator();
		}

		// Token: 0x0600BF86 RID: 49030 RVA: 0x0046A07E File Offset: 0x0046827E
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return this.group.GetEnumerator();
		}

		// Token: 0x04008F42 RID: 36674
		[PublicizedFrom(EAccessModifier.Private)]
		public K key;

		// Token: 0x04008F43 RID: 36675
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerable<T> group;
	}
}
