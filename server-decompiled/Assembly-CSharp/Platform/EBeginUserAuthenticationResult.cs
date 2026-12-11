using System;

namespace Platform
{
	// Token: 0x02001BD8 RID: 7128
	public enum EBeginUserAuthenticationResult
	{
		// Token: 0x0400A2A9 RID: 41641
		Ok,
		// Token: 0x0400A2AA RID: 41642
		InvalidTicket,
		// Token: 0x0400A2AB RID: 41643
		DuplicateRequest,
		// Token: 0x0400A2AC RID: 41644
		InvalidVersion,
		// Token: 0x0400A2AD RID: 41645
		GameMismatch,
		// Token: 0x0400A2AE RID: 41646
		ExpiredTicket
	}
}
