using System;
using UnityEngine.Scripting;

// Token: 0x02000680 RID: 1664
[Preserve]
public class IsLocalPlayer : TargetedCompareRequirementBase
{
	// Token: 0x0600355F RID: 13663 RVA: 0x0016129F File Offset: 0x0015F49F
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return this.target as EntityPlayerLocal != null;
		}
		return !(this.target as EntityPlayerLocal != null);
	}
}
