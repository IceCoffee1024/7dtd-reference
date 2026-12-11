using System;
using UnityEngine;

// Token: 0x02000644 RID: 1604
public class MapObjectVendingMachine : MapObject
{
	// Token: 0x06003438 RID: 13368 RVA: 0x0014EFB3 File Offset: 0x0014D1B3
	public MapObjectVendingMachine(Vector3 _position, Entity _entity)
		: base(EnumMapObjectType.VendingMachine, _position, (long)_entity.entityId, _entity, false)
	{
	}

	// Token: 0x06003439 RID: 13369 RVA: 0x0014EFC7 File Offset: 0x0014D1C7
	public override string GetMapIcon()
	{
		return "ui_game_symbol_vending";
	}

	// Token: 0x0600343A RID: 13370 RVA: 0x0014EFC7 File Offset: 0x0014D1C7
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_vending";
	}

	// Token: 0x0600343B RID: 13371 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x0600343C RID: 13372 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x0600343D RID: 13373 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x0600343E RID: 13374 RVA: 0x000BDC8F File Offset: 0x000BBE8F
	public override Color GetMapIconColor()
	{
		return Color.white;
	}
}
