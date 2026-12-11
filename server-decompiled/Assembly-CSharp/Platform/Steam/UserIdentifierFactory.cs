using System;
using UnityEngine.Scripting;

namespace Platform.Steam
{
	// Token: 0x02001D19 RID: 7449
	[Preserve]
	[UserIdentifierFactory(EPlatformIdentifier.Steam)]
	public class UserIdentifierFactory : AbsUserIdentifierFactory
	{
		// Token: 0x0600DC86 RID: 56454 RVA: 0x004ED002 File Offset: 0x004EB202
		public override PlatformUserIdentifierAbs FromId(string _userId)
		{
			return new UserIdentifierSteam(_userId);
		}
	}
}
