using System;

namespace Platform
{
	// Token: 0x02001BD9 RID: 7129
	public enum EUserAuthenticationResult
	{
		// Token: 0x0400A2B0 RID: 41648
		Ok,
		// Token: 0x0400A2B1 RID: 41649
		UserNotConnectedToPlatform,
		// Token: 0x0400A2B2 RID: 41650
		NoLicenseOrExpired,
		// Token: 0x0400A2B3 RID: 41651
		PlatformBanned,
		// Token: 0x0400A2B4 RID: 41652
		LoggedInElseWhere,
		// Token: 0x0400A2B5 RID: 41653
		PlatformBanCheckTimedOut,
		// Token: 0x0400A2B6 RID: 41654
		AuthTicketCanceled,
		// Token: 0x0400A2B7 RID: 41655
		AuthTicketInvalidAlreadyUsed,
		// Token: 0x0400A2B8 RID: 41656
		AuthTicketInvalid,
		// Token: 0x0400A2B9 RID: 41657
		PublisherIssuedBan,
		// Token: 0x0400A2BA RID: 41658
		EosTicketFailed = 50
	}
}
