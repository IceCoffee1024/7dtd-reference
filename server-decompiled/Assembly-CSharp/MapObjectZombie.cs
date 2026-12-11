using System;
using UnityEngine;

// Token: 0x02000646 RID: 1606
public class MapObjectZombie : MapObject
{
	// Token: 0x0600344D RID: 13389 RVA: 0x0014E6C2 File Offset: 0x0014C8C2
	public MapObjectZombie(Entity _entity)
		: base(EnumMapObjectType.Entity, Vector3.zero, (long)_entity.entityId, _entity, false)
	{
	}

	// Token: 0x0600344E RID: 13390 RVA: 0x0014E6D9 File Offset: 0x0014C8D9
	public MapObjectZombie(MapObjectZombie _other)
		: base(EnumMapObjectType.Entity, _other.position, (long)_other.entity.entityId, _other.entity, false)
	{
	}

	// Token: 0x0600344F RID: 13391 RVA: 0x0014F09A File Offset: 0x0014D29A
	public override void RefreshData()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			EntityAlive entityAlive = (EntityAlive)this.entity;
			this.entity.world.GetPrimaryPlayer();
		}
		this.trackingType = MapObjectZombie.TrackingTypes.None;
	}

	// Token: 0x06003450 RID: 13392 RVA: 0x0014F0D6 File Offset: 0x0014D2D6
	public override bool IsOnCompass()
	{
		return this.trackingType > MapObjectZombie.TrackingTypes.None;
	}

	// Token: 0x06003451 RID: 13393 RVA: 0x0014F0E1 File Offset: 0x0014D2E1
	public override string GetMapIcon()
	{
		if (this.trackingType != MapObjectZombie.TrackingTypes.Tracking)
		{
			return this.entity.GetMapIcon();
		}
		return this.entity.GetTrackerIcon();
	}

	// Token: 0x06003452 RID: 13394 RVA: 0x0014F103 File Offset: 0x0014D303
	public override string GetCompassIcon()
	{
		if (this.trackingType != MapObjectZombie.TrackingTypes.Tracking)
		{
			return this.entity.GetCompassIcon();
		}
		return this.entity.GetTrackerIcon();
	}

	// Token: 0x06003453 RID: 13395 RVA: 0x0014F125 File Offset: 0x0014D325
	public override bool UseUpDownCompassIcons()
	{
		return this.trackingType == MapObjectZombie.TrackingTypes.Quest;
	}

	// Token: 0x06003454 RID: 13396 RVA: 0x0014F125 File Offset: 0x0014D325
	public override bool IsCompassIconClamped()
	{
		return this.trackingType == MapObjectZombie.TrackingTypes.Quest;
	}

	// Token: 0x06003455 RID: 13397 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool NearbyCompassBlink()
	{
		return true;
	}

	// Token: 0x06003456 RID: 13398 RVA: 0x0014F130 File Offset: 0x0014D330
	public override bool IsMapIconEnabled()
	{
		return this.trackingType == MapObjectZombie.TrackingTypes.Tracking;
	}

	// Token: 0x06003457 RID: 13399 RVA: 0x00040FBC File Offset: 0x0003F1BC
	public override float GetMaxCompassIconScale()
	{
		return 1f;
	}

	// Token: 0x06003458 RID: 13400 RVA: 0x0014E7D5 File Offset: 0x0014C9D5
	public override float GetMinCompassIconScale()
	{
		return 0.6f;
	}

	// Token: 0x06003459 RID: 13401 RVA: 0x0014F13B File Offset: 0x0014D33B
	public override Color GetMapIconColor()
	{
		if (this.trackingType != MapObjectZombie.TrackingTypes.Quest)
		{
			return this.entity.GetMapIconColor();
		}
		return Color.red;
	}

	// Token: 0x0600345A RID: 13402 RVA: 0x0014F157 File Offset: 0x0014D357
	public override float GetMaxCompassDistance()
	{
		return (float)((this.trackingType == MapObjectZombie.TrackingTypes.Quest) ? 32 : 100);
	}

	// Token: 0x0600345B RID: 13403 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsShowName()
	{
		return false;
	}

	// Token: 0x04002931 RID: 10545
	[PublicizedFrom(EAccessModifier.Private)]
	public MapObjectZombie.TrackingTypes trackingType;

	// Token: 0x02000647 RID: 1607
	[PublicizedFrom(EAccessModifier.Private)]
	public enum TrackingTypes
	{
		// Token: 0x04002933 RID: 10547
		None,
		// Token: 0x04002934 RID: 10548
		Tracking,
		// Token: 0x04002935 RID: 10549
		Quest
	}
}
