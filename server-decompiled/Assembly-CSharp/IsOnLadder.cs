using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006B5 RID: 1717
[Preserve]
public class IsOnLadder : TargetedCompareRequirementBase
{
	// Token: 0x06003601 RID: 13825 RVA: 0x00163603 File Offset: 0x00161803
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.invert)
		{
			return this.target.IsInElevator();
		}
		return !this.target.IsInElevator();
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x00163632 File Offset: 0x00161832
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} On Ladder", this.invert ? "NOT " : ""));
	}
}
