using System;
using UnityEngine.Scripting;

// Token: 0x020006A8 RID: 1704
[Preserve]
public class HoldingItemBroken : TargetedCompareRequirementBase
{
	// Token: 0x060035DB RID: 13787 RVA: 0x00162DA4 File Offset: 0x00160FA4
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (this.target == null)
		{
			return false;
		}
		bool flag = this.target.inventory.holdingItemItemValue.PercentUsesLeft <= 0f;
		if (!this.invert)
		{
			return flag;
		}
		return !flag;
	}
}
