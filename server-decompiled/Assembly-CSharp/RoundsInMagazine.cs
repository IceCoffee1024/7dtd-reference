using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006AC RID: 1708
[Preserve]
public class RoundsInMagazine : TargetedCompareRequirementBase
{
	// Token: 0x060035E4 RID: 13796 RVA: 0x00163004 File Offset: 0x00161204
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (_params.ItemValue.IsEmpty() || !(_params.ItemValue.ItemClass.Actions[0] is ItemActionRanged))
		{
			return false;
		}
		if (this.invert)
		{
			return !RequirementBase.compareValues((float)_params.ItemValue.Meta, this.operation, this.value);
		}
		return RequirementBase.compareValues((float)_params.ItemValue.Meta, this.operation, this.value);
	}

	// Token: 0x060035E5 RID: 13797 RVA: 0x0016308A File Offset: 0x0016128A
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Rounds in Magazine: {0}{1} {2}", this.invert ? "NOT " : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}
}
