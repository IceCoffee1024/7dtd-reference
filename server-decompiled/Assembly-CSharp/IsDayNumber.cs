using System;
using UnityEngine.Scripting;

// Token: 0x020006A6 RID: 1702
[Preserve]
public class IsDayNumber : TargetedCompareRequirementBase
{
	// Token: 0x060035D5 RID: 13781 RVA: 0x00162C74 File Offset: 0x00160E74
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		int num = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
		if (this.invert)
		{
			return !RequirementBase.compareValues((float)num, this.operation, this.value);
		}
		return RequirementBase.compareValues((float)num, this.operation, this.value);
	}
}
