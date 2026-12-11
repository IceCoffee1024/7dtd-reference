using System;

namespace Twitch
{
	// Token: 0x020018E4 RID: 6372
	public class TwitchVoteRequirementIsNight : BaseTwitchVoteRequirement
	{
		// Token: 0x0600C42A RID: 50218 RVA: 0x0048421F File Offset: 0x0048241F
		public override bool CanPerform(EntityPlayer player)
		{
			if (!this.Invert)
			{
				return !GameManager.Instance.World.IsDaytime();
			}
			return GameManager.Instance.World.IsDaytime();
		}
	}
}
