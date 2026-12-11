using System;
using UnityEngine.Scripting;

// Token: 0x020005A0 RID: 1440
[Preserve]
public class ItemActionCancel : ItemAction
{
	// Token: 0x06002F73 RID: 12147 RVA: 0x0012C2BC File Offset: 0x0012A4BC
	public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)
	{
		if (_bReleased)
		{
			int num = 1 - _actionData.indexInEntityOfAction;
			if (_actionData.invData.actionData[num] != null)
			{
				_actionData.invData.item.Actions[num].CancelAction(_actionData.invData.actionData[num]);
			}
		}
	}
}
