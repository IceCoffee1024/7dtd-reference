using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000697 RID: 1687
[Preserve]
public class IsAlive : TargetedCompareRequirementBase
{
	// Token: 0x060035A5 RID: 13733 RVA: 0x00162343 File Offset: 0x00160543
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
			return !this.target.IsAlive();
		}
		return this.target.IsAlive();
	}

	// Token: 0x060035A6 RID: 13734 RVA: 0x00162382 File Offset: 0x00160582
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Entity {0}Alive", this.invert ? "NOT " : ""));
	}
}
