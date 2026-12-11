using System;

namespace Platform
{
	// Token: 0x02001BB9 RID: 7097
	public static class DeviceCapabilities
	{
		// Token: 0x0600D429 RID: 54313 RVA: 0x004D0D01 File Offset: 0x004CEF01
		public static bool CanUserAccessFilesystem()
		{
			return !Submission.Enabled || (DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX).IsCurrent();
		}
	}
}
