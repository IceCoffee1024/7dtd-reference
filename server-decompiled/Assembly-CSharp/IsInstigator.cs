using System;
using UnityEngine.Scripting;

// Token: 0x02000681 RID: 1665
[Preserve]
public class IsInstigator : TargetedCompareRequirementBase
{
	// Token: 0x06003561 RID: 13665 RVA: 0x001612DA File Offset: 0x0015F4DA
	public override bool IsValid(MinEventParams _params)
	{
		return base.IsValid(_params) && this.invert != (this.target == _params.Instigator);
	}
}
