using System;

namespace Twitch
{
	// Token: 0x020018C2 RID: 6338
	public class TwitchMessageEntry
	{
		// Token: 0x0600C355 RID: 50005 RVA: 0x0047F51F File Offset: 0x0047D71F
		public TwitchMessageEntry(string msg, string sound)
		{
			this.Message = msg;
			this.Sound = sound;
		}

		// Token: 0x0400932A RID: 37674
		public string Message = "";

		// Token: 0x0400932B RID: 37675
		public string Sound = "";
	}
}
