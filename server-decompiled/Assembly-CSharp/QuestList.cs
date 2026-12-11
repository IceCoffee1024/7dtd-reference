using System;
using System.Collections.Generic;

// Token: 0x020009FF RID: 2559
public class QuestList
{
	// Token: 0x1700082D RID: 2093
	// (get) Token: 0x06004BC6 RID: 19398 RVA: 0x001D951D File Offset: 0x001D771D
	// (set) Token: 0x06004BC7 RID: 19399 RVA: 0x001D9525 File Offset: 0x001D7725
	public string ID
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06004BC8 RID: 19400 RVA: 0x001D952E File Offset: 0x001D772E
	[PublicizedFrom(EAccessModifier.Private)]
	public QuestList(string id)
	{
		this.ID = id;
	}

	// Token: 0x06004BC9 RID: 19401 RVA: 0x001D9548 File Offset: 0x001D7748
	public static QuestList NewList(string id)
	{
		if (QuestList.s_QuestLists.ContainsKey(id))
		{
			return null;
		}
		QuestList questList = new QuestList(id.ToLower());
		QuestList.s_QuestLists[id] = questList;
		return questList;
	}

	// Token: 0x06004BCA RID: 19402 RVA: 0x001D957D File Offset: 0x001D777D
	[PublicizedFrom(EAccessModifier.Internal)]
	public static QuestList GetQuest(string questListID)
	{
		if (!QuestList.s_QuestLists.ContainsKey(questListID))
		{
			return null;
		}
		return QuestList.s_QuestLists[questListID];
	}

	// Token: 0x04003BD5 RID: 15317
	public static Dictionary<string, QuestList> s_QuestLists = new CaseInsensitiveStringDictionary<QuestList>();

	// Token: 0x04003BD7 RID: 15319
	public List<QuestEntry> Quests = new List<QuestEntry>();
}
