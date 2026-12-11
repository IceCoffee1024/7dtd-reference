using System;
using UnityEngine;

// Token: 0x020009FE RID: 2558
public class SharedQuestEntry
{
	// Token: 0x1700082C RID: 2092
	// (get) Token: 0x06004BC3 RID: 19395 RVA: 0x001D93A7 File Offset: 0x001D75A7
	public QuestClass QuestClass
	{
		get
		{
			return QuestClass.GetQuest(this.QuestID);
		}
	}

	// Token: 0x06004BC4 RID: 19396 RVA: 0x001D93B4 File Offset: 0x001D75B4
	public SharedQuestEntry(string questUniqueId, int questCode, string questID, string poiName, Vector3 position, Vector3 size, Vector3 returnPos, int sharedByPlayerID, int questGiverID, QuestJournal questJournal, Quest quest)
	{
		this.QuestUniqueId = questUniqueId;
		this.QuestCode = questCode;
		this.QuestID = questID;
		this.POIName = poiName;
		this.Position = position;
		this.Size = size;
		this.ReturnPos = returnPos;
		this.SharedByPlayerID = sharedByPlayerID;
		this.QuestGiverID = questGiverID;
		this.Quest = ((quest == null) ? QuestClass.CreateQuest(questID) : quest.Clone());
		this.Quest.OwnerJournal = questJournal;
		this.Quest.SetupSharedQuest();
		this.Quest.SharedOwnerID = sharedByPlayerID;
		this.Quest.QuestGiverID = questGiverID;
		this.Quest.QuestUniqueId = questUniqueId;
		this.Quest.QuestCode = questCode;
		this.Quest.AddSharedLocation(position, size);
		this.Quest.DataVariables.TryAdd("POIName", Localization.Get(poiName, false, null));
		this.Quest.DataVariables.TryAdd("POINameKey", poiName);
	}

	// Token: 0x06004BC5 RID: 19397 RVA: 0x001D94C4 File Offset: 0x001D76C4
	public SharedQuestEntry Clone()
	{
		return new SharedQuestEntry(this.QuestUniqueId, this.QuestCode, this.QuestID, this.POIName, this.Position, this.Size, this.ReturnPos, this.SharedByPlayerID, this.QuestGiverID, this.Quest.OwnerJournal, this.Quest);
	}

	// Token: 0x04003BCB RID: 15307
	public string QuestUniqueId;

	// Token: 0x04003BCC RID: 15308
	public int QuestCode;

	// Token: 0x04003BCD RID: 15309
	public string QuestID;

	// Token: 0x04003BCE RID: 15310
	public string POIName;

	// Token: 0x04003BCF RID: 15311
	public Vector3 Position;

	// Token: 0x04003BD0 RID: 15312
	public Vector3 Size;

	// Token: 0x04003BD1 RID: 15313
	public Vector3 ReturnPos;

	// Token: 0x04003BD2 RID: 15314
	public int SharedByPlayerID = -1;

	// Token: 0x04003BD3 RID: 15315
	public int QuestGiverID = -1;

	// Token: 0x04003BD4 RID: 15316
	public Quest Quest;
}
