using System;

namespace mumblelib
{
	// Token: 0x020016F9 RID: 5881
	public static class LinkFileManager
	{
		// Token: 0x0600B822 RID: 47138 RVA: 0x00442C7D File Offset: 0x00440E7D
		public static ILinkFile Open()
		{
			if (Environment.OSVersion.Platform == PlatformID.Win32NT)
			{
				Log.Out("[MumbleLF] Loading Windows Mumble Link");
				return new WindowsLinkFile();
			}
			Log.Out("[MumbleLF] Loading Unix Mumble Link");
			return new UnixLinkFile();
		}
	}
}
