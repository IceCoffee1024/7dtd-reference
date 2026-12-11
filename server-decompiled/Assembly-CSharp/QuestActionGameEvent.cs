using System;
using UnityEngine.Scripting;

// Token: 0x02000979 RID: 2425
[Preserve]
public class QuestActionGameEvent : BaseQuestAction
{
	// Token: 0x06004671 RID: 18033 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetupAction()
	{
	}

	// Token: 0x06004672 RID: 18034 RVA: 0x001C0180 File Offset: 0x001BE380
	public override void PerformAction(Quest ownerQuest)
	{
		GameEventManager.Current.HandleAction(this.ID, ownerQuest.OwnerJournal.OwnerPlayer, ownerQuest.OwnerJournal.OwnerPlayer, false, "", "", false, true, "", null);
	}

	// Token: 0x06004673 RID: 18035 RVA: 0x001C01C8 File Offset: 0x001BE3C8
	public override BaseQuestAction Clone()
	{
		QuestActionGameEvent questActionGameEvent = new QuestActionGameEvent();
		base.CopyValues(questActionGameEvent);
		return questActionGameEvent;
	}

	// Token: 0x06004674 RID: 18036 RVA: 0x001C01E3 File Offset: 0x001BE3E3
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(QuestActionGameEvent.PropEventName, ref this.ID);
	}

	// Token: 0x040038FC RID: 14588
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropEventName = "event";
}
