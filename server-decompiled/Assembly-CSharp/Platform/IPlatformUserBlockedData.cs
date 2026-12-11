using System;

namespace Platform
{
	// Token: 0x02001C5E RID: 7262
	public interface IPlatformUserBlockedData
	{
		// Token: 0x17001B66 RID: 7014
		// (get) Token: 0x0600D794 RID: 55188
		EBlockType Type { get; }

		// Token: 0x17001B67 RID: 7015
		// (get) Token: 0x0600D795 RID: 55189
		EUserBlockState State { get; }

		// Token: 0x17001B68 RID: 7016
		// (get) Token: 0x0600D796 RID: 55190
		// (set) Token: 0x0600D797 RID: 55191
		bool Locally { get; set; }
	}
}
