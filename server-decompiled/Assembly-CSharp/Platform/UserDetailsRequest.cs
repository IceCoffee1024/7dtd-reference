using System;

namespace Platform
{
	// Token: 0x02001C2D RID: 7213
	public class UserDetailsRequest
	{
		// Token: 0x0600D67D RID: 54909 RVA: 0x004D341D File Offset: 0x004D161D
		public UserDetailsRequest(PlatformUserIdentifierAbs id)
		{
			this.Id = id;
			this.NativePlatform = id.PlatformIdentifier;
		}

		// Token: 0x0600D67E RID: 54910 RVA: 0x004D3438 File Offset: 0x004D1638
		public UserDetailsRequest(PlatformUserIdentifierAbs id, EPlatformIdentifier platform)
		{
			this.Id = id;
			this.NativePlatform = platform;
		}

		// Token: 0x0400A343 RID: 41795
		public readonly PlatformUserIdentifierAbs Id;

		// Token: 0x0400A344 RID: 41796
		public readonly EPlatformIdentifier NativePlatform;

		// Token: 0x0400A345 RID: 41797
		public PlatformUserDetails details;

		// Token: 0x0400A346 RID: 41798
		public bool IsSuccess;
	}
}
