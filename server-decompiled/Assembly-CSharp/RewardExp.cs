using System;
using UnityEngine.Scripting;

// Token: 0x02000A05 RID: 2565
[Preserve]
public class RewardExp : BaseReward
{
	// Token: 0x06004C01 RID: 19457 RVA: 0x001D9E31 File Offset: 0x001D8031
	public override void SetupReward()
	{
		base.Description = Localization.Get("RewardExp_keyword", false, null);
		this.SetupValueText();
		base.Icon = "ui_game_symbol_trophy";
	}

	// Token: 0x06004C02 RID: 19458 RVA: 0x001D9E58 File Offset: 0x001D8058
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetupValueText()
	{
		float num = Convert.ToSingle(base.Value) * Progression.XPGain;
		if (num > 214748370f)
		{
			num = 214748370f;
		}
		base.ValueText = num.ToString("{0}");
	}

	// Token: 0x06004C03 RID: 19459 RVA: 0x001D9E98 File Offset: 0x001D8098
	public override void GiveReward(EntityPlayer player)
	{
		int num = Convert.ToInt32(base.Value);
		player.Progression.AddLevelExp(num, "_xpFromQuest", Progression.XPTypes.Quest, true, true, -1, null);
	}

	// Token: 0x06004C04 RID: 19460 RVA: 0x001D9EC8 File Offset: 0x001D80C8
	public override BaseReward Clone()
	{
		RewardExp rewardExp = new RewardExp();
		base.CopyValues(rewardExp);
		return rewardExp;
	}

	// Token: 0x06004C05 RID: 19461 RVA: 0x001D9EE3 File Offset: 0x001D80E3
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(RewardExp.PropExp))
		{
			base.Value = properties.Values[RewardExp.PropExp];
		}
	}

	// Token: 0x04003C05 RID: 15365
	public static string PropExp = "xp";

	// Token: 0x04003C06 RID: 15366
	[PublicizedFrom(EAccessModifier.Private)]
	public static FastTags<TagGroup.Global> questTag = FastTags<TagGroup.Global>.Parse("quest");
}
