using System;

// Token: 0x020003C8 RID: 968
public struct DMSUpdateConditions
{
	// Token: 0x17000372 RID: 882
	// (set) Token: 0x06001D07 RID: 7431 RVA: 0x000AF06F File Offset: 0x000AD26F
	public bool DoesPlayerExist
	{
		set
		{
			this.SetBoolHolder(value, 128);
		}
	}

	// Token: 0x17000373 RID: 883
	// (set) Token: 0x06001D08 RID: 7432 RVA: 0x000AF07D File Offset: 0x000AD27D
	public bool IsGameUnPaused
	{
		set
		{
			this.SetBoolHolder(value, 64);
		}
	}

	// Token: 0x17000374 RID: 884
	// (set) Token: 0x06001D09 RID: 7433 RVA: 0x000AF088 File Offset: 0x000AD288
	public bool IsDMSInitialized
	{
		set
		{
			this.SetBoolHolder(value, 32);
		}
	}

	// Token: 0x17000375 RID: 885
	// (set) Token: 0x06001D0A RID: 7434 RVA: 0x000AF093 File Offset: 0x000AD293
	public bool IsDMSEnabled
	{
		set
		{
			this.SetBoolHolder(value, 16);
		}
	}

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x06001D0B RID: 7435 RVA: 0x000AF09E File Offset: 0x000AD29E
	public bool CanUpdate
	{
		get
		{
			return this.BoolHolder == 240;
		}
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000AF0AD File Offset: 0x000AD2AD
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetBoolHolder(bool _value, byte _place)
	{
		if (_value)
		{
			this.BoolHolder |= _place;
			return;
		}
		this.BoolHolder &= ~_place;
	}

	// Token: 0x040012F7 RID: 4855
	[PublicizedFrom(EAccessModifier.Private)]
	public byte BoolHolder;
}
