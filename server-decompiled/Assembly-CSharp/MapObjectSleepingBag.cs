using System;
using UnityEngine;

// Token: 0x02000640 RID: 1600
public class MapObjectSleepingBag : MapObject
{
	// Token: 0x0600341B RID: 13339 RVA: 0x0014EE68 File Offset: 0x0014D068
	public MapObjectSleepingBag(Vector3 _position, Entity _entity)
		: base(EnumMapObjectType.SleepingBag, _position, (long)_entity.entityId, _entity, false)
	{
	}

	// Token: 0x0600341C RID: 13340 RVA: 0x0014EE7B File Offset: 0x0014D07B
	public override string GetMapIcon()
	{
		return "ui_game_symbol_map_bed";
	}

	// Token: 0x0600341D RID: 13341 RVA: 0x0014EE7B File Offset: 0x0014D07B
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_map_bed";
	}

	// Token: 0x0600341E RID: 13342 RVA: 0x0014EE82 File Offset: 0x0014D082
	public override bool IsOnCompass()
	{
		return this.IsMapIconEnabled() && this.entity is EntityPlayerLocal;
	}

	// Token: 0x0600341F RID: 13343 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x06003420 RID: 13344 RVA: 0x0014EE9C File Offset: 0x0014D09C
	public override bool IsMapIconEnabled()
	{
		EntityPlayer entityPlayer = this.entity as EntityPlayer;
		return entityPlayer == null || entityPlayer is EntityPlayerLocal || entityPlayer.IsFriendOfLocalPlayer;
	}

	// Token: 0x06003421 RID: 13345 RVA: 0x0014EECC File Offset: 0x0014D0CC
	public override Color GetMapIconColor()
	{
		EntityPlayer entityPlayer = this.entity as EntityPlayer;
		if (entityPlayer != null && !(entityPlayer is EntityPlayerLocal))
		{
			bool isFriendOfLocalPlayer = entityPlayer.IsFriendOfLocalPlayer;
			return Color.green * 0.75f;
		}
		return Color.white;
	}
}
