using System;
using UnityEngine.Scripting;

// Token: 0x02000A09 RID: 2569
[Preserve]
public class RewardQuest : BaseReward
{
	// Token: 0x06004C22 RID: 19490 RVA: 0x001DAB7E File Offset: 0x001D8D7E
	public override void SetupReward()
	{
		base.Description = Localization.Get("RewardQuest_keyword", false, null);
		base.ValueText = QuestClass.GetQuest(base.ID).Name;
		base.Icon = "ui_game_symbol_quest";
	}

	// Token: 0x06004C23 RID: 19491 RVA: 0x001DABB4 File Offset: 0x001D8DB4
	public override void GiveReward(EntityPlayer player)
	{
		Quest quest = QuestClass.CreateQuest(base.ID);
		if (base.OwnerQuest != null)
		{
			quest.PreviousQuest = QuestClass.GetQuest(base.OwnerQuest.ID).Name;
		}
		player.QuestJournal.AddQuest(quest, Quest.QuestSource.QuestSystem, true);
	}

	// Token: 0x06004C24 RID: 19492 RVA: 0x001DAC00 File Offset: 0x001D8E00
	public override BaseReward Clone()
	{
		RewardQuest rewardQuest = new RewardQuest();
		base.CopyValues(rewardQuest);
		rewardQuest.IsChainQuest = this.IsChainQuest;
		return rewardQuest;
	}

	// Token: 0x06004C25 RID: 19493 RVA: 0x001DAC28 File Offset: 0x001D8E28
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(RewardQuest.PropQuest))
		{
			base.ID = properties.Values[RewardQuest.PropQuest];
		}
		if (properties.Values.ContainsKey(RewardQuest.PropChainQuest))
		{
			this.IsChainQuest = Convert.ToBoolean(properties.Values[RewardQuest.PropChainQuest]);
		}
	}

	// Token: 0x04003C0B RID: 15371
	public static string PropQuest = "quest";

	// Token: 0x04003C0C RID: 15372
	public static string PropChainQuest = "chainquest";

	// Token: 0x04003C0D RID: 15373
	public bool IsChainQuest = true;
}
