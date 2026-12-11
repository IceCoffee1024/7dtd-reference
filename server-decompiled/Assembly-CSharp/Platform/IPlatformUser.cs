using System;

namespace Platform
{
	// Token: 0x02001C5C RID: 7260
	public interface IPlatformUser
	{
		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x0600D78D RID: 55181
		PlatformUserIdentifierAbs PrimaryId { get; }

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x0600D78E RID: 55182
		// (set) Token: 0x0600D78F RID: 55183
		PlatformUserIdentifierAbs NativeId { get; set; }
	}
}
