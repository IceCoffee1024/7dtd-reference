using System;
using System.Globalization;
using UnityEngine.Scripting;

// Token: 0x02000A0D RID: 2573
[Preserve]
public class RewardSkillPoints : BaseReward
{
	// Token: 0x06004C37 RID: 19511 RVA: 0x001DAF6C File Offset: 0x001D916C
	public override void SetupReward()
	{
		string text = Localization.Get("RewardSkillPoint_keyword", false, null);
		base.Description = text;
		base.ValueText = string.Format("+{0}", base.Value);
		base.Icon = "ui_game_symbol_skills";
	}

	// Token: 0x06004C38 RID: 19512 RVA: 0x001DAFAE File Offset: 0x001D91AE
	public override void GiveReward(EntityPlayer player)
	{
		player.Progression.SkillPoints += StringParsers.ParseSInt32(base.Value, 0, -1, NumberStyles.Integer);
	}

	// Token: 0x06004C39 RID: 19513 RVA: 0x001DAFD0 File Offset: 0x001D91D0
	public override BaseReward Clone()
	{
		RewardSkillPoints rewardSkillPoints = new RewardSkillPoints();
		base.CopyValues(rewardSkillPoints);
		return rewardSkillPoints;
	}

	// Token: 0x06004C3A RID: 19514 RVA: 0x001DAFEB File Offset: 0x001D91EB
	public override string GetRewardText()
	{
		return string.Format("{0} {1}", base.Description, base.ValueText);
	}
}
