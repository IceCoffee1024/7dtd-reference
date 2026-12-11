using System;
using UnityEngine;

// Token: 0x02000635 RID: 1589
public class MapObjectAnimal : MapObject
{
	// Token: 0x060033AB RID: 13227 RVA: 0x0014E6C2 File Offset: 0x0014C8C2
	public MapObjectAnimal(Entity _entity)
		: base(EnumMapObjectType.Entity, Vector3.zero, (long)_entity.entityId, _entity, false)
	{
	}

	// Token: 0x060033AC RID: 13228 RVA: 0x0014E6D9 File Offset: 0x0014C8D9
	public MapObjectAnimal(MapObjectAnimal _other)
		: base(EnumMapObjectType.Entity, _other.position, (long)_other.entity.entityId, _other.entity, false)
	{
	}

	// Token: 0x060033AD RID: 13229 RVA: 0x0014E6FC File Offset: 0x0014C8FC
	public override void RefreshData()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			if (!((EntityAlive)this.entity).IsAlive())
			{
				this.isTracked = false;
				return;
			}
			EntityPlayerLocal primaryPlayer = this.entity.world.GetPrimaryPlayer();
			if (primaryPlayer != null && EffectManager.GetValue(PassiveEffects.Tracking, null, 0f, primaryPlayer, null, this.entity.EntityTags, true, true, true, true, true, 1, true, false) > 0f)
			{
				this.isTracked = true;
				return;
			}
		}
		this.isTracked = false;
	}

	// Token: 0x060033AE RID: 13230 RVA: 0x0014E78B File Offset: 0x0014C98B
	public override bool IsOnCompass()
	{
		return this.isTracked;
	}

	// Token: 0x060033AF RID: 13231 RVA: 0x0014E793 File Offset: 0x0014C993
	public override string GetMapIcon()
	{
		if (!this.isTracked)
		{
			return this.entity.GetMapIcon();
		}
		return this.entity.GetTrackerIcon();
	}

	// Token: 0x060033B0 RID: 13232 RVA: 0x0014E7B4 File Offset: 0x0014C9B4
	public override string GetCompassIcon()
	{
		if (!this.isTracked)
		{
			return this.entity.GetCompassIcon();
		}
		return this.entity.GetTrackerIcon();
	}

	// Token: 0x060033B1 RID: 13233 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool NearbyCompassBlink()
	{
		return true;
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x0014E78B File Offset: 0x0014C98B
	public override bool IsMapIconEnabled()
	{
		return this.isTracked;
	}

	// Token: 0x060033B3 RID: 13235 RVA: 0x00040FBC File Offset: 0x0003F1BC
	public override float GetMaxCompassIconScale()
	{
		return 1f;
	}

	// Token: 0x060033B4 RID: 13236 RVA: 0x0014E7D5 File Offset: 0x0014C9D5
	public override float GetMinCompassIconScale()
	{
		return 0.6f;
	}

	// Token: 0x060033B5 RID: 13237 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool UseUpDownCompassIcons()
	{
		return false;
	}

	// Token: 0x060033B6 RID: 13238 RVA: 0x0014E7DC File Offset: 0x0014C9DC
	public override float GetMaxCompassDistance()
	{
		return 500f;
	}

	// Token: 0x060033B7 RID: 13239 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsShowName()
	{
		return false;
	}

	// Token: 0x04002918 RID: 10520
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isTracked;
}
