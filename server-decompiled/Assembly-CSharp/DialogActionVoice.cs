using System;
using UnityEngine.Scripting;

// Token: 0x020002EC RID: 748
[Preserve]
public class DialogActionVoice : BaseDialogAction
{
	// Token: 0x17000256 RID: 598
	// (get) Token: 0x0600156E RID: 5486 RVA: 0x00080CE6 File Offset: 0x0007EEE6
	public override BaseDialogAction.ActionTypes ActionType
	{
		get
		{
			return BaseDialogAction.ActionTypes.Voice;
		}
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x00080CE9 File Offset: 0x0007EEE9
	public override void PerformAction(EntityPlayer player)
	{
		LocalPlayerUI.primaryUI.xui.Dialog.Respondent.PlayVoiceSetEntry(base.ID, player, true, true);
	}

	// Token: 0x04000E69 RID: 3689
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";
}
