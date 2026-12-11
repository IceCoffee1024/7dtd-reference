using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006A2 RID: 1698
[Preserve]
public class IsDay : TargetedCompareRequirementBase
{
	// Token: 0x060035C9 RID: 13769 RVA: 0x00162ACA File Offset: 0x00160CCA
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return GameManager.Instance.World.IsDaytime();
		}
		return !GameManager.Instance.World.IsDaytime();
	}

	// Token: 0x060035CA RID: 13770 RVA: 0x00162B01 File Offset: 0x00160D01
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} night time", this.invert ? "NOT " : ""));
	}
}
