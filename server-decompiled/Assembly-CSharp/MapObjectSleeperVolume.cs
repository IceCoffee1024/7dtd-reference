using System;
using UnityEngine;

// Token: 0x0200063F RID: 1599
public class MapObjectSleeperVolume : MapObject
{
	// Token: 0x0600340E RID: 13326 RVA: 0x0014EE06 File Offset: 0x0014D006
	public MapObjectSleeperVolume(Vector3 _position)
		: base(EnumMapObjectType.SleeperVolume, _position, (long)(++MapObjectSleeperVolume.newID), null, false)
	{
	}

	// Token: 0x0600340F RID: 13327 RVA: 0x0014EE28 File Offset: 0x0014D028
	public override string GetMapIcon()
	{
		return "ui_game_symbol_enemy_dot";
	}

	// Token: 0x06003410 RID: 13328 RVA: 0x0014EE28 File Offset: 0x0014D028
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_enemy_dot";
	}

	// Token: 0x06003411 RID: 13329 RVA: 0x0014EE2F File Offset: 0x0014D02F
	public override string GetCompassDownIcon()
	{
		return "ui_game_symbol_enemy_dot_down";
	}

	// Token: 0x06003412 RID: 13330 RVA: 0x0014EE36 File Offset: 0x0014D036
	public override string GetCompassUpIcon()
	{
		return "ui_game_symbol_enemy_dot_up";
	}

	// Token: 0x06003413 RID: 13331 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool UseUpDownCompassIcons()
	{
		return true;
	}

	// Token: 0x06003414 RID: 13332 RVA: 0x0014EE3D File Offset: 0x0014D03D
	public override bool IsOnCompass()
	{
		return this.IsShowing;
	}

	// Token: 0x06003415 RID: 13333 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCompassIconClamped()
	{
		return true;
	}

	// Token: 0x06003416 RID: 13334 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsMapIconEnabled()
	{
		return false;
	}

	// Token: 0x06003417 RID: 13335 RVA: 0x00040FBC File Offset: 0x0003F1BC
	public override float GetMaxCompassIconScale()
	{
		return 1f;
	}

	// Token: 0x06003418 RID: 13336 RVA: 0x0014E7D5 File Offset: 0x0014C9D5
	public override float GetMinCompassIconScale()
	{
		return 0.6f;
	}

	// Token: 0x06003419 RID: 13337 RVA: 0x0014EE45 File Offset: 0x0014D045
	public override float GetMaxCompassDistance()
	{
		return 32f;
	}

	// Token: 0x0600341A RID: 13338 RVA: 0x0014EE4C File Offset: 0x0014D04C
	public override Color GetMapIconColor()
	{
		return new Color32(byte.MaxValue, 180, 0, byte.MaxValue);
	}

	// Token: 0x04002929 RID: 10537
	public bool IsShowing = true;

	// Token: 0x0400292A RID: 10538
	[PublicizedFrom(EAccessModifier.Private)]
	public static int newID;
}
