using System;
using System.Collections;
using System.Collections.Generic;

namespace SharpEXR
{
	// Token: 0x02001731 RID: 5937
	public class OffsetTable : IEnumerable<uint>, IEnumerable
	{
		// Token: 0x17001752 RID: 5970
		// (get) Token: 0x0600B98B RID: 47499 RVA: 0x004483CE File Offset: 0x004465CE
		// (set) Token: 0x0600B98C RID: 47500 RVA: 0x004483D6 File Offset: 0x004465D6
		public List<uint> Offsets { get; set; }

		// Token: 0x0600B98D RID: 47501 RVA: 0x004483DF File Offset: 0x004465DF
		public OffsetTable()
		{
			this.Offsets = new List<uint>();
		}

		// Token: 0x0600B98E RID: 47502 RVA: 0x004483F2 File Offset: 0x004465F2
		public OffsetTable(int capacity)
		{
			this.Offsets = new List<uint>(capacity);
		}

		// Token: 0x0600B98F RID: 47503 RVA: 0x00448408 File Offset: 0x00446608
		public void Read(IEXRReader reader, int count)
		{
			for (int i = 0; i < count; i++)
			{
				this.Offsets.Add(reader.ReadUInt32());
				reader.ReadUInt32();
			}
		}

		// Token: 0x0600B990 RID: 47504 RVA: 0x00448439 File Offset: 0x00446639
		public IEnumerator<uint> GetEnumerator()
		{
			return this.Offsets.GetEnumerator();
		}

		// Token: 0x0600B991 RID: 47505 RVA: 0x0044844B File Offset: 0x0044664B
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}
	}
}
