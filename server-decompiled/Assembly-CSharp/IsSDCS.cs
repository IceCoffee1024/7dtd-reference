using System;
using UnityEngine.Scripting;

// Token: 0x02000683 RID: 1667
[Preserve]
public class IsSDCS : TargetedCompareRequirementBase
{
	// Token: 0x06003565 RID: 13669 RVA: 0x00161358 File Offset: 0x0015F558
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		EntityAlive target = this.target;
		bool flag = ((target != null) ? target.emodel : null) as EModelSDCS != null;
		if (!this.invert)
		{
			return flag;
		}
		return !flag;
	}
}
