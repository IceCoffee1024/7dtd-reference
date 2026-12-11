using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006B4 RID: 1716
[Preserve]
public class IsAttachedToEntity : TargetedCompareRequirementBase
{
	// Token: 0x060035FE RID: 13822 RVA: 0x001635A1 File Offset: 0x001617A1
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return this.target.AttachedToEntity != null;
		}
		return !(this.target.AttachedToEntity != null);
	}

	// Token: 0x060035FF RID: 13823 RVA: 0x001635DC File Offset: 0x001617DC
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0}Attached To Entity", this.invert ? "NOT " : ""));
	}
}
