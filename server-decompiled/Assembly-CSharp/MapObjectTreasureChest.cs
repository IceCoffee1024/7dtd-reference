using System;
using UnityEngine;

// Token: 0x02000642 RID: 1602
public class MapObjectTreasureChest : MapObject
{
	// Token: 0x0600342B RID: 13355 RVA: 0x0014EF28 File Offset: 0x0014D128
	public MapObjectTreasureChest(Vector3 _position, int _questCode, int _defaultRadius)
		: base(EnumMapObjectType.TreasureChest, _position, (long)_questCode, null, false)
	{
		this.DefaultRadius = _defaultRadius;
	}

	// Token: 0x0600342C RID: 13356 RVA: 0x0014EF44 File Offset: 0x0014D144
	public override string GetMapIcon()
	{
		return "ui_game_symbol_treasure";
	}

	// Token: 0x0600342D RID: 13357 RVA: 0x0014EF44 File Offset: 0x0014D144
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_treasure";
	}

	// Token: 0x0600342E RID: 13358 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x0600342F RID: 13359 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCompassIconClamped()
	{
		return true;
	}

	// Token: 0x06003430 RID: 13360 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x06003431 RID: 13361 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x06003432 RID: 13362 RVA: 0x0014EF4B File Offset: 0x0014D14B
	public override Color GetMapIconColor()
	{
		if (this.IsSelected)
		{
			return new Color32(222, 206, 163, byte.MaxValue);
		}
		return Color.white;
	}

	// Token: 0x0400292B RID: 10539
	public bool IsSelected;

	// Token: 0x0400292C RID: 10540
	public int DefaultRadius = 1;
}
