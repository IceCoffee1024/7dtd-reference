using System;

namespace Platform
{
	// Token: 0x02001C45 RID: 7237
	[AttributeUsage(AttributeTargets.Class, Inherited = false)]
	public class PlatformFactoryAttribute : Attribute
	{
		// Token: 0x0600D6E9 RID: 55017 RVA: 0x004D42DA File Offset: 0x004D24DA
		public PlatformFactoryAttribute(EPlatformIdentifier _targetPlatform)
		{
			this.TargetPlatform = _targetPlatform;
		}

		// Token: 0x0400A375 RID: 41845
		public readonly EPlatformIdentifier TargetPlatform;
	}
}
