using System;
using UnityEngine;

// Token: 0x02000638 RID: 1592
public class MapObjectHiddenCache : MapObject
{
	// Token: 0x060033CE RID: 13262 RVA: 0x0014E96C File Offset: 0x0014CB6C
	public MapObjectHiddenCache(Vector3 _position)
		: base(EnumMapObjectType.HiddenCache, _position, (long)(++MapObjectHiddenCache.newID), null, false)
	{
	}

	// Token: 0x060033CF RID: 13263 RVA: 0x0014E92D File Offset: 0x0014CB2D
	public override string GetMapIcon()
	{
		return "ui_game_symbol_fetch_loot";
	}

	// Token: 0x060033D0 RID: 13264 RVA: 0x0014E92D File Offset: 0x0014CB2D
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_fetch_loot";
	}

	// Token: 0x060033D1 RID: 13265 RVA: 0x0014E934 File Offset: 0x0014CB34
	public override string GetCompassDownIcon()
	{
		return "ui_game_symbol_fetch_loot_down";
	}

	// Token: 0x060033D2 RID: 13266 RVA: 0x0014E93B File Offset: 0x0014CB3B
	public override string GetCompassUpIcon()
	{
		return "ui_game_symbol_fetch_loot_up";
	}

	// Token: 0x060033D3 RID: 13267 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool UseUpDownCompassIcons()
	{
		return false;
	}

	// Token: 0x060033D4 RID: 13268 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x060033D5 RID: 13269 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCompassIconClamped()
	{
		return true;
	}

	// Token: 0x060033D6 RID: 13270 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x060033D7 RID: 13271 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsMapIconEnabled()
	{
		return false;
	}

	// Token: 0x060033D8 RID: 13272 RVA: 0x0014E987 File Offset: 0x0014CB87
	public override Color GetMapIconColor()
	{
		if (this.IsSelected)
		{
			return new Color32(byte.MaxValue, 180, 0, byte.MaxValue);
		}
		return Color.white;
	}

	// Token: 0x0400291E RID: 10526
	public bool IsSelected;

	// Token: 0x0400291F RID: 10527
	[PublicizedFrom(EAccessModifier.Private)]
	public static int newID;
}
