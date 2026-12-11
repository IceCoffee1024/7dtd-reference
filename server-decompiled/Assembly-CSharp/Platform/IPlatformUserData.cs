using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C5D RID: 7261
	public interface IPlatformUserData : IPlatformUser
	{
		// Token: 0x17001B64 RID: 7012
		// (get) Token: 0x0600D790 RID: 55184
		IReadOnlyDictionary<EBlockType, IPlatformUserBlockedData> Blocked { get; }

		// Token: 0x0600D791 RID: 55185
		void MarkBlockedStateChanged();

		// Token: 0x17001B65 RID: 7013
		// (get) Token: 0x0600D792 RID: 55186
		string Name { get; }

		// Token: 0x0600D793 RID: 55187
		void RequestUserDetailsUpdate();
	}
}
