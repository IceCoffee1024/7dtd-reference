using System;
using System.Collections.Generic;

// Token: 0x02000A00 RID: 2560
public class QuestTierReward
{
	// Token: 0x06004BCC RID: 19404 RVA: 0x001D95A8 File Offset: 0x001D77A8
	public void GiveRewards(EntityPlayer player)
	{
		for (int i = 0; i < this.Rewards.Count; i++)
		{
			this.Rewards[i].GiveReward(player);
		}
	}

	// Token: 0x04003BD8 RID: 15320
	public int Tier;

	// Token: 0x04003BD9 RID: 15321
	public List<BaseReward> Rewards = new List<BaseReward>();
}
