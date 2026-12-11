using System;
using UnityEngine.Scripting;

// Token: 0x0200067F RID: 1663
[Preserve]
public class IsFPV : TargetedCompareRequirementBase
{
	// Token: 0x0600355D RID: 13661 RVA: 0x0016123C File Offset: 0x0015F43C
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!(this.target as EntityPlayerLocal != null))
		{
			return this.invert;
		}
		if (!this.invert)
		{
			return (this.target as EntityPlayerLocal).bFirstPersonView;
		}
		return !(this.target as EntityPlayerLocal).bFirstPersonView;
	}
}
