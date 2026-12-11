using System;

namespace Platform
{
	// Token: 0x02001C37 RID: 7223
	public class MappedAccountReverseRequest
	{
		// Token: 0x0600D69C RID: 54940 RVA: 0x004D3464 File Offset: 0x004D1664
		public MappedAccountReverseRequest(EPlatformIdentifier _platform, string _id)
		{
			this.Platform = _platform;
			this.Id = _id;
		}

		// Token: 0x0400A351 RID: 41809
		public readonly EPlatformIdentifier Platform;

		// Token: 0x0400A352 RID: 41810
		public readonly string Id;

		// Token: 0x0400A353 RID: 41811
		public MappedAccountQueryResult Result;

		// Token: 0x0400A354 RID: 41812
		public PlatformUserIdentifierAbs PlatformId;
	}
}
