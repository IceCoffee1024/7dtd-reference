using System;
using UnityEngine;

// Token: 0x02000634 RID: 1588
public class MapObject
{
	// Token: 0x0600338E RID: 13198 RVA: 0x0014E234 File Offset: 0x0014C434
	public MapObject(EnumMapObjectType _type, Vector3 _position, long _key, Entity _entity, bool _bSelectable)
	{
		this.type = _type;
		this.position = _position;
		this.key = _key;
		this.bSelectable = _bSelectable;
		this.entity = _entity;
	}

	// Token: 0x0600338F RID: 13199 RVA: 0x0014E264 File Offset: 0x0014C464
	public MapObject(MapObject _other)
	{
		this.type = _other.type;
		this.position = _other.position;
		this.key = _other.key;
		this.bSelectable = _other.bSelectable;
		this.entity = _other.entity;
	}

	// Token: 0x06003390 RID: 13200 RVA: 0x0014E2B3 File Offset: 0x0014C4B3
	public virtual Vector3 GetPosition()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetPosition();
		}
		return this.position;
	}

	// Token: 0x06003391 RID: 13201 RVA: 0x0014E2DD File Offset: 0x0014C4DD
	public virtual void SetPosition(Vector3 _pos)
	{
		if (this.type == EnumMapObjectType.Entity)
		{
			throw new Exception("Setting of position not allowed!");
		}
		this.position = _pos;
	}

	// Token: 0x06003392 RID: 13202 RVA: 0x0014E2FC File Offset: 0x0014C4FC
	public virtual Vector3 GetRotation()
	{
		if (this.type != EnumMapObjectType.Entity || !(this.entity != null))
		{
			return Vector3.zero;
		}
		if (this.entity.AttachedToEntity != null)
		{
			return this.entity.AttachedToEntity.rotation;
		}
		return this.entity.rotation;
	}

	// Token: 0x06003393 RID: 13203 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool IsTracked()
	{
		return true;
	}

	// Token: 0x06003394 RID: 13204 RVA: 0x0014E354 File Offset: 0x0014C554
	public virtual bool IsMapIconEnabled()
	{
		return this.type != EnumMapObjectType.Entity || !(this.entity != null) || this.entity.IsDrawMapIcon();
	}

	// Token: 0x06003395 RID: 13205 RVA: 0x0014E379 File Offset: 0x0014C579
	public virtual float GetMaxCompassDistance()
	{
		return 1024f;
	}

	// Token: 0x06003396 RID: 13206 RVA: 0x0003D30A File Offset: 0x0003B50A
	public virtual float GetMinCompassDistance()
	{
		return 0f;
	}

	// Token: 0x06003397 RID: 13207 RVA: 0x0014E380 File Offset: 0x0014C580
	public virtual float GetMaxCompassIconScale()
	{
		return 1.25f;
	}

	// Token: 0x06003398 RID: 13208 RVA: 0x0014E387 File Offset: 0x0014C587
	public virtual float GetMinCompassIconScale()
	{
		return 0.5f;
	}

	// Token: 0x06003399 RID: 13209 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool IsCompassIconClamped()
	{
		return false;
	}

	// Token: 0x0600339A RID: 13210 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool NearbyCompassBlink()
	{
		return false;
	}

	// Token: 0x0600339B RID: 13211 RVA: 0x0014E38E File Offset: 0x0014C58E
	public virtual Vector3 GetMapIconScale()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetMapIconScale();
		}
		return Vector3.one;
	}

	// Token: 0x0600339C RID: 13212 RVA: 0x0014E3B7 File Offset: 0x0014C5B7
	public virtual string GetMapIcon()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetMapIcon();
		}
		return "";
	}

	// Token: 0x0600339D RID: 13213 RVA: 0x0014E3E0 File Offset: 0x0014C5E0
	public virtual string GetCompassIcon()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetCompassIcon();
		}
		return null;
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x0014E405 File Offset: 0x0014C605
	public virtual string GetCompassUpIcon()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetCompassUpIcon();
		}
		return "";
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x0014E42E File Offset: 0x0014C62E
	public virtual string GetCompassDownIcon()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetCompassDownIcon();
		}
		return "";
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x0014E457 File Offset: 0x0014C657
	public virtual bool UseUpDownCompassIcons()
	{
		return this.type == EnumMapObjectType.Entity && this.entity != null && this.entity.GetCompassDownIcon() != null;
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x0014E47F File Offset: 0x0014C67F
	public virtual bool IsMapIconBlinking()
	{
		return this.type == EnumMapObjectType.Entity && this.entity != null && this.entity.IsMapIconBlinking();
	}

	// Token: 0x060033A2 RID: 13218 RVA: 0x0014E4A4 File Offset: 0x0014C6A4
	public virtual Color GetMapIconColor()
	{
		if (this.type != EnumMapObjectType.Entity || !(this.entity != null))
		{
			return Color.white;
		}
		EntityPlayerLocal primaryPlayer = this.entity.world.GetPrimaryPlayer();
		if (primaryPlayer != null && primaryPlayer.Party != null && primaryPlayer.Party.MemberList.Contains(this.entity as EntityPlayer))
		{
			int num = primaryPlayer.Party.MemberList.IndexOf(this.entity as EntityPlayer);
			return Constants.TrackedFriendColors[num % Constants.TrackedFriendColors.Length];
		}
		return this.entity.GetMapIconColor();
	}

	// Token: 0x060033A3 RID: 13219 RVA: 0x0014E54A File Offset: 0x0014C74A
	public virtual bool CanMapIconBeSelected()
	{
		return this.type == EnumMapObjectType.Entity && this.entity != null && this.entity.CanMapIconBeSelected();
	}

	// Token: 0x060033A4 RID: 13220 RVA: 0x0014E570 File Offset: 0x0014C770
	public virtual bool IsOnCompass()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			EntityPlayerLocal primaryPlayer = this.entity.world.GetPrimaryPlayer();
			if (primaryPlayer != null && primaryPlayer.Party != null && this.entity != primaryPlayer)
			{
				return primaryPlayer.Party.MemberList.Contains(this.entity as EntityPlayer);
			}
		}
		return false;
	}

	// Token: 0x060033A5 RID: 13221 RVA: 0x0014E5E0 File Offset: 0x0014C7E0
	public virtual int GetLayerForMapIcon()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity != null)
		{
			return this.entity.GetLayerForMapIcon();
		}
		return 2;
	}

	// Token: 0x060033A6 RID: 13222 RVA: 0x0014E608 File Offset: 0x0014C808
	public virtual string GetName()
	{
		if (this.type == EnumMapObjectType.Entity && this.entity is EntityAlive)
		{
			bool flag = !SingletonMonoBehaviour<ConnectionManager>.Instance.IsSinglePlayer;
			EntityPlayerLocal primaryPlayer = this.entity.world.GetPrimaryPlayer();
			if (!(this.entity is EntityPlayerLocal) && !(this.entity is EntityVehicle))
			{
				return ((EntityAlive)this.entity).EntityName;
			}
			if (primaryPlayer == this.entity && flag)
			{
				return Localization.Get("xuiMapSelfLabel", false, null);
			}
		}
		return null;
	}

	// Token: 0x060033A7 RID: 13223 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool IsShowName()
	{
		return true;
	}

	// Token: 0x060033A8 RID: 13224 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool IsCenterOnLeftBottomCorner()
	{
		return false;
	}

	// Token: 0x060033A9 RID: 13225 RVA: 0x0014E694 File Offset: 0x0014C894
	public virtual float GetCompassIconScale(float _distance)
	{
		float num = 1f - _distance / this.GetMaxCompassDistance();
		return Mathf.Lerp(this.GetMinCompassIconScale(), this.GetMaxCompassIconScale(), num);
	}

	// Token: 0x060033AA RID: 13226 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RefreshData()
	{
	}

	// Token: 0x04002913 RID: 10515
	public EnumMapObjectType type;

	// Token: 0x04002914 RID: 10516
	public long key;

	// Token: 0x04002915 RID: 10517
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 position;

	// Token: 0x04002916 RID: 10518
	public bool bSelectable;

	// Token: 0x04002917 RID: 10519
	[PublicizedFrom(EAccessModifier.Protected)]
	public Entity entity;
}
