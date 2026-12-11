using System;
using UnityEngine.Scripting;

// Token: 0x020006AB RID: 1707
[Preserve]
public class IsSecondaryAttack : TargetedCompareRequirementBase
{
	// Token: 0x060035E2 RID: 13794 RVA: 0x00162F38 File Offset: 0x00161138
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (this.target == null || this.target.inventory.holdingItemItemValue.ItemClass.Actions[1] == null)
		{
			return false;
		}
		if (this.invert)
		{
			return !this.target.inventory.holdingItemItemValue.ItemClass.Actions[1].IsActionRunning(this.target.inventory.holdingItemData.actionData[1]);
		}
		return this.target.inventory.holdingItemItemValue.ItemClass.Actions[1].IsActionRunning(this.target.inventory.holdingItemData.actionData[1]);
	}
}
