using System;

namespace Platform.EOS
{
	// Token: 0x02001D7B RID: 7547
	public static class NetworkCommonEos
	{
		// Token: 0x0400A89A RID: 43162
		public const int MaxUsedPacketSize = 1120;

		// Token: 0x02001D7C RID: 7548
		public enum ESteamNetChannels : byte
		{
			// Token: 0x0400A89C RID: 43164
			NetpackageChannel0,
			// Token: 0x0400A89D RID: 43165
			NetpackageChannel1,
			// Token: 0x0400A89E RID: 43166
			Authentication = 50,
			// Token: 0x0400A89F RID: 43167
			Ping = 60
		}

		// Token: 0x02001D7D RID: 7549
		public readonly struct SendInfo
		{
			// Token: 0x0600DF63 RID: 57187 RVA: 0x004F726E File Offset: 0x004F546E
			public SendInfo(ClientInfo _clientInfo, ArrayListMP<byte> _data)
			{
				this.Recipient = _clientInfo;
				this.Data = _data;
			}

			// Token: 0x0400A8A0 RID: 43168
			public readonly ClientInfo Recipient;

			// Token: 0x0400A8A1 RID: 43169
			public readonly ArrayListMP<byte> Data;
		}
	}
}
