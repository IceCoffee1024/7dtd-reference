using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006A4 RID: 1700
[Preserve]
public class IsBloodMoon : TargetedCompareRequirementBase
{
	// Token: 0x060035CF RID: 13775 RVA: 0x00162B5F File Offset: 0x00160D5F
	public override bool IsValid(MinEventParams _params)
	{
		return base.IsValid(_params) && (SkyManager.IsBloodMoonVisible() ^ this.invert);
	}

	// Token: 0x060035D0 RID: 13776 RVA: 0x00162B78 File Offset: 0x00160D78
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} blood moon", this.invert ? "NOT " : ""));
	}
}
