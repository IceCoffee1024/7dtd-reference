using System;

namespace Twitch
{
	// Token: 0x020018D5 RID: 6357
	public class TwitchVotePreset
	{
		// Token: 0x040093DB RID: 37851
		public string Name;

		// Token: 0x040093DC RID: 37852
		public bool IsDefault;

		// Token: 0x040093DD RID: 37853
		public bool IsEmpty;

		// Token: 0x040093DE RID: 37854
		public string Title;

		// Token: 0x040093DF RID: 37855
		public string Description;

		// Token: 0x040093E0 RID: 37856
		public TwitchVotingManager.BossVoteSettings BossVoteSetting = TwitchVotingManager.BossVoteSettings.Standard;
	}
}
