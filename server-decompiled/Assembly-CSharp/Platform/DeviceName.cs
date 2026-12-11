using System;

namespace Platform
{
	// Token: 0x02001BB8 RID: 7096
	public static class DeviceName
	{
		// Token: 0x0600D428 RID: 54312 RVA: 0x004D0C88 File Offset: 0x004CEE88
		public static string GetDeviceName(this DeviceFlag _deviceId)
		{
			if (_deviceId <= DeviceFlag.XBoxSeriesS)
			{
				switch (_deviceId)
				{
				case DeviceFlag.StandaloneWindows:
					return "Windows";
				case DeviceFlag.StandaloneLinux:
					return "Linux";
				case DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux:
					break;
				case DeviceFlag.StandaloneOSX:
					return "OSX";
				default:
					if (_deviceId == DeviceFlag.XBoxSeriesS)
					{
						return "XBoxSeriesS";
					}
					break;
				}
			}
			else
			{
				if (_deviceId == DeviceFlag.XBoxSeriesX)
				{
					return "XBoxSeriesX";
				}
				if (_deviceId == DeviceFlag.PS5)
				{
					return "PS5";
				}
			}
			Log.Warning(string.Format("Device name for flag '{0}' is unknown", _deviceId));
			return string.Empty;
		}

		// Token: 0x0400A248 RID: 41544
		public const string StandaloneWindows = "Windows";

		// Token: 0x0400A249 RID: 41545
		public const string StandaloneLinux = "Linux";

		// Token: 0x0400A24A RID: 41546
		public const string StandaloneOSX = "OSX";

		// Token: 0x0400A24B RID: 41547
		public const string PS5 = "PS5";

		// Token: 0x0400A24C RID: 41548
		public const string XBoxSeriesS = "XBoxSeriesS";

		// Token: 0x0400A24D RID: 41549
		public const string XBoxSeriesX = "XBoxSeriesX";
	}
}
