using System;
using System.Collections.Generic;

namespace UniLinq
{
	// Token: 0x02001828 RID: 6184
	[PublicizedFrom(EAccessModifier.Internal)]
	public abstract class SortContext<TElement> : IComparer<int>
	{
		// Token: 0x0600BFBA RID: 49082 RVA: 0x0046A80B File Offset: 0x00468A0B
		[PublicizedFrom(EAccessModifier.Protected)]
		public SortContext(SortDirection direction, SortContext<TElement> child_context)
		{
			this.direction = direction;
			this.child_context = child_context;
		}

		// Token: 0x0600BFBB RID: 49083
		public abstract void Initialize(TElement[] elements);

		// Token: 0x0600BFBC RID: 49084
		public abstract int Compare(int first_index, int second_index);

		// Token: 0x04008F62 RID: 36706
		[PublicizedFrom(EAccessModifier.Protected)]
		public SortDirection direction;

		// Token: 0x04008F63 RID: 36707
		[PublicizedFrom(EAccessModifier.Protected)]
		public SortContext<TElement> child_context;
	}
}
