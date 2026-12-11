using System;

namespace Twitch
{
	// Token: 0x020018AD RID: 6317
	public class TwitchLeaderboardEntry
	{
		// Token: 0x0600C243 RID: 49731 RVA: 0x0047560A File Offset: 0x0047380A
		public TwitchLeaderboardEntry(string username, string usercolor, int kills)
		{
			this.UserName = username;
			this.UserColor = ((usercolor == null) ? "FFFFFF" : usercolor);
			this.Kills = kills;
		}

		// Token: 0x04009207 RID: 37383
		public string UserName;

		// Token: 0x04009208 RID: 37384
		public string UserColor;

		// Token: 0x04009209 RID: 37385
		public int Kills;
	}
}
