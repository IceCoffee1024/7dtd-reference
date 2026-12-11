using System;
using UnityEngine.Scripting;

// Token: 0x020002E8 RID: 744
[Preserve]
public class DialogActionAddQuest : BaseDialogAction
{
	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06001563 RID: 5475 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override BaseDialogAction.ActionTypes ActionType
	{
		get
		{
			return BaseDialogAction.ActionTypes.AddQuest;
		}
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x00080914 File Offset: 0x0007EB14
	public override void PerformAction(EntityPlayer player)
	{
		if (this.Quest != null && this.Quest.QuestClass != null)
		{
			Quest quest = player.QuestJournal.FindNonSharedQuest(this.Quest.QuestCode);
			if (quest == null || !quest.Active)
			{
				LocalPlayerUI playerUI = LocalPlayerUI.GetUIForPlayer(player as EntityPlayerLocal);
				XUiC_QuestOfferWindow.OpenQuestOfferWindow(playerUI.xui, this.Quest, this.ListIndex, XUiC_QuestOfferWindow.OfferTypes.Dialog, playerUI.xui.Dialog.Respondent.entityId, delegate(EntityNPC npc)
				{
					playerUI.xui.Dialog.Respondent = npc;
					playerUI.xui.Dialog.ReturnStatement = ((DialogResponseQuest)this.Owner).LastStatementID;
				});
				return;
			}
			GameManager.ShowTooltip((EntityPlayerLocal)player, Localization.Get("questunavailable", false, null), false, false, 0f);
		}
	}

	// Token: 0x04000E54 RID: 3668
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";

	// Token: 0x04000E55 RID: 3669
	public Quest Quest;

	// Token: 0x04000E56 RID: 3670
	public int ListIndex;
}
