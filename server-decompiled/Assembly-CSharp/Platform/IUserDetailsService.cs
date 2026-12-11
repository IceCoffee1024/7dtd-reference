using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C30 RID: 7216
	public interface IUserDetailsService
	{
		// Token: 0x0600D687 RID: 54919
		void Init(IPlatform owner);

		// Token: 0x0600D688 RID: 54920
		void RequestUserDetailsUpdate(IReadOnlyList<UserDetailsRequest> requestedUsers, UserDetailsRequestCompleteHandler onComplete);
	}
}
