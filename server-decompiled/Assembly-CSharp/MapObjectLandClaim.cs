using System;
using UnityEngine;

// Token: 0x02000639 RID: 1593
public class MapObjectLandClaim : MapObject
{
	// Token: 0x060033D9 RID: 13273 RVA: 0x0014E9B1 File Offset: 0x0014CBB1
	public MapObjectLandClaim(Vector3 _position, Entity _entity)
		: base(EnumMapObjectType.LandClaim, _position, (long)MapObjectLandClaim.MapObjectLandCLaimKeys++, _entity, false)
	{
	}

	// Token: 0x060033DA RID: 13274 RVA: 0x0014E9CC File Offset: 0x0014CBCC
	public override string GetMapIcon()
	{
		return "ui_game_symbol_brick";
	}

	// Token: 0x060033DB RID: 13275 RVA: 0x0014E9CC File Offset: 0x0014CBCC
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_brick";
	}

	// Token: 0x060033DC RID: 13276 RVA: 0x0014E9D3 File Offset: 0x0014CBD3
	public override bool IsOnCompass()
	{
		return this.IsMapIconEnabled();
	}

	// Token: 0x060033DD RID: 13277 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x060033DE RID: 13278 RVA: 0x0014E9DB File Offset: 0x0014CBDB
	public override bool IsMapIconEnabled()
	{
		return this.entity != null && this.entity is EntityPlayerLocal;
	}

	// Token: 0x060033DF RID: 13279 RVA: 0x000BDC8F File Offset: 0x000BBE8F
	public override Color GetMapIconColor()
	{
		return Color.white;
	}

	// Token: 0x04002920 RID: 10528
	[PublicizedFrom(EAccessModifier.Private)]
	public static int MapObjectLandCLaimKeys;
}
