using System;

namespace Platform
{
	// Token: 0x02001BB6 RID: 7094
	[Flags]
	public enum DeviceFlag
	{
		// Token: 0x0400A23A RID: 41530
		None = 0,
		// Token: 0x0400A23B RID: 41531
		StandaloneWindows = 1,
		// Token: 0x0400A23C RID: 41532
		StandaloneLinux = 2,
		// Token: 0x0400A23D RID: 41533
		StandaloneOSX = 4,
		// Token: 0x0400A23E RID: 41534
		XBoxSeriesS = 8,
		// Token: 0x0400A23F RID: 41535
		XBoxSeriesX = 16,
		// Token: 0x0400A240 RID: 41536
		PS5 = 32
	}
}
