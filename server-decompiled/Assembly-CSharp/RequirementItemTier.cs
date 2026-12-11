using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000693 RID: 1683
[Preserve]
public class RequirementItemTier : RequirementBase
{
	// Token: 0x06003597 RID: 13719 RVA: 0x00161F90 File Offset: 0x00160190
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (_params.ItemValue == null)
		{
			return false;
		}
		if (!this.invert)
		{
			return RequirementBase.compareValues((float)_params.ItemValue.Quality, this.operation, this.value);
		}
		return !RequirementBase.compareValues((float)_params.ItemValue.Quality, this.operation, this.value);
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x00161FF8 File Offset: 0x001601F8
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Item tier {0}{1} {2}", this.invert ? "NOT " : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}
}
