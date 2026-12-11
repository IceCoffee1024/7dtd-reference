using System;

namespace Twitch
{
	// Token: 0x020018A8 RID: 6312
	public class TwitchSubEventEntry : TwitchEventEntry
	{
		// Token: 0x0600C22E RID: 49710 RVA: 0x00474D7C File Offset: 0x00472F7C
		public TwitchSubEventEntry()
		{
			this.RewardsBitPot = true;
		}

		// Token: 0x0600C22F RID: 49711 RVA: 0x00474D8B File Offset: 0x00472F8B
		public override bool IsValid(int amount = -1, string name = "", TwitchSubEventEntry.SubTierTypes subTier = TwitchSubEventEntry.SubTierTypes.Any)
		{
			return (this.StartAmount == -1 || amount >= this.StartAmount) && (this.EndAmount == -1 || amount <= this.EndAmount) && (this.SubTier == TwitchSubEventEntry.SubTierTypes.Any || this.SubTier == subTier);
		}

		// Token: 0x0600C230 RID: 49712 RVA: 0x00474DC6 File Offset: 0x00472FC6
		public override string Description(TwitchEventActionEntry entry)
		{
			return this.EventTitle;
		}

		// Token: 0x0600C231 RID: 49713 RVA: 0x00474DCE File Offset: 0x00472FCE
		public static TwitchSubEventEntry.SubTierTypes GetSubTier(string subPlan)
		{
			if (subPlan == "1000")
			{
				return TwitchSubEventEntry.SubTierTypes.Tier1;
			}
			if (subPlan == "2000")
			{
				return TwitchSubEventEntry.SubTierTypes.Tier2;
			}
			if (!(subPlan == "3000"))
			{
				return TwitchSubEventEntry.SubTierTypes.Prime;
			}
			return TwitchSubEventEntry.SubTierTypes.Tier3;
		}

		// Token: 0x040091DE RID: 37342
		public TwitchSubEventEntry.SubTierTypes SubTier;

		// Token: 0x020018A9 RID: 6313
		public enum SubTierTypes
		{
			// Token: 0x040091E0 RID: 37344
			Any,
			// Token: 0x040091E1 RID: 37345
			Prime,
			// Token: 0x040091E2 RID: 37346
			Tier1,
			// Token: 0x040091E3 RID: 37347
			Tier2,
			// Token: 0x040091E4 RID: 37348
			Tier3
		}
	}
}
