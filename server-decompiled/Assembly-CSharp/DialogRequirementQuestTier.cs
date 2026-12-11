using System;
using System.Globalization;
using UnityEngine.Scripting;

// Token: 0x020002FF RID: 767
[Preserve]
public class DialogRequirementQuestTier : BaseDialogRequirement
{
	// Token: 0x1700026C RID: 620
	// (get) Token: 0x060015C5 RID: 5573 RVA: 0x0004700E File Offset: 0x0004520E
	public override BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.QuestTier;
		}
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x00032197 File Offset: 0x00030397
	public override string GetRequiredDescription(EntityPlayer player)
	{
		return "";
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x00081C4C File Offset: 0x0007FE4C
	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		EntityTrader entityTrader = talkingTo as EntityTrader;
		if (entityTrader == null)
		{
			return false;
		}
		int num = StringParsers.ParseSInt32(base.Value, 0, -1, NumberStyles.Integer);
		if (player.QuestJournal.GetCurrentFactionTier(entityTrader.NPCInfo.QuestFaction, 0, false) < num)
		{
			return false;
		}
		for (int i = 0; i < entityTrader.activeQuests.Count; i++)
		{
			if ((int)entityTrader.activeQuests[i].QuestClass.DifficultyTier == num && entityTrader.activeQuests[i].QuestClass.UniqueKey == base.Tag)
			{
				return true;
			}
		}
		return false;
	}
}
