using System;
using UnityEngine.Scripting;

namespace Platform.Local
{
	// Token: 0x02001D42 RID: 7490
	[Preserve]
	[UserIdentifierFactory(EPlatformIdentifier.Local)]
	public class UserIdentifierFactory : AbsUserIdentifierFactory
	{
		// Token: 0x0600DDFE RID: 56830 RVA: 0x004F0016 File Offset: 0x004EE216
		public override PlatformUserIdentifierAbs FromId(string _userId)
		{
			return new UserIdentifierLocal(_userId);
		}
	}
}
