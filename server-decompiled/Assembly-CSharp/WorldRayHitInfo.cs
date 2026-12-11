using System;
using UnityEngine;

// Token: 0x0200133B RID: 4923
public class WorldRayHitInfo
{
	// Token: 0x06009B59 RID: 39769 RVA: 0x003AEAE0 File Offset: 0x003ACCE0
	public virtual void Clear()
	{
		this.ray = new Ray(Vector3.zero, Vector3.zero);
		this.bHitValid = false;
		this.tag = string.Empty;
		this.transform = null;
		this.lastBlockPos = Vector3i.zero;
		this.hit.Clear();
		this.fmcHit.Clear();
		this.hitCollider = null;
		this.hitTriangleIdx = 0;
	}

	// Token: 0x06009B5A RID: 39770 RVA: 0x003AEB4C File Offset: 0x003ACD4C
	public virtual void CopyFrom(WorldRayHitInfo _other)
	{
		this.ray = _other.ray;
		this.bHitValid = _other.bHitValid;
		this.tag = _other.tag;
		this.transform = _other.transform;
		this.lastBlockPos = _other.lastBlockPos;
		this.hit.CopyFrom(_other.hit);
		this.fmcHit.CopyFrom(_other.fmcHit);
		this.hitCollider = _other.hitCollider;
		this.hitTriangleIdx = _other.hitTriangleIdx;
	}

	// Token: 0x06009B5B RID: 39771 RVA: 0x003AEBD0 File Offset: 0x003ACDD0
	public virtual WorldRayHitInfo Clone()
	{
		return new WorldRayHitInfo
		{
			ray = this.ray,
			bHitValid = this.bHitValid,
			tag = this.tag,
			transform = this.transform,
			lastBlockPos = this.lastBlockPos,
			hit = this.hit.Clone(),
			fmcHit = this.fmcHit.Clone(),
			hitCollider = this.hitCollider,
			hitTriangleIdx = this.hitTriangleIdx
		};
	}

	// Token: 0x04007507 RID: 29959
	public Ray ray;

	// Token: 0x04007508 RID: 29960
	public bool bHitValid;

	// Token: 0x04007509 RID: 29961
	public string tag;

	// Token: 0x0400750A RID: 29962
	public Transform transform;

	// Token: 0x0400750B RID: 29963
	public HitInfoDetails hit;

	// Token: 0x0400750C RID: 29964
	public HitInfoDetails fmcHit;

	// Token: 0x0400750D RID: 29965
	public Vector3i lastBlockPos;

	// Token: 0x0400750E RID: 29966
	public Collider hitCollider;

	// Token: 0x0400750F RID: 29967
	public int hitTriangleIdx;
}
