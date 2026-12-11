using System;
using UnityEngine;

// Token: 0x020001D7 RID: 471
public class BuffEntityUINotification : EntityUINotification
{
	// Token: 0x06000E8B RID: 3723 RVA: 0x0005FC4C File Offset: 0x0005DE4C
	public BuffEntityUINotification(EntityAlive _owner, BuffValue _buff)
	{
		this.owner = _owner;
		this.buff = _buff;
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0005FC62 File Offset: 0x0005DE62
	public BuffValue Buff
	{
		get
		{
			return this.buff;
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x06000E8D RID: 3725 RVA: 0x0005FC6A File Offset: 0x0005DE6A
	public string Icon
	{
		get
		{
			return this.buff.BuffClass.Icon;
		}
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x0005FC7C File Offset: 0x0005DE7C
	public Color GetColor()
	{
		return this.Buff.BuffClass.IconColor;
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0005FC90 File Offset: 0x0005DE90
	public float CurrentValue
	{
		get
		{
			if (this.buff != null && this.buff.BuffClass != null && this.buff.BuffClass.DisplayValueCVar != null)
			{
				return this.owner.Buffs.GetCustomVar(this.buff.BuffClass.DisplayValueCVar);
			}
			return 0f;
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x06000E90 RID: 3728 RVA: 0x0005FCEC File Offset: 0x0005DEEC
	public string Units
	{
		get
		{
			if (this.buff == null || this.buff.BuffClass == null || this.buff.BuffClass.DisplayValueCVar == null)
			{
				return "";
			}
			if (this.buff.BuffClass.DisplayValueCVar.StartsWith("$") || this.buff.BuffClass.DisplayValueCVar.StartsWith(".") || this.buff.BuffClass.DisplayValueCVar.StartsWith("_"))
			{
				return "cvar";
			}
			return this.buff.BuffClass.DisplayValueCVar;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0005FD94 File Offset: 0x0005DF94
	public EnumEntityUINotificationDisplayMode DisplayMode
	{
		get
		{
			EnumEntityUINotificationDisplayMode enumEntityUINotificationDisplayMode = ((this.buff != null && this.buff.BuffClass != null) ? this.buff.BuffClass.DisplayType : EnumEntityUINotificationDisplayMode.IconOnly);
			if (this.buff.BuffClass.DisplayValueCVar != null && this.buff.BuffClass.DisplayValueCVar != "")
			{
				enumEntityUINotificationDisplayMode = EnumEntityUINotificationDisplayMode.IconPlusCurrentValue;
			}
			return enumEntityUINotificationDisplayMode;
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00010C96 File Offset: 0x0000EE96
	public EnumEntityUINotificationSubject Subject
	{
		get
		{
			return EnumEntityUINotificationSubject.Buff;
		}
	}

	// Token: 0x04000C62 RID: 3170
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityAlive owner;

	// Token: 0x04000C63 RID: 3171
	[PublicizedFrom(EAccessModifier.Private)]
	public BuffValue buff;
}
