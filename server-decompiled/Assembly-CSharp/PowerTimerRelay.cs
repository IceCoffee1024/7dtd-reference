using System;
using Audio;
using UnityEngine;

// Token: 0x02000924 RID: 2340
public class PowerTimerRelay : PowerTrigger
{
	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x0600433E RID: 17214 RVA: 0x00080AC8 File Offset: 0x0007ECC8
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.Timer;
		}
	}

	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x0600433F RID: 17215 RVA: 0x001A5A1F File Offset: 0x001A3C1F
	// (set) Token: 0x06004340 RID: 17216 RVA: 0x001A5A28 File Offset: 0x001A3C28
	public byte StartTime
	{
		get
		{
			return this.startTime;
		}
		set
		{
			this.startTime = value;
			int num = (int)(this.startTime / 2);
			bool flag = this.startTime % 2 == 1;
			this.startTimeInTicks = GameUtils.DayTimeToWorldTime(1, num, flag ? 30 : 0);
		}
	}

	// Token: 0x1700074E RID: 1870
	// (get) Token: 0x06004341 RID: 17217 RVA: 0x001A5A66 File Offset: 0x001A3C66
	// (set) Token: 0x06004342 RID: 17218 RVA: 0x001A5A70 File Offset: 0x001A3C70
	public byte EndTime
	{
		get
		{
			return this.endTime;
		}
		set
		{
			this.endTime = value;
			int num = (int)(this.endTime / 2);
			bool flag = this.endTime % 2 == 1;
			this.endTimeInTicks = GameUtils.DayTimeToWorldTime(1, num, flag ? 30 : 0);
		}
	}

	// Token: 0x06004343 RID: 17219 RVA: 0x001A5AAE File Offset: 0x001A3CAE
	public PowerTimerRelay()
	{
		this.StartTime = 0;
		this.EndTime = 24;
	}

	// Token: 0x1700074F RID: 1871
	// (get) Token: 0x06004344 RID: 17220 RVA: 0x001A5ACD File Offset: 0x001A3CCD
	// (set) Token: 0x06004345 RID: 17221 RVA: 0x001A5AD8 File Offset: 0x001A3CD8
	public override bool IsTriggered
	{
		get
		{
			return this.isTriggered;
		}
		set
		{
			if (this.lastTriggered != value)
			{
				this.lastTriggered = this.isTriggered;
				this.isTriggered = value;
				if (!this.isTriggered && this.lastTriggered)
				{
					if (this.isPowered)
					{
						Manager.BroadcastPlay(this.Position.ToVector3(), "timer_start", 0f);
					}
					this.HandleDisconnect();
					return;
				}
				if (this.isPowered)
				{
					Manager.BroadcastPlay(this.Position.ToVector3(), "timer_stop", 0f);
				}
				this.isActive = true;
				base.SendHasLocalChangesToRoot();
			}
		}
	}

	// Token: 0x06004346 RID: 17222 RVA: 0x001A5B69 File Offset: 0x001A3D69
	public override bool PowerChildren()
	{
		return this.IsTriggered;
	}

	// Token: 0x06004347 RID: 17223 RVA: 0x001A5B74 File Offset: 0x001A3D74
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CheckForActiveChange()
	{
		if (GameManager.Instance.World != null)
		{
			ulong num = GameManager.Instance.World.worldTime % 24000UL;
			if (this.StartTime < this.EndTime)
			{
				this.IsTriggered = this.startTimeInTicks < num && num < this.endTimeInTicks;
				return;
			}
			if (this.EndTime < this.StartTime)
			{
				this.IsTriggered = num > this.startTimeInTicks || num < this.endTimeInTicks;
				return;
			}
			this.IsTriggered = false;
		}
	}

	// Token: 0x06004348 RID: 17224 RVA: 0x001A5BFF File Offset: 0x001A3DFF
	public override void CachedUpdateCall()
	{
		if (Time.time > this.updateTime)
		{
			this.updateTime = Time.time + 1f;
			this.CheckForActiveChange();
		}
	}

	// Token: 0x06004349 RID: 17225 RVA: 0x001A5C28 File Offset: 0x001A3E28
	public override void HandlePowerReceived(ref ushort power)
	{
		ushort num = (ushort)Mathf.Min((int)this.RequiredPower, (int)power);
		num = (ushort)Mathf.Min((int)num, (int)this.RequiredPower);
		this.isPowered = num == this.RequiredPower;
		power -= num;
		if (power <= 0)
		{
			return;
		}
		this.CheckForActiveChange();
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

	// Token: 0x0600434A RID: 17226 RVA: 0x001A5CAC File Offset: 0x001A3EAC
	public override void HandlePowerUpdate(bool parentIsOn)
	{
		if (this.TileEntity != null)
		{
			((TileEntityPoweredTrigger)this.TileEntity).Activate(this.isPowered && parentIsOn, this.isTriggered);
			this.TileEntity.SetModified();
		}
		for (int i = 0; i < this.Children.Count; i++)
		{
			this.Children[i].HandlePowerUpdate(this.isPowered && parentIsOn);
		}
		this.hasChangesLocal = true;
	}

	// Token: 0x0600434B RID: 17227 RVA: 0x001A5D21 File Offset: 0x001A3F21
	public override void read(PooledBinaryReader _br, byte _version)
	{
		base.read(_br, _version);
		this.StartTime = _br.ReadByte();
		this.EndTime = _br.ReadByte();
	}

	// Token: 0x0600434C RID: 17228 RVA: 0x001A5D43 File Offset: 0x001A3F43
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.StartTime);
		_bw.Write(this.EndTime);
	}

	// Token: 0x0400368E RID: 13966
	[PublicizedFrom(EAccessModifier.Private)]
	public byte startTime;

	// Token: 0x0400368F RID: 13967
	[PublicizedFrom(EAccessModifier.Private)]
	public byte endTime = 12;

	// Token: 0x04003690 RID: 13968
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong startTimeInTicks;

	// Token: 0x04003691 RID: 13969
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong endTimeInTicks;

	// Token: 0x04003692 RID: 13970
	[PublicizedFrom(EAccessModifier.Private)]
	public float updateTime;
}
