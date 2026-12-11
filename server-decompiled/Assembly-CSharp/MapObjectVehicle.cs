using System;
using UnityEngine;

// Token: 0x02000643 RID: 1603
public class MapObjectVehicle : MapObject
{
	// Token: 0x06003433 RID: 13363 RVA: 0x0014E6C2 File Offset: 0x0014C8C2
	public MapObjectVehicle(Entity _entity)
		: base(EnumMapObjectType.Entity, Vector3.zero, (long)_entity.entityId, _entity, false)
	{
	}

	// Token: 0x06003434 RID: 13364 RVA: 0x0014E6D9 File Offset: 0x0014C8D9
	public MapObjectVehicle(MapObjectVehicle _other)
		: base(EnumMapObjectType.Entity, _other.position, (long)_other.entity.entityId, _other.entity, false)
	{
	}

	// Token: 0x06003435 RID: 13365 RVA: 0x0014EF79 File Offset: 0x0014D179
	public override bool IsOnCompass()
	{
		return !(this.entity as EntityVehicle).HasDriver;
	}

	// Token: 0x06003436 RID: 13366 RVA: 0x0014EF8E File Offset: 0x0014D18E
	public override string GetCompassIcon()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetMapIcon();
		}
		return null;
	}

	// Token: 0x06003437 RID: 13367 RVA: 0x0004E4CA File Offset: 0x0004C6CA
	public override Vector3 GetRotation()
	{
		return Vector3.zero;
	}
}
