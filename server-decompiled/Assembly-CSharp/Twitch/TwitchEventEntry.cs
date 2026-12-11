using System;

namespace Twitch
{
	// Token: 0x020018A4 RID: 6308
	public class TwitchEventEntry : BaseTwitchEventEntry
	{
		// Token: 0x0600C209 RID: 49673 RVA: 0x00474699 File Offset: 0x00472899
		public override bool IsValid(int amount = -1, string name = "", TwitchSubEventEntry.SubTierTypes subTier = TwitchSubEventEntry.SubTierTypes.Any)
		{
			return (this.StartAmount == -1 || amount >= this.StartAmount) && (this.EndAmount == -1 || amount <= this.EndAmount);
		}

		// Token: 0x040091C8 RID: 37320
		public int StartAmount = -1;

		// Token: 0x040091C9 RID: 37321
		public int EndAmount = -1;
	}
}
