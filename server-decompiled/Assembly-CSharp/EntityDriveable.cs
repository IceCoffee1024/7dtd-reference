using System;
using UnityEngine.Scripting;

// Token: 0x0200049F RID: 1183
[Preserve]
public class EntityDriveable : EntityVehicle
{
	// Token: 0x06002465 RID: 9317 RVA: 0x000DF0BB File Offset: 0x000DD2BB
	public override void Init(int _entityClass, EntityInstanceAssets _assets, EModelInstanceAssets _eModelAssets)
	{
		base.Init(_entityClass, _assets, _eModelAssets);
		if (this.nativeCollider != null)
		{
			this.nativeCollider.enabled = true;
		}
	}
}
