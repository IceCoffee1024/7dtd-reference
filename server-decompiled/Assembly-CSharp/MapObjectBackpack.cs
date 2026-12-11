using System;
using UnityEngine;

// Token: 0x02000636 RID: 1590
public class MapObjectBackpack : MapObject
{
	// Token: 0x060033B8 RID: 13240 RVA: 0x0014E7E3 File Offset: 0x0014C9E3
	public MapObjectBackpack(EntityPlayerLocal _epl, Vector3 _position, int _key)
		: base(EnumMapObjectType.Backpack, _position, (long)_key, null, false)
	{
		this.owningLocalPlayer = _epl;
	}

	// Token: 0x060033B9 RID: 13241 RVA: 0x0014E7F8 File Offset: 0x0014C9F8
	public override string GetMapIcon()
	{
		return "ui_game_symbol_backpack";
	}

	// Token: 0x060033BA RID: 13242 RVA: 0x0014E7F8 File Offset: 0x0014C9F8
	public override string GetCompassIcon()
	{
		return "ui_game_symbol_backpack";
	}

	// Token: 0x060033BB RID: 13243 RVA: 0x0014E7FF File Offset: 0x0014C9FF
	public override Color GetMapIconColor()
	{
		return Color.cyan;
	}

	// Token: 0x060033BC RID: 13244 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x060033BD RID: 13245 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x060033BE RID: 13246 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x060033BF RID: 13247 RVA: 0x0014E806 File Offset: 0x0014CA06
	public override void SetPosition(Vector3 _pos)
	{
		this.position = _pos;
	}

	// Token: 0x060033C0 RID: 13248 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsCenterOnLeftBottomCorner()
	{
		return true;
	}

	// Token: 0x060033C1 RID: 13249 RVA: 0x0014E810 File Offset: 0x0014CA10
	public override Vector3 GetPosition()
	{
		if (this.myBackpack == null && Time.time - this.lastTimeBackpackChecked > 5f)
		{
			this.lastTimeBackpackChecked = Time.time;
			World world = GameManager.Instance.World;
			for (int i = world.Entities.list.Count - 1; i >= 0; i--)
			{
				if (world.Entities.list[i] is EntityBackpack && ((EntityBackpack)world.Entities.list[i]).RefPlayerId == this.owningLocalPlayer.entityId)
				{
					this.myBackpack = world.Entities.list[i];
					break;
				}
			}
		}
		if (this.myBackpack != null && this.myBackpack.IsMarkedForUnload())
		{
			this.myBackpack = null;
		}
		if (!(this.myBackpack != null))
		{
			return base.GetPosition();
		}
		return this.myBackpack.position;
	}

	// Token: 0x04002919 RID: 10521
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityPlayerLocal owningLocalPlayer;

	// Token: 0x0400291A RID: 10522
	[PublicizedFrom(EAccessModifier.Private)]
	public Entity myBackpack;

	// Token: 0x0400291B RID: 10523
	[PublicizedFrom(EAccessModifier.Private)]
	public float lastTimeBackpackChecked;
}
