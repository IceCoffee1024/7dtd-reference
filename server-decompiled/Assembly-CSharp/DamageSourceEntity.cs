using System;
using UnityEngine;

// Token: 0x0200054B RID: 1355
public class DamageSourceEntity : DamageSource
{
	// Token: 0x06002C53 RID: 11347 RVA: 0x001188BA File Offset: 0x00116ABA
	public DamageSourceEntity(EnumDamageSource _damageSource, EnumDamageTypes _damageType, int _damageSourceEntityId)
		: base(_damageSource, _damageType)
	{
		this.ownerEntityId = _damageSourceEntityId;
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x001188CB File Offset: 0x00116ACB
	public DamageSourceEntity(EnumDamageSource _damageSource, EnumDamageTypes _damageType, int _damageSourceEntityId, Vector3 _direction)
		: base(_damageSource, _damageType, _direction)
	{
		this.ownerEntityId = _damageSourceEntityId;
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x001188DE File Offset: 0x00116ADE
	public DamageSourceEntity(EnumDamageSource _damageSource, EnumDamageTypes _damageType, int _damageSourceEntityId, Vector3 _direction, string _hitTransformName, Vector3 _hitTransformPosition, Vector2 _uvHit)
		: this(_damageSource, _damageType, _damageSourceEntityId, _direction)
	{
		this.hitTransformName = _hitTransformName;
		this.hitTransformPosition = _hitTransformPosition;
		this.uvHit = _uvHit;
	}

	// Token: 0x06002C56 RID: 11350 RVA: 0x00118903 File Offset: 0x00116B03
	public override Vector3 getHitTransformPosition()
	{
		return this.hitTransformPosition;
	}

	// Token: 0x06002C57 RID: 11351 RVA: 0x0011890B File Offset: 0x00116B0B
	public override string getHitTransformName()
	{
		return this.hitTransformName;
	}

	// Token: 0x06002C58 RID: 11352 RVA: 0x00118913 File Offset: 0x00116B13
	public override Vector2 getUVHit()
	{
		return this.uvHit;
	}

	// Token: 0x0400220A RID: 8714
	public Vector2 uvHit;

	// Token: 0x0400220B RID: 8715
	public string hitTransformName;

	// Token: 0x0400220C RID: 8716
	public Vector3 hitTransformPosition;
}
