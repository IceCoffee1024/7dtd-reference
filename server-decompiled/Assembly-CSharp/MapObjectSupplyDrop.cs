using System;
using UnityEngine;

// Token: 0x02000641 RID: 1601
public class MapObjectSupplyDrop : MapObject
{
	// Token: 0x06003422 RID: 13346 RVA: 0x0014EF0C File Offset: 0x0014D10C
	public MapObjectSupplyDrop(Vector3 _position, long entityID)
		: base(EnumMapObjectType.SupplyDrop, _position, entityID, null, false)
	{
	}

	// Token: 0x06003423 RID: 13347 RVA: 0x0014EF1A File Offset: 0x0014D11A
	public override string GetMapIcon()
	{
		return "ui_game_symbol_airdrop";
	}

	// Token: 0x06003424 RID: 13348 RVA: 0x0014EF1A File Offset: 0x0014D11A
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_airdrop";
	}

	// Token: 0x06003425 RID: 13349 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x06003426 RID: 13350 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x06003427 RID: 13351 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x06003428 RID: 13352 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsShowName()
	{
		return false;
	}

	// Token: 0x06003429 RID: 13353 RVA: 0x0014EF21 File Offset: 0x0014D121
	public override float GetMaxCompassDistance()
	{
		return 4096f;
	}

	// Token: 0x0600342A RID: 13354 RVA: 0x0014EE4C File Offset: 0x0014D04C
	public override Color GetMapIconColor()
	{
		return new Color32(byte.MaxValue, 180, 0, byte.MaxValue);
	}
}
