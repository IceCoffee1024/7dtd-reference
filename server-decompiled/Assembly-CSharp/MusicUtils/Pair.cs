using System;

namespace MusicUtils
{
	// Token: 0x02001A85 RID: 6789
	public struct Pair<T1, T2> where T1 : IComparable<T1> where T2 : IComparable<T2>
	{
		// Token: 0x0600CDF0 RID: 52720 RVA: 0x004B0E22 File Offset: 0x004AF022
		public Pair(T1 _item1, T2 _item2)
		{
			this.item1 = _item1;
			this.item2 = _item2;
		}

		// Token: 0x04009C6C RID: 40044
		public T1 item1;

		// Token: 0x04009C6D RID: 40045
		public T2 item2;
	}
}
