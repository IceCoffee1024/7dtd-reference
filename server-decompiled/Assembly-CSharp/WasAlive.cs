using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000698 RID: 1688
[Preserve]
public class WasAlive : TargetedCompareRequirementBase
{
	// Token: 0x060035A8 RID: 13736 RVA: 0x001623A9 File Offset: 0x001605A9
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!(this.target != null))
		{
			return false;
		}
		if (this.invert)
		{
			return !this.target.WasAlive();
		}
		return this.target.WasAlive();
	}

	// Token: 0x060035A9 RID: 13737 RVA: 0x001623E8 File Offset: 0x001605E8
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Entity Was {0}Alive", this.invert ? "NOT " : ""));
	}
}
