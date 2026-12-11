using System;
using UnityEngine.Scripting;

// Token: 0x020006DC RID: 1756
[Preserve]
public class MinEventActionRemoveBuff : MinEventActionBuffModifierBase
{
	// Token: 0x06003691 RID: 13969 RVA: 0x00167A51 File Offset: 0x00165C51
	public override void Execute(MinEventParams _params)
	{
		base.Remove(_params);
	}
}
