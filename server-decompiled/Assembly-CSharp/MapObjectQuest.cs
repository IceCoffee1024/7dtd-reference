using System;
using UnityEngine;

// Token: 0x0200063D RID: 1597
public class MapObjectQuest : MapObject
{
	// Token: 0x060033F9 RID: 13305 RVA: 0x0014ED6D File Offset: 0x0014CF6D
	public MapObjectQuest(Vector3 _position, string newIcon = "ui_game_symbol_quest")
		: base(EnumMapObjectType.Quest, _position, (long)(++MapObjectQuest.newID), null, false)
	{
		this.icon = newIcon;
	}

	// Token: 0x060033FA RID: 13306 RVA: 0x0014ED8F File Offset: 0x0014CF8F
	public override string GetMapIcon()
	{
		return this.icon;
	}

	// Token: 0x060033FB RID: 13307 RVA: 0x0014ED8F File Offset: 0x0014CF8F
	public override string GetCompassIcon()
	{
		return this.icon;
	}

	// Token: 0x060033FC RID: 13308 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x060033FD RID: 13309 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCompassIconClamped()
	{
		return true;
	}

	// Token: 0x060033FE RID: 13310 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool NearbyCompassBlink()
	{
		return true;
	}

	// Token: 0x060033FF RID: 13311 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x06003400 RID: 13312 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x06003401 RID: 13313 RVA: 0x0014ED97 File Offset: 0x0014CF97
	public override Color GetMapIconColor()
	{
		if (this.IsSelected)
		{
			return new Color32(byte.MaxValue, 180, 0, byte.MaxValue);
		}
		return Color.white;
	}

	// Token: 0x04002924 RID: 10532
	public bool IsSelected;

	// Token: 0x04002925 RID: 10533
	[PublicizedFrom(EAccessModifier.Private)]
	public string icon;

	// Token: 0x04002926 RID: 10534
	[PublicizedFrom(EAccessModifier.Private)]
	public static int newID;
}
