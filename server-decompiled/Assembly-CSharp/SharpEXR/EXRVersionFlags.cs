using System;

namespace SharpEXR
{
	// Token: 0x02001728 RID: 5928
	[Flags]
	public enum EXRVersionFlags
	{
		// Token: 0x04008A4E RID: 35406
		IsSinglePartTiled = 512,
		// Token: 0x04008A4F RID: 35407
		LongNames = 1024,
		// Token: 0x04008A50 RID: 35408
		NonImageParts = 2048,
		// Token: 0x04008A51 RID: 35409
		MultiPart = 4096
	}
}
