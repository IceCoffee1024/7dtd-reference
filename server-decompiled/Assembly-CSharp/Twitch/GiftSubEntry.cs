using System;

namespace Twitch
{
	// Token: 0x020018D0 RID: 6352
	public class GiftSubEntry
	{
		// Token: 0x0600C3B7 RID: 50103 RVA: 0x004816D0 File Offset: 0x0047F8D0
		public GiftSubEntry(string userName, int userID, TwitchSubEventEntry.SubTierTypes tier, int subCount)
		{
			this.UserName = userName;
			this.UserID = userID;
			this.TimeRemaining = 1f;
			this.SubCount = subCount;
			this.Tier = tier;
		}

		// Token: 0x0600C3B8 RID: 50104 RVA: 0x0048172F File Offset: 0x0047F92F
		public void AddSub()
		{
			this.SubCount++;
			this.TimeRemaining = 1f;
		}

		// Token: 0x0600C3B9 RID: 50105 RVA: 0x0048174A File Offset: 0x0047F94A
		public bool Update(float deltaTime)
		{
			this.TimeRemaining -= deltaTime;
			return this.TimeRemaining <= 0f;
		}

		// Token: 0x0400938B RID: 37771
		public float TimeRemaining = 1f;

		// Token: 0x0400938C RID: 37772
		public string UserName = "";

		// Token: 0x0400938D RID: 37773
		public int UserID = -1;

		// Token: 0x0400938E RID: 37774
		public int SubCount;

		// Token: 0x0400938F RID: 37775
		public TwitchSubEventEntry.SubTierTypes Tier = TwitchSubEventEntry.SubTierTypes.Tier1;
	}
}
