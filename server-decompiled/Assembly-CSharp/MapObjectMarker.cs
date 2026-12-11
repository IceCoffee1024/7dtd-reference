using System;
using UnityEngine;

// Token: 0x0200063C RID: 1596
public class MapObjectMarker : MapObject
{
	// Token: 0x060033F0 RID: 13296 RVA: 0x0014ED52 File Offset: 0x0014CF52
	public MapObjectMarker(Vector3 _position, long _key)
		: base(EnumMapObjectType.MapQuickMarker, _position, _key, null, false)
	{
	}

	// Token: 0x060033F1 RID: 13297 RVA: 0x0014ED5F File Offset: 0x0014CF5F
	public override string GetMapIcon()
	{
		return "ui_game_symbol_map_waypoint_set";
	}

	// Token: 0x060033F2 RID: 13298 RVA: 0x0014ED5F File Offset: 0x0014CF5F
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_map_waypoint_set";
	}

	// Token: 0x060033F3 RID: 13299 RVA: 0x0014ED66 File Offset: 0x0014CF66
	public override Color GetMapIconColor()
	{
		return Color.red;
	}

	// Token: 0x060033F4 RID: 13300 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x060033F6 RID: 13302 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x060033F7 RID: 13303 RVA: 0x0014E806 File Offset: 0x0014CA06
	public override void SetPosition(Vector3 _pos)
	{
		this.position = _pos;
	}

	// Token: 0x060033F8 RID: 13304 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCenterOnLeftBottomCorner()
	{
		return true;
	}
}
