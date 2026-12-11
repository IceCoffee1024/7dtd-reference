using System;
using UnityEngine.Scripting;

namespace Platform.XBL
{
	// Token: 0x02001C88 RID: 7304
	[Preserve]
	[UserIdentifierFactory(EPlatformIdentifier.XBL)]
	public class UserIdentifierFactory : AbsUserIdentifierFactory
	{
		// Token: 0x0600D895 RID: 55445 RVA: 0x004DAAE8 File Offset: 0x004D8CE8
		public override PlatformUserIdentifierAbs FromId(string _userId)
		{
			return new UserIdentifierXbl(_userId);
		}
	}
}
