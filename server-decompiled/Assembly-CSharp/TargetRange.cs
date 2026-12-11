using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006B0 RID: 1712
[Preserve]
public class TargetRange : TargetedCompareRequirementBase
{
	// Token: 0x060035F0 RID: 13808 RVA: 0x00163264 File Offset: 0x00161464
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (_params.ItemValue.IsEmpty())
		{
			return false;
		}
		if (!(_params.Self != null) || !(_params.Other != null))
		{
			return false;
		}
		if (!(_params.Self != _params.Other))
		{
			return false;
		}
		if (this.invert)
		{
			return !RequirementBase.compareValues(_params.Self.GetDistance(_params.Other), this.operation, this.value);
		}
		return RequirementBase.compareValues(_params.Self.GetDistance(_params.Other), this.operation, this.value);
	}

	// Token: 0x060035F1 RID: 13809 RVA: 0x0016330E File Offset: 0x0016150E
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("TargetRange: {0}{1} {2}", this.invert ? "NOT " : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}
}
