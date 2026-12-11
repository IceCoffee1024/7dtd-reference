using System;
using UnityEngine.Scripting;

// Token: 0x020002EA RID: 746
[Preserve]
public class DialogActionCompleteQuest : BaseDialogAction
{
	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06001568 RID: 5480 RVA: 0x0004700E File Offset: 0x0004520E
	public override BaseDialogAction.ActionTypes ActionType
	{
		get
		{
			return BaseDialogAction.ActionTypes.CompleteQuest;
		}
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x00080A44 File Offset: 0x0007EC44
	public override void PerformAction(EntityPlayer player)
	{
		if (base.ID != "")
		{
			Quest quest = player.QuestJournal.FindQuest(base.ID, (int)base.OwnerDialog.CurrentOwner.NPCInfo.QuestFaction);
			Convert.ToInt32(base.Value);
			if (quest != null && quest.Active)
			{
				QuestEventManager.Current.NPCInteracted(base.OwnerDialog.CurrentOwner);
				quest.RefreshQuestCompletion(QuestClass.CompletionTypes.TurnIn, null, true, null);
			}
		}
	}
}
