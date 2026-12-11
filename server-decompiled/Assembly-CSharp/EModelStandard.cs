using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000520 RID: 1312
[Preserve]
public class EModelStandard : EModelBase
{
	// Token: 0x06002B00 RID: 11008 RVA: 0x00110904 File Offset: 0x0010EB04
	public override void PostInit()
	{
		base.PostInit();
		Transform modelTransform = base.GetModelTransform();
		if (modelTransform)
		{
			base.SetColliderLayers(modelTransform, 0);
		}
	}
}
