using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200067E RID: 1662
[Preserve]
public class IsMale : TargetedCompareRequirementBase
{
	// Token: 0x0600355A RID: 13658 RVA: 0x001611E5 File Offset: 0x0015F3E5
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return this.target.IsMale;
		}
		return !this.target.IsMale;
	}

	// Token: 0x0600355B RID: 13659 RVA: 0x00161214 File Offset: 0x0015F414
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0}Male", this.invert ? "NOT " : ""));
	}
}
