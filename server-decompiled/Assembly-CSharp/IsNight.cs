using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006A3 RID: 1699
[Preserve]
public class IsNight : TargetedCompareRequirementBase
{
	// Token: 0x060035CC RID: 13772 RVA: 0x00162B28 File Offset: 0x00160D28
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return !GameManager.Instance.World.IsDaytime();
		}
		return GameManager.Instance.World.IsDaytime();
	}

	// Token: 0x060035CD RID: 13773 RVA: 0x00162B01 File Offset: 0x00160D01
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} night time", this.invert ? "NOT " : ""));
	}
}
