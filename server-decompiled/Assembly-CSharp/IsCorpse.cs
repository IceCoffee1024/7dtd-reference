using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000699 RID: 1689
[Preserve]
public class IsCorpse : TargetedCompareRequirementBase
{
	// Token: 0x060035AB RID: 13739 RVA: 0x0016240F File Offset: 0x0016060F
	public override bool IsValid(MinEventParams _params)
	{
		if (base.IsValid(_params) && this.target.IsCorpse())
		{
			return !this.invert;
		}
		return this.invert;
	}

	// Token: 0x060035AC RID: 13740 RVA: 0x00162437 File Offset: 0x00160637
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Entity {0}IsCorpse", this.invert ? "NOT " : ""));
	}
}
