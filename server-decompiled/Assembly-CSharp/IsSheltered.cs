using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006AF RID: 1711
[Preserve]
public class IsSheltered : TargetedCompareRequirementBase
{
	// Token: 0x060035ED RID: 13805 RVA: 0x001631FC File Offset: 0x001613FC
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		EntityPlayerLocal entityPlayerLocal = this.target as EntityPlayerLocal;
		return entityPlayerLocal != null && this.invert != entityPlayerLocal.shelterPercent > 0f;
	}

	// Token: 0x060035EE RID: 13806 RVA: 0x0016323D File Offset: 0x0016143D
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("{0}sheltered", this.invert ? "NOT " : ""));
	}
}
