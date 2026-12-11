using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006AE RID: 1710
[Preserve]
public class IsIndoors : TargetedCompareRequirementBase
{
	// Token: 0x060035EA RID: 13802 RVA: 0x00163180 File Offset: 0x00161380
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return this.target.Stats.AmountEnclosed > 0f;
		}
		return this.target.Stats.AmountEnclosed <= 0f;
	}

	// Token: 0x060035EB RID: 13803 RVA: 0x001631D2 File Offset: 0x001613D2
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("{0}indoors", this.invert ? "NOT " : ""));
	}
}
