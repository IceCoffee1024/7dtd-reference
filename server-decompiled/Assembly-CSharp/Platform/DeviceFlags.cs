using System;
using System.Runtime.CompilerServices;

namespace Platform
{
	// Token: 0x02001BB7 RID: 7095
	public static class DeviceFlags
	{
		// Token: 0x0600D427 RID: 54311 RVA: 0x0003CD5B File Offset: 0x0003AF5B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsCurrent(this DeviceFlag flags)
		{
			return (flags & DeviceFlag.StandaloneWindows) > DeviceFlag.None;
		}

		// Token: 0x0400A241 RID: 41537
		public const DeviceFlag Standalone = DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX;

		// Token: 0x0400A242 RID: 41538
		public const DeviceFlag XBoxSeries = DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX;

		// Token: 0x0400A243 RID: 41539
		public const DeviceFlag PS5 = DeviceFlag.PS5;

		// Token: 0x0400A244 RID: 41540
		public const DeviceFlag Console = DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;

		// Token: 0x0400A245 RID: 41541
		public const DeviceFlag All = DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;

		// Token: 0x0400A246 RID: 41542
		public const DeviceFlag None = DeviceFlag.None;

		// Token: 0x0400A247 RID: 41543
		public const DeviceFlag Current = DeviceFlag.StandaloneWindows;
	}
}
