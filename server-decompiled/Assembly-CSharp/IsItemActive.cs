using System;
using UnityEngine.Scripting;

// Token: 0x02000684 RID: 1668
[Preserve]
public class IsItemActive : TargetedCompareRequirementBase
{
	// Token: 0x06003567 RID: 13671 RVA: 0x0016139C File Offset: 0x0015F59C
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (_params.ItemValue == null)
		{
			return false;
		}
		if (_params.ItemValue.Activated)
		{
			return !this.invert;
		}
		return this.invert;
	}
}
