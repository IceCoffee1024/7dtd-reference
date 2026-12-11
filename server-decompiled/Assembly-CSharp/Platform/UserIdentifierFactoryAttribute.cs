using System;

namespace Platform
{
	// Token: 0x02001C69 RID: 7273
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public class UserIdentifierFactoryAttribute : Attribute
	{
		// Token: 0x0600D7B9 RID: 55225 RVA: 0x004D7618 File Offset: 0x004D5818
		public UserIdentifierFactoryAttribute(EPlatformIdentifier _targetPlatform)
		{
			this.TargetPlatform = _targetPlatform;
		}

		// Token: 0x0400A3FD RID: 41981
		public readonly EPlatformIdentifier TargetPlatform;
	}
}
