using System;

namespace SharpEXR.AttributeTypes
{
	// Token: 0x0200173E RID: 5950
	public struct KeyCode
	{
		// Token: 0x0600B9B6 RID: 47542 RVA: 0x00448F4A File Offset: 0x0044714A
		public KeyCode(int filmMfcCode, int filmType, int prefix, int count, int perfOffset, int perfsPerFrame, int perfsPerCount)
		{
			this.FilmMfcCode = filmMfcCode;
			this.FilmType = filmType;
			this.Prefix = prefix;
			this.Count = count;
			this.PerfOffset = perfOffset;
			this.PerfsPerFrame = perfsPerFrame;
			this.PerfsPerCount = perfsPerCount;
		}

		// Token: 0x04008AAE RID: 35502
		public readonly int FilmMfcCode;

		// Token: 0x04008AAF RID: 35503
		public readonly int FilmType;

		// Token: 0x04008AB0 RID: 35504
		public readonly int Prefix;

		// Token: 0x04008AB1 RID: 35505
		public readonly int Count;

		// Token: 0x04008AB2 RID: 35506
		public readonly int PerfOffset;

		// Token: 0x04008AB3 RID: 35507
		public readonly int PerfsPerFrame;

		// Token: 0x04008AB4 RID: 35508
		public readonly int PerfsPerCount;
	}
}
