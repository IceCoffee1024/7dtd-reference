using System;
using UnityEngine;

// Token: 0x0200063E RID: 1598
public class MapObjectRestorePower : MapObject
{
	// Token: 0x06003402 RID: 13314 RVA: 0x0014EDC1 File Offset: 0x0014CFC1
	public MapObjectRestorePower(Vector3 _position)
		: base(EnumMapObjectType.RestorePower, _position, (long)(++MapObjectRestorePower.newID), null, false)
	{
	}

	// Token: 0x06003403 RID: 13315 RVA: 0x0014E92D File Offset: 0x0014CB2D
	public override string GetMapIcon()
	{
		return "ui_game_symbol_fetch_loot";
	}

	// Token: 0x06003404 RID: 13316 RVA: 0x0014E92D File Offset: 0x0014CB2D
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_fetch_loot";
	}

	// Token: 0x06003405 RID: 13317 RVA: 0x0014E934 File Offset: 0x0014CB34
	public override string GetCompassDownIcon()
	{
		return "ui_game_symbol_fetch_loot_down";
	}

	// Token: 0x06003406 RID: 13318 RVA: 0x0014E93B File Offset: 0x0014CB3B
	public override string GetCompassUpIcon()
	{
		return "ui_game_symbol_fetch_loot_up";
	}

	// Token: 0x06003407 RID: 13319 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool UseUpDownCompassIcons()
	{
		return true;
	}

	// Token: 0x06003408 RID: 13320 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x06003409 RID: 13321 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCompassIconClamped()
	{
		return true;
	}

	// Token: 0x0600340A RID: 13322 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool NearbyCompassBlink()
	{
		return true;
	}

	// Token: 0x0600340B RID: 13323 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x0600340C RID: 13324 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsMapIconEnabled()
	{
		return false;
	}

	// Token: 0x0600340D RID: 13325 RVA: 0x0014EDDC File Offset: 0x0014CFDC
	public override Color GetMapIconColor()
	{
		if (this.IsSelected)
		{
			return new Color32(byte.MaxValue, 180, 0, byte.MaxValue);
		}
		return Color.yellow;
	}

	// Token: 0x04002927 RID: 10535
	public bool IsSelected;

	// Token: 0x04002928 RID: 10536
	[PublicizedFrom(EAccessModifier.Private)]
	public static int newID;
}
