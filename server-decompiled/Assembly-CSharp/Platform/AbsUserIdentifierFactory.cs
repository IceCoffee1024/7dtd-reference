using System;

namespace Platform
{
	// Token: 0x02001BC6 RID: 7110
	public abstract class AbsUserIdentifierFactory
	{
		// Token: 0x0600D49C RID: 54428
		public abstract PlatformUserIdentifierAbs FromId(string _userId);

		// Token: 0x0600D49D RID: 54429 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbsUserIdentifierFactory()
		{
		}
	}
}
