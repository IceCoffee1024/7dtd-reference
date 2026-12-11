using System;
using UnityEngine;

// Token: 0x0200091B RID: 2331
public class PowerConsumerToggle : PowerConsumer
{
	// Token: 0x17000737 RID: 1847
	// (get) Token: 0x060042D4 RID: 17108 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.ConsumerToggle;
		}
	}

	// Token: 0x17000738 RID: 1848
	// (get) Token: 0x060042D5 RID: 17109 RVA: 0x001A4077 File Offset: 0x001A2277
	// (set) Token: 0x060042D6 RID: 17110 RVA: 0x001A407F File Offset: 0x001A227F
	public bool IsToggled
	{
		get
		{
			return this.isToggled;
		}
		set
		{
			this.isToggled = value;
			base.SendHasLocalChangesToRoot();
		}
	}

	// Token: 0x060042D7 RID: 17111 RVA: 0x001A4090 File Offset: 0x001A2290
	public override void HandlePowerUpdate(bool isOn)
	{
		bool flag = this.isPowered && isOn && this.isToggled;
		if (this.TileEntity != null)
		{
			this.TileEntity.Activate(flag);
			if (flag && this.lastActivate != flag)
			{
				this.TileEntity.ActivateOnce();
			}
		}
		this.lastActivate = flag;
		if (this.PowerChildren())
		{
			for (int i = 0; i < this.Children.Count; i++)
			{
				this.Children[i].HandlePowerUpdate(isOn);
			}
		}
	}

	// Token: 0x060042D8 RID: 17112 RVA: 0x001A4118 File Offset: 0x001A2318
	public override void HandlePowerReceived(ref ushort power)
	{
		ushort num = (ushort)Mathf.Min((int)this.RequiredPower, (int)power);
		bool flag = num == this.RequiredPower;
		if (flag != this.isPowered)
		{
			this.isPowered = flag;
			this.IsPoweredChanged(flag);
			if (this.TileEntity != null)
			{
				this.TileEntity.SetModified();
			}
		}
		power -= num;
		if (power <= 0)
		{
			return;
		}
		if (this.PowerChildren())
		{
			for (int i = 0; i < this.Children.Count; i++)
			{
				this.Children[i].HandlePowerReceived(ref power);
				if (power <= 0)
				{
					return;
				}
			}
		}
	}

	// Token: 0x060042D9 RID: 17113 RVA: 0x001A41AB File Offset: 0x001A23AB
	public override void read(PooledBinaryReader _br, byte _version)
	{
		base.read(_br, _version);
		this.isToggled = _br.ReadBoolean();
	}

	// Token: 0x060042DA RID: 17114 RVA: 0x001A41C1 File Offset: 0x001A23C1
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.isToggled);
	}

	// Token: 0x0400364D RID: 13901
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isToggled = true;
}
