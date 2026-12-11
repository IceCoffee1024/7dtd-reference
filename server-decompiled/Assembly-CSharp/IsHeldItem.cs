using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000688 RID: 1672
[Preserve]
public class IsHeldItem : TargetedCompareRequirementBase
{
	// Token: 0x06003572 RID: 13682 RVA: 0x00161650 File Offset: 0x0015F850
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		bool flag = this.target.inventory.holdingItemStack.itemValue == _params.ItemValue;
		if (!this.invert)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x06003573 RID: 13683 RVA: 0x00161694 File Offset: 0x0015F894
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} Held Item", this.invert ? "NOT " : ""));
	}
}
