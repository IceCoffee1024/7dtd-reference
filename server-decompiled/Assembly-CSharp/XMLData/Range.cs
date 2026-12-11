using System;

namespace XMLData
{
	// Token: 0x0200166C RID: 5740
	public class Range<TValue>
	{
		// Token: 0x0600B3A7 RID: 45991 RVA: 0x0000640C File Offset: 0x0000460C
		public Range()
		{
		}

		// Token: 0x0600B3A8 RID: 45992 RVA: 0x00430E0B File Offset: 0x0042F00B
		public Range(bool _hasMin, TValue _min, bool _hasMax, TValue _max)
		{
			this.hasMin = _hasMin;
			this.hasMax = _hasMax;
			this.min = _min;
			this.max = _max;
		}

		// Token: 0x0600B3A9 RID: 45993 RVA: 0x00430E30 File Offset: 0x0042F030
		public override string ToString()
		{
			return string.Format("{0}-{1}", this.hasMin ? this.min.ToString() : "*", this.hasMax ? this.max.ToString() : "*");
		}

		// Token: 0x040086D8 RID: 34520
		public bool hasMin;

		// Token: 0x040086D9 RID: 34521
		public bool hasMax;

		// Token: 0x040086DA RID: 34522
		public TValue min;

		// Token: 0x040086DB RID: 34523
		public TValue max;
	}
}
