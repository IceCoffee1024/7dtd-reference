using System;

namespace Twitch
{
	// Token: 0x020018C0 RID: 6336
	public class TwitchEventActionEntry
	{
		// Token: 0x0600C352 RID: 50002 RVA: 0x0047F4E5 File Offset: 0x0047D6E5
		public bool HandleEvent(TwitchManager tm)
		{
			if (this.Event.HandleEvent(this.UserName, tm))
			{
				this.IsSent = true;
				return true;
			}
			return false;
		}

		// Token: 0x04009320 RID: 37664
		public string UserName;

		// Token: 0x04009321 RID: 37665
		public byte Tier;

		// Token: 0x04009322 RID: 37666
		public short Count;

		// Token: 0x04009323 RID: 37667
		public bool IsSent;

		// Token: 0x04009324 RID: 37668
		public bool IsRetry;

		// Token: 0x04009325 RID: 37669
		public bool ReadyForRemove;

		// Token: 0x04009326 RID: 37670
		public TwitchActionHistoryEntry HistoryEntry;

		// Token: 0x04009327 RID: 37671
		public BaseTwitchEventEntry Event;
	}
}
