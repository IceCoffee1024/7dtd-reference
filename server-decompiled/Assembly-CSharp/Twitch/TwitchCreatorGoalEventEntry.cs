using System;

namespace Twitch
{
	// Token: 0x020018A3 RID: 6307
	public class TwitchCreatorGoalEventEntry : BaseTwitchEventEntry
	{
		// Token: 0x0600C207 RID: 49671 RVA: 0x00474670 File Offset: 0x00472870
		public override bool IsValid(int amount = -1, string name = "", TwitchSubEventEntry.SubTierTypes subTier = TwitchSubEventEntry.SubTierTypes.Any)
		{
			return name == this.GoalType;
		}

		// Token: 0x040091C5 RID: 37317
		public string GoalType = "Subs";

		// Token: 0x040091C6 RID: 37318
		public int RewardAmount = 100;

		// Token: 0x040091C7 RID: 37319
		public TwitchAction.PointTypes RewardType;
	}
}
