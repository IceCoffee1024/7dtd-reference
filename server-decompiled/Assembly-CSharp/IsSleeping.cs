using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006A9 RID: 1705
[Preserve]
public class IsSleeping : TargetedCompareRequirementBase
{
	// Token: 0x060035DD RID: 13789 RVA: 0x00162DFC File Offset: 0x00160FFC
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		EntityEnemy entityEnemy = this.target as EntityEnemy;
		if (entityEnemy == null)
		{
			return false;
		}
		if (!this.invert)
		{
			return entityEnemy.IsSleeping;
		}
		return !entityEnemy.IsSleeping;
	}

	// Token: 0x060035DE RID: 13790 RVA: 0x00162E43 File Offset: 0x00161043
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("{0}sleeping", this.invert ? "NOT " : ""));
	}
}
