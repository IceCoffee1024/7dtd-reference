using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x02000630 RID: 1584
[Preserve]
public class LootEntryRequirementQuestTags : BaseLootEntryRequirement
{
	// Token: 0x06003383 RID: 13187 RVA: 0x0014E0D4 File Offset: 0x0014C2D4
	public override void Init(XElement e)
	{
		base.Init(e);
		string text = "";
		if (e.ParseAttribute("quest_tags", ref text))
		{
			this.questTags = FastTags<TagGroup.Global>.Parse(text);
		}
	}

	// Token: 0x06003384 RID: 13188 RVA: 0x0014E10E File Offset: 0x0014C30E
	public override bool CheckRequirement(EntityPlayer player)
	{
		return player.QuestJournal.ActiveQuest != null && player.QuestJournal.ActiveQuest.QuestTags.Test_AnySet(this.questTags);
	}

	// Token: 0x040028FA RID: 10490
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global> questTags;
}
