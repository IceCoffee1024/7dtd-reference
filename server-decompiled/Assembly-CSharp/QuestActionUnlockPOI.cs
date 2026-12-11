using System;
using UnityEngine.Scripting;

// Token: 0x02000983 RID: 2435
[Preserve]
public class QuestActionUnlockPOI : BaseQuestAction
{
	// Token: 0x060046AC RID: 18092 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetupAction()
	{
	}

	// Token: 0x060046AD RID: 18093 RVA: 0x001C0E13 File Offset: 0x001BF013
	public override void PerformAction(Quest ownerQuest)
	{
		ownerQuest.HandleUnlockPOI(null);
	}

	// Token: 0x060046AE RID: 18094 RVA: 0x001C0E1C File Offset: 0x001BF01C
	public override BaseQuestAction Clone()
	{
		QuestActionUnlockPOI questActionUnlockPOI = new QuestActionUnlockPOI();
		base.CopyValues(questActionUnlockPOI);
		return questActionUnlockPOI;
	}
}
