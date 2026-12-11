using System;
using UnityEngine.Scripting;

namespace Platform.EOS
{
	// Token: 0x02001DB4 RID: 7604
	[Preserve]
	[UserIdentifierFactory(EPlatformIdentifier.EOS)]
	public class UserIdentifierFactory : AbsUserIdentifierFactory
	{
		// Token: 0x0600E0B1 RID: 57521 RVA: 0x004FF4A0 File Offset: 0x004FD6A0
		public override PlatformUserIdentifierAbs FromId(string _userId)
		{
			return new UserIdentifierEos(_userId);
		}
	}
}
