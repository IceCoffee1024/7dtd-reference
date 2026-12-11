using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200069A RID: 1690
[Preserve]
public class PlayerLevel : TargetedCompareRequirementBase
{
	// Token: 0x060035AE RID: 13742 RVA: 0x00162460 File Offset: 0x00160660
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (this.target.Progression == null)
		{
			return false;
		}
		int level = this.target.Progression.GetLevel();
		if (this.invert)
		{
			return !RequirementBase.compareValues((float)level, this.operation, this.value);
		}
		return RequirementBase.compareValues((float)level, this.operation, this.value);
	}

	// Token: 0x060035AF RID: 13743 RVA: 0x001624CA File Offset: 0x001606CA
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Player level {0} {1} {2}", this.invert ? "NOT" : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}
}
