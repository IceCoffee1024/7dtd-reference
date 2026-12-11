using System;
using UnityEngine.Scripting;

// Token: 0x020005AE RID: 1454
[Preserve]
public class ItemActionAttackData : ItemActionData
{
	// Token: 0x06002FCE RID: 12238 RVA: 0x00130B5C File Offset: 0x0012ED5C
	public ItemActionAttackData(ItemInventoryData _inventoryData, int _indexInEntityOfAction)
		: base(_inventoryData, _indexInEntityOfAction)
	{
		this.attackDetails = new ItemActionAttack.AttackHitInfo();
	}

	// Token: 0x040024EC RID: 9452
	public ItemActionAttackData.HitDelegate hitDelegate;

	// Token: 0x020005AF RID: 1455
	// (Invoke) Token: 0x06002FD0 RID: 12240
	public delegate WorldRayHitInfo HitDelegate(out float damageScale);
}
