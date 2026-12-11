using System;
using UnityEngine;

// Token: 0x02000637 RID: 1591
public class MapObjectFetchItem : MapObject
{
	// Token: 0x060033C2 RID: 13250 RVA: 0x0014E912 File Offset: 0x0014CB12
	public MapObjectFetchItem(Vector3 _position)
		: base(EnumMapObjectType.FetchItem, _position, (long)(++MapObjectFetchItem.newID), null, false)
	{
	}

	// Token: 0x060033C3 RID: 13251 RVA: 0x0014E92D File Offset: 0x0014CB2D
	public override string GetMapIcon()
	{
		return "ui_game_symbol_fetch_loot";
	}

	// Token: 0x060033C4 RID: 13252 RVA: 0x0014E92D File Offset: 0x0014CB2D
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_fetch_loot";
	}

	// Token: 0x060033C5 RID: 13253 RVA: 0x0014E934 File Offset: 0x0014CB34
	public override string GetCompassDownIcon()
	{
		return "ui_game_symbol_fetch_loot_down";
	}

	// Token: 0x060033C6 RID: 13254 RVA: 0x0014E93B File Offset: 0x0014CB3B
	public override string GetCompassUpIcon()
	{
		return "ui_game_symbol_fetch_loot_up";
	}

	// Token: 0x060033C7 RID: 13255 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool UseUpDownCompassIcons()
	{
		return true;
	}

	// Token: 0x060033C8 RID: 13256 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x060033C9 RID: 13257 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCompassIconClamped()
	{
		return true;
	}

	// Token: 0x060033CA RID: 13258 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool NearbyCompassBlink()
	{
		return true;
	}

	// Token: 0x060033CB RID: 13259 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x060033CC RID: 13260 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsMapIconEnabled()
	{
		return false;
	}

	// Token: 0x060033CD RID: 13261 RVA: 0x0014E942 File Offset: 0x0014CB42
	public override Color GetMapIconColor()
	{
		if (this.IsSelected)
		{
			return new Color32(byte.MaxValue, 180, 0, byte.MaxValue);
		}
		return Color.white;
	}

	// Token: 0x0400291C RID: 10524
	public bool IsSelected;

	// Token: 0x0400291D RID: 10525
	[PublicizedFrom(EAccessModifier.Private)]
	public static int newID;
}
