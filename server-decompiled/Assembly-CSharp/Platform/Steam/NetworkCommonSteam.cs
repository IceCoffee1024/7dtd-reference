using System;
using Steamworks;

namespace Platform.Steam
{
	// Token: 0x02001D10 RID: 7440
	public static class NetworkCommonSteam
	{
		// Token: 0x02001D11 RID: 7441
		public enum ESteamNetChannels : byte
		{
			// Token: 0x0400A6EE RID: 42734
			NetpackageChannel0,
			// Token: 0x0400A6EF RID: 42735
			NetpackageChannel1,
			// Token: 0x0400A6F0 RID: 42736
			Authentication = 50,
			// Token: 0x0400A6F1 RID: 42737
			Ping = 60
		}

		// Token: 0x02001D12 RID: 7442
		public readonly struct SendInfo
		{
			// Token: 0x0600DC3A RID: 56378 RVA: 0x004EB546 File Offset: 0x004E9746
			public SendInfo(CSteamID _recipient, ArrayListMP<byte> _data)
			{
				this.Recipient = _recipient;
				this.Data = _data;
			}

			// Token: 0x0400A6F2 RID: 42738
			public readonly CSteamID Recipient;

			// Token: 0x0400A6F3 RID: 42739
			public readonly ArrayListMP<byte> Data;
		}
	}
}
