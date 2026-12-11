using System;
using System.Collections.Generic;

// Token: 0x02000696 RID: 1686
public class NPCIsAlert : TargetedCompareRequirementBase
{
	// Token: 0x060035A2 RID: 13730 RVA: 0x001622DE File Offset: 0x001604DE
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.target.IsAlive())
		{
			return false;
		}
		if (this.invert)
		{
			return !this.target.IsAlert;
		}
		return this.target.IsAlert;
	}

	// Token: 0x060035A3 RID: 13731 RVA: 0x0016231C File Offset: 0x0016051C
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Entity {0}Alert", this.invert ? "NOT " : ""));
	}
}
