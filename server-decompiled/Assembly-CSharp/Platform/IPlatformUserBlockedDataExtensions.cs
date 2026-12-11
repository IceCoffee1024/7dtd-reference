using System;

namespace Platform
{
	// Token: 0x02001C5F RID: 7263
	public static class IPlatformUserBlockedDataExtensions
	{
		// Token: 0x0600D798 RID: 55192 RVA: 0x004D6D9B File Offset: 0x004D4F9B
		public static bool IsBlocked(this IPlatformUserBlockedData blockedData)
		{
			return blockedData.State.IsBlocked();
		}
	}
}
