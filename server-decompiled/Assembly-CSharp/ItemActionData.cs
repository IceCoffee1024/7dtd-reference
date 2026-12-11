using System;
using UnityEngine.Scripting;

// Token: 0x020005AD RID: 1453
[Preserve]
public class ItemActionData
{
	// Token: 0x06002FCB RID: 12235 RVA: 0x00130AE8 File Offset: 0x0012ECE8
	public ItemActionData(ItemInventoryData _inventoryData, int _indexInEntityOfAction)
	{
		this.invData = _inventoryData;
		this.indexInEntityOfAction = _indexInEntityOfAction;
		this.ActionTags = FastTags<TagGroup.Global>.Parse((_indexInEntityOfAction == 0) ? "primary" : ((_indexInEntityOfAction == 1) ? "secondary" : "action2"));
		this.EventParms = new MinEventParams();
		this.hitInfo = new WorldRayHitInfo();
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void InitModelTransforms(ItemInventoryData _invData)
	{
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x00130B44 File Offset: 0x0012ED44
	public WorldRayHitInfo GetUpdatedHitInfo()
	{
		this.hitInfo.CopyFrom(Voxel.voxelRayHitInfo);
		return this.hitInfo;
	}

	// Token: 0x040024E2 RID: 9442
	public ItemInventoryData invData;

	// Token: 0x040024E3 RID: 9443
	public float lastUseTime;

	// Token: 0x040024E4 RID: 9444
	public int indexInEntityOfAction;

	// Token: 0x040024E5 RID: 9445
	public bool bWaitForRelease;

	// Token: 0x040024E6 RID: 9446
	public ItemActionAttack.AttackHitInfo attackDetails;

	// Token: 0x040024E7 RID: 9447
	public FastTags<TagGroup.Global> ActionTags;

	// Token: 0x040024E8 RID: 9448
	public bool HasExecuted;

	// Token: 0x040024E9 RID: 9449
	public bool uiOpenedByMe;

	// Token: 0x040024EA RID: 9450
	public MinEventParams EventParms;

	// Token: 0x040024EB RID: 9451
	public WorldRayHitInfo hitInfo;
}
