using System;

namespace Platform.XBL
{
	// Token: 0x02001CA0 RID: 7328
	public class XuidResolveRequest
	{
		// Token: 0x0600D90C RID: 55564 RVA: 0x004DC820 File Offset: 0x004DAA20
		public XuidResolveRequest(PlatformUserIdentifierAbs id)
		{
			this.Id = id;
		}

		// Token: 0x0400A537 RID: 42295
		public readonly PlatformUserIdentifierAbs Id;

		// Token: 0x0400A538 RID: 42296
		public bool IsSuccess;

		// Token: 0x0400A539 RID: 42297
		public ulong Xuid;
	}
}
