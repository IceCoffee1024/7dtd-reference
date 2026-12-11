using System;
using UnityEngine.Scripting;

// Token: 0x02000981 RID: 2433
[Preserve]
public class QuestActionTrackQuest : BaseQuestAction
{
	// Token: 0x060046A4 RID: 18084 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetupAction()
	{
	}

	// Token: 0x060046A5 RID: 18085 RVA: 0x001C0C99 File Offset: 0x001BEE99
	public override void PerformAction(Quest ownerQuest)
	{
		ownerQuest.Tracked = true;
		ownerQuest.OwnerJournal.RefreshTracked();
	}

	// Token: 0x060046A6 RID: 18086 RVA: 0x001C0CB0 File Offset: 0x001BEEB0
	public override BaseQuestAction Clone()
	{
		QuestActionTrackQuest questActionTrackQuest = new QuestActionTrackQuest();
		base.CopyValues(questActionTrackQuest);
		return questActionTrackQuest;
	}
}
