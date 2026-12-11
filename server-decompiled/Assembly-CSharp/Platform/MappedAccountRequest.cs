using System;

namespace Platform
{
	// Token: 0x02001C34 RID: 7220
	public class MappedAccountRequest
	{
		// Token: 0x0600D693 RID: 54931 RVA: 0x004D344E File Offset: 0x004D164E
		public MappedAccountRequest(PlatformUserIdentifierAbs _id, EPlatformIdentifier _platform)
		{
			this.Id = _id;
			this.Platform = _platform;
		}

		// Token: 0x0400A34C RID: 41804
		public readonly PlatformUserIdentifierAbs Id;

		// Token: 0x0400A34D RID: 41805
		public readonly EPlatformIdentifier Platform;

		// Token: 0x0400A34E RID: 41806
		public string MappedAccountId;

		// Token: 0x0400A34F RID: 41807
		public string DisplayName;

		// Token: 0x0400A350 RID: 41808
		public MappedAccountQueryResult Result;
	}
}
