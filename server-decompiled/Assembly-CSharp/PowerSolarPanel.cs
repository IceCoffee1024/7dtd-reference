using System;
using UnityEngine;

// Token: 0x02000922 RID: 2338
public class PowerSolarPanel : PowerSource
{
	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x0600431D RID: 17181 RVA: 0x001A5303 File Offset: 0x001A3503
	// (set) Token: 0x0600431E RID: 17182 RVA: 0x001A530B File Offset: 0x001A350B
	public bool HasLight
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000745 RID: 1861
	// (get) Token: 0x0600431F RID: 17183 RVA: 0x00081DC8 File Offset: 0x0007FFC8
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.SolarPanel;
		}
	}

	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x06004320 RID: 17184 RVA: 0x001A5314 File Offset: 0x001A3514
	public override string OnSound
	{
		get
		{
			return "solarpanel_on";
		}
	}

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x06004321 RID: 17185 RVA: 0x001A531B File Offset: 0x001A351B
	public override string OffSound
	{
		get
		{
			return "solarpanel_off";
		}
	}

	// Token: 0x06004322 RID: 17186 RVA: 0x001A5324 File Offset: 0x001A3524
	[PublicizedFrom(EAccessModifier.Private)]
	public void CheckLightLevel()
	{
		if (this.TileEntity != null)
		{
			Chunk chunk = this.TileEntity.GetChunk();
			Vector3i localChunkPos = this.TileEntity.localChunkPos;
			this.sunLight = chunk.GetLight(localChunkPos.x, localChunkPos.y, localChunkPos.z, Chunk.LIGHT_TYPE.SUN);
		}
		this.lastHasLight = this.HasLight;
		this.HasLight = this.sunLight == 15 && GameManager.Instance.World.IsDaytime();
		if (this.lastHasLight != this.HasLight)
		{
			this.HandleOnOffSound();
			if (!this.HasLight)
			{
				this.CurrentPower = 0;
				this.HandleDisconnect();
				return;
			}
			base.SendHasLocalChangesToRoot();
		}
	}

	// Token: 0x06004323 RID: 17187 RVA: 0x001A53CE File Offset: 0x001A35CE
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void TickPowerGeneration()
	{
		if (this.HasLight)
		{
			this.CurrentPower = this.MaxOutput;
		}
	}

	// Token: 0x06004324 RID: 17188 RVA: 0x001A53E4 File Offset: 0x001A35E4
	public override void HandleSendPower()
	{
		if (base.IsOn)
		{
			if (Time.time > this.lightUpdateTime)
			{
				this.lightUpdateTime = Time.time + 2f;
				this.CheckLightLevel();
			}
			if (this.HasLight)
			{
				if (this.CurrentPower < this.MaxPower)
				{
					this.TickPowerGeneration();
				}
				else if (this.CurrentPower > this.MaxPower)
				{
					this.CurrentPower = this.MaxPower;
				}
				if (this.ShouldAutoTurnOff())
				{
					this.CurrentPower = 0;
					base.IsOn = false;
				}
				if (this.hasChangesLocal)
				{
					this.LastPowerUsed = 0;
					ushort num = (ushort)Mathf.Min((int)this.MaxOutput, (int)this.CurrentPower);
					ushort num2 = num;
					World world = GameManager.Instance.World;
					for (int i = 0; i < this.Children.Count; i++)
					{
						num = num2;
						this.Children[i].HandlePowerReceived(ref num2);
						this.LastPowerUsed += num - num2;
					}
				}
				if (this.LastPowerUsed >= this.CurrentPower)
				{
					base.SendHasLocalChangesToRoot();
					this.CurrentPower = 0;
					return;
				}
				this.CurrentPower -= this.LastPowerUsed;
			}
		}
	}

	// Token: 0x06004325 RID: 17189 RVA: 0x001A550D File Offset: 0x001A370D
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool ShouldClearPower()
	{
		return this.sunLight != 15 || !GameManager.Instance.World.IsDaytime();
	}

	// Token: 0x06004326 RID: 17190 RVA: 0x001A552D File Offset: 0x001A372D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void RefreshPowerStats()
	{
		base.RefreshPowerStats();
		this.MaxPower = this.MaxOutput;
	}

	// Token: 0x06004327 RID: 17191 RVA: 0x001A5541 File Offset: 0x001A3741
	public override void read(PooledBinaryReader _br, byte _version)
	{
		base.read(_br, _version);
		if (PowerManager.Instance.CurrentFileVersion >= 2)
		{
			this.sunLight = _br.ReadByte();
		}
	}

	// Token: 0x06004328 RID: 17192 RVA: 0x001A5564 File Offset: 0x001A3764
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.sunLight);
	}

	// Token: 0x0400367E RID: 13950
	public ushort InputFromSun;

	// Token: 0x0400367F RID: 13951
	[PublicizedFrom(EAccessModifier.Private)]
	public byte sunLight;

	// Token: 0x04003680 RID: 13952
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastHasLight;

	// Token: 0x04003681 RID: 13953
	[PublicizedFrom(EAccessModifier.Private)]
	public string runningSound = "solarpanel_idle";

	// Token: 0x04003683 RID: 13955
	[PublicizedFrom(EAccessModifier.Private)]
	public float lightUpdateTime;
}
