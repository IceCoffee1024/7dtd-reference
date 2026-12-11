using System;
using System.Collections.Generic;
using MusicUtils.Enums;

// Token: 0x020008B8 RID: 2232
public class NPCInfo
{
	// Token: 0x170006D6 RID: 1750
	// (get) Token: 0x0600402E RID: 16430 RVA: 0x00193AA4 File Offset: 0x00191CA4
	public List<QuestEntry> Quests
	{
		get
		{
			QuestList quest = QuestList.GetQuest(this.QuestListName);
			if (quest != null)
			{
				return quest.Quests;
			}
			return null;
		}
	}

	// Token: 0x06004030 RID: 16432 RVA: 0x00193AED File Offset: 0x00191CED
	public static void InitStatic()
	{
		NPCInfo.npcInfoList = new Dictionary<string, NPCInfo>();
	}

	// Token: 0x06004031 RID: 16433 RVA: 0x00193AF9 File Offset: 0x00191CF9
	public void Init()
	{
		NPCInfo.npcInfoList[this.Id] = this;
	}

	// Token: 0x06004032 RID: 16434 RVA: 0x00193B0C File Offset: 0x00191D0C
	public static void Cleanup()
	{
		NPCInfo.npcInfoList = null;
	}

	// Token: 0x04003406 RID: 13318
	public static Dictionary<string, NPCInfo> npcInfoList;

	// Token: 0x04003407 RID: 13319
	public string Id;

	// Token: 0x04003408 RID: 13320
	public string Name;

	// Token: 0x04003409 RID: 13321
	public string Faction;

	// Token: 0x0400340A RID: 13322
	public string Portrait;

	// Token: 0x0400340B RID: 13323
	public string LocalizationID;

	// Token: 0x0400340C RID: 13324
	public string VoiceSet = "";

	// Token: 0x0400340D RID: 13325
	public NPCInfo.StanceTypes CurrentStance;

	// Token: 0x0400340E RID: 13326
	public SectionType DmsSectionType;

	// Token: 0x0400340F RID: 13327
	public byte QuestFaction;

	// Token: 0x04003410 RID: 13328
	public string QuestListName = "trader_quests";

	// Token: 0x04003411 RID: 13329
	public int TraderID = -1;

	// Token: 0x04003412 RID: 13330
	public string DialogID;

	// Token: 0x020008B9 RID: 2233
	public enum StanceTypes
	{
		// Token: 0x04003414 RID: 13332
		None,
		// Token: 0x04003415 RID: 13333
		Like,
		// Token: 0x04003416 RID: 13334
		Neutral,
		// Token: 0x04003417 RID: 13335
		Dislike
	}
}
