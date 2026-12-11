using System;
using UnityEngine.Scripting;

// Token: 0x02000A07 RID: 2567
[Preserve]
public class RewardLevel : BaseReward
{
	// Token: 0x06004C12 RID: 19474 RVA: 0x001DA4DB File Offset: 0x001D86DB
	public override void SetupReward()
	{
		base.Description = string.Format("{0}", Localization.Get("RewardLevel_keyword", false, null));
		base.ValueText = base.Value;
		base.Icon = "ui_game_symbol_trophy";
	}

	// Token: 0x06004C13 RID: 19475 RVA: 0x001DA510 File Offset: 0x001D8710
	public override void GiveReward(EntityPlayer player)
	{
		int num = Convert.ToInt32(base.Value);
		float levelProgressPercentage = player.Progression.GetLevelProgressPercentage();
		for (int i = 0; i < num; i++)
		{
			player.Progression.AddLevelExp(player.Progression.ExpToNextLevel, "_xpOther", Progression.XPTypes.Other, true, true, -1, null);
		}
		player.Progression.AddLevelExp((int)(levelProgressPercentage * (float)player.Progression.GetExpForNextLevel()), "_xpOther", Progression.XPTypes.Other, true, true, -1, null);
	}

	// Token: 0x06004C14 RID: 19476 RVA: 0x001DA588 File Offset: 0x001D8788
	public override BaseReward Clone()
	{
		RewardLevel rewardLevel = new RewardLevel();
		base.CopyValues(rewardLevel);
		return rewardLevel;
	}
}
