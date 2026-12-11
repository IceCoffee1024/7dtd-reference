using System;
using UnityEngine.Scripting;

// Token: 0x020004C9 RID: 1225
[Preserve]
public class QuestEntry
{
	// Token: 0x060026A6 RID: 9894 RVA: 0x000EC6B4 File Offset: 0x000EA8B4
	public QuestEntry(string questID, float prob, int startStage, int endStage, string cvar)
	{
		this.QuestID = questID;
		this.Prob = prob;
		this.StartStage = startStage;
		this.EndStage = endStage;
		this.QuestClass = QuestClass.GetQuest(this.QuestID);
		if (cvar != "")
		{
			this.CVar = cvar.Split(',', StringSplitOptions.None);
		}
	}

	// Token: 0x060026A7 RID: 9895 RVA: 0x000EC72C File Offset: 0x000EA92C
	public bool CheckRequirement(EntityPlayer player)
	{
		if (!QuestJournal.BuriedQuestsEnabled && this.QuestClass.FilterTags.Test_AnySet(QuestEntry.buriedTag))
		{
			return false;
		}
		if (!QuestJournal.POIQuestsEnabled && this.QuestClass.FilterTags.Test_AnySet(QuestEntry.poiTag))
		{
			return false;
		}
		if (this.CVar == null)
		{
			return true;
		}
		for (int i = 0; i < this.CVar.Length; i++)
		{
			if (player.Buffs.GetCustomVar(this.CVar[i]) == 0f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04001CAB RID: 7339
	public float Prob = 1f;

	// Token: 0x04001CAC RID: 7340
	public int StartStage = -1;

	// Token: 0x04001CAD RID: 7341
	public int EndStage = -1;

	// Token: 0x04001CAE RID: 7342
	public string QuestID;

	// Token: 0x04001CAF RID: 7343
	public QuestClass QuestClass;

	// Token: 0x04001CB0 RID: 7344
	public string[] CVar;

	// Token: 0x04001CB1 RID: 7345
	public static FastTags<TagGroup.Global> buriedTag = FastTags<TagGroup.Global>.Parse("buried");

	// Token: 0x04001CB2 RID: 7346
	public static FastTags<TagGroup.Global> poiTag = FastTags<TagGroup.Global>.Parse("poi");
}
