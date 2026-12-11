using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006A5 RID: 1701
[Preserve]
public class TimeOfDay : TargetedCompareRequirementBase
{
	// Token: 0x060035D2 RID: 13778 RVA: 0x00162BA0 File Offset: 0x00160DA0
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (!this.isSetup)
		{
			this.timeValue = GameUtils.DayTimeToWorldTime(1, (int)this.value / 100, (int)this.value % 100);
			this.isSetup = true;
		}
		ulong num = GameManager.Instance.World.worldTime % 24000UL;
		if (this.invert)
		{
			return !RequirementBase.compareValues(num, this.operation, this.timeValue);
		}
		return RequirementBase.compareValues(num, this.operation, this.timeValue);
	}

	// Token: 0x060035D3 RID: 13779 RVA: 0x00162C36 File Offset: 0x00160E36
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("time of day {0}{1} {2}", this.invert ? "NOT " : "", this.operation.ToStringCached<RequirementBase.OperationTypes>(), this.value.ToCultureInvariantString()));
	}

	// Token: 0x04002B75 RID: 11125
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isSetup;

	// Token: 0x04002B76 RID: 11126
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong timeValue;
}
