using System;
using UnityEngine.Scripting;

// Token: 0x02000712 RID: 1810
[Preserve]
public class MinEventActionSetHeldItemJammed : MinEventActionBase
{
	// Token: 0x06003756 RID: 14166 RVA: 0x0016C328 File Offset: 0x0016A528
	public override void Execute(MinEventParams _params)
	{
		ItemValue itemValue = _params.ItemValue;
		if (itemValue != null && !itemValue.IsEmpty())
		{
			itemValue.SetMetadata(ItemActionRanged.scGunIsJammed, 1);
		}
	}
}
