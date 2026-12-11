using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C31 RID: 7217
	public interface IUserIdentifierMappingService
	{
		// Token: 0x0600D689 RID: 54921
		bool CanQuery(PlatformUserIdentifierAbs _id);

		// Token: 0x0600D68A RID: 54922
		void QueryMappedAccountDetails(PlatformUserIdentifierAbs _id, EPlatformIdentifier _platform, MappedAccountQueryCallback _callback);

		// Token: 0x0600D68B RID: 54923
		void QueryMappedAccountsDetails(IReadOnlyList<MappedAccountRequest> _requests, MappedAccountsQueryCallback _callback);

		// Token: 0x0600D68C RID: 54924
		bool CanReverseQuery(EPlatformIdentifier _platform, string _platformId);

		// Token: 0x0600D68D RID: 54925
		void ReverseQueryMappedAccountDetails(EPlatformIdentifier _platform, string _platformId, MappedAccountReverseQueryCallback _callback);

		// Token: 0x0600D68E RID: 54926
		void ReverseQueryMappedAccountsDetails(IReadOnlyList<MappedAccountReverseRequest> _requests, MappedAccountsReverseQueryCallback _callback);
	}
}
