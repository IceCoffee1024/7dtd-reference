using System;
using System.Net;

namespace Platform.LAN
{
	// Token: 0x02001D4D RID: 7501
	public static class LANServerSearchConfig
	{
		// Token: 0x0400A7DF RID: 42975
		public static readonly IPAddress MulticastGroupIp = IPAddress.Parse("239.192.0.1");

		// Token: 0x0400A7E0 RID: 42976
		public const int DefaultPort = 11000;
	}
}
