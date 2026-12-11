using System;
using UnityEngine.Scripting;

// Token: 0x02000707 RID: 1799
[Preserve]
public class MinEventActionResetHeldItem : MinEventActionTargetedBase
{
	// Token: 0x06003731 RID: 14129 RVA: 0x0016B56D File Offset: 0x0016976D
	public override void Execute(MinEventParams _params)
	{
		ItemActionData itemActionData = _params.ItemActionData;
		if (itemActionData == null)
		{
			return;
		}
		itemActionData.invData.item.OnHoldingReset(_params.ItemActionData.invData);
	}
}
