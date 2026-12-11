using System;
using Audio;
using UnityEngine;

// Token: 0x02000923 RID: 2339
public class PowerSource : PowerItem
{
	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x0600432A RID: 17194 RVA: 0x001A558C File Offset: 0x001A378C
	// (set) Token: 0x0600432B RID: 17195 RVA: 0x001A5594 File Offset: 0x001A3794
	public bool IsOn
	{
		get
		{
			return this.isOn;
		}
		set
		{
			if (this.isOn != value)
			{
				base.SendHasLocalChangesToRoot();
				this.isOn = value;
				this.HandleOnOffSound();
				if (!this.isOn)
				{
					this.HandleDisconnect();
				}
				this.LastPowerUsed = 0;
				if (this.TileEntity != null)
				{
					this.TileEntity.Activate(this.isOn);
				}
			}
		}
	}

	// Token: 0x0600432C RID: 17196 RVA: 0x001A55EC File Offset: 0x001A37EC
	public PowerSource()
	{
		this.Stacks = new ItemStack[6];
		for (int i = 0; i < this.Stacks.Length; i++)
		{
			this.Stacks[i] = ItemStack.Empty;
		}
	}

	// Token: 0x17000749 RID: 1865
	// (get) Token: 0x0600432D RID: 17197 RVA: 0x001A558C File Offset: 0x001A378C
	public override bool IsPowered
	{
		get
		{
			return this.isOn;
		}
	}

	// Token: 0x1700074A RID: 1866
	// (get) Token: 0x0600432E RID: 17198 RVA: 0x00032197 File Offset: 0x00030397
	public virtual string OnSound
	{
		get
		{
			return "";
		}
	}

	// Token: 0x1700074B RID: 1867
	// (get) Token: 0x0600432F RID: 17199 RVA: 0x00032197 File Offset: 0x00030397
	public virtual string OffSound
	{
		get
		{
			return "";
		}
	}

	// Token: 0x06004330 RID: 17200 RVA: 0x001A5636 File Offset: 0x001A3836
	public void Refresh()
	{
		if (this.TileEntity != null)
		{
			this.TileEntity.Activate(this.isOn);
		}
	}

	// Token: 0x06004331 RID: 17201 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool CanParent(PowerItem newParent)
	{
		return false;
	}

	// Token: 0x06004332 RID: 17202 RVA: 0x001A5654 File Offset: 0x001A3854
	public override void read(PooledBinaryReader _br, byte _version)
	{
		base.read(_br, _version);
		this.LastCurrentPower = (this.CurrentPower = _br.ReadUInt16());
		this.IsOn = _br.ReadBoolean();
		this.SetSlots(GameUtils.ReadItemStack(_br));
		this.hasChangesLocal = true;
	}

	// Token: 0x06004333 RID: 17203 RVA: 0x001A569D File Offset: 0x001A389D
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.CurrentPower);
		_bw.Write(this.IsOn);
		GameUtils.WriteItemStack(_bw, this.Stacks);
	}

	// Token: 0x06004334 RID: 17204 RVA: 0x001A56CC File Offset: 0x001A38CC
	public virtual void Update()
	{
		this.HandleSendPower();
		if (this.hasChangesLocal)
		{
			for (int i = 0; i < this.Children.Count; i++)
			{
				this.Children[i].HandlePowerUpdate(this.IsOn);
			}
			this.hasChangesLocal = false;
		}
	}

	// Token: 0x06004335 RID: 17205 RVA: 0x001A571C File Offset: 0x001A391C
	public virtual void HandleSendPower()
	{
		if (this.IsOn)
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
				this.IsOn = false;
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
			this.CurrentPower -= this.LastPowerUsed;
		}
	}

	// Token: 0x06004336 RID: 17206 RVA: 0x00010C96 File Offset: 0x0000EE96
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool ShouldAutoTurnOff()
	{
		return false;
	}

	// Token: 0x06004337 RID: 17207 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void TickPowerGeneration()
	{
	}

	// Token: 0x06004338 RID: 17208 RVA: 0x001A57FC File Offset: 0x001A39FC
	public override void SetValuesFromBlock()
	{
		base.SetValuesFromBlock();
		Block block = Block.list[(int)this.BlockID];
		if (block.Properties.Values.ContainsKey("OutputPerStack"))
		{
			this.OutputPerStack = ushort.Parse(block.Properties.Values["OutputPerStack"]);
		}
		this.RequiredPower = (this.MaxPower = (this.MaxOutput = this.OutputPerStack * this.SlotCount));
	}

	// Token: 0x06004339 RID: 17209 RVA: 0x001A5879 File Offset: 0x001A3A79
	public void SetSlots(ItemStack[] _stacks)
	{
		this.Stacks = _stacks;
		this.RefreshPowerStats();
	}

	// Token: 0x0600433A RID: 17210 RVA: 0x001A5888 File Offset: 0x001A3A88
	public bool TryAddItemToSlot(ItemClass itemClass, ItemStack itemStack)
	{
		if (!this.IsOn)
		{
			for (int i = 0; i < this.Stacks.Length; i++)
			{
				if (this.Stacks[i].IsEmpty())
				{
					this.Stacks[i] = itemStack;
					this.RefreshPowerStats();
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600433B RID: 17211 RVA: 0x001A58D4 File Offset: 0x001A3AD4
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void RefreshPowerStats()
	{
		this.SlotCount = 0;
		this.MaxOutput = 0;
		for (int i = 0; i < this.Stacks.Length; i++)
		{
			if (!this.Stacks[i].IsEmpty())
			{
				this.MaxOutput += (ushort)((float)this.OutputPerStack * Mathf.Lerp(0.5f, 1f, (float)this.Stacks[i].itemValue.Quality / 6f));
				this.SlotCount += 1;
			}
		}
		this.MaxOutput = (ushort)((float)this.MaxOutput * PowerSource.PowerOutputModifier);
		if (this.BlockID == 0 && this.TileEntity != null)
		{
			this.BlockID = (ushort)GameManager.Instance.World.GetBlock(this.TileEntity.ToWorldPos()).type;
			this.SetValuesFromBlock();
		}
		if (this.MaxPower == 0)
		{
			this.MaxPower = this.MaxOutput;
		}
		if (this.RequiredPower == 0)
		{
			this.RequiredPower = this.MaxOutput;
		}
	}

	// Token: 0x0600433C RID: 17212 RVA: 0x001A59DA File Offset: 0x001A3BDA
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void HandleOnOffSound()
	{
		if (GameManager.Instance.GameHasStarted)
		{
			Manager.BroadcastPlay(this.Position.ToVector3(), this.isOn ? this.OnSound : this.OffSound, 0f);
		}
	}

	// Token: 0x04003684 RID: 13956
	public ushort OutputPerStack;

	// Token: 0x04003685 RID: 13957
	public ushort SlotCount;

	// Token: 0x04003686 RID: 13958
	public ushort MaxOutput;

	// Token: 0x04003687 RID: 13959
	public ushort MaxPower = 60000;

	// Token: 0x04003688 RID: 13960
	public ushort LastPowerUsed;

	// Token: 0x04003689 RID: 13961
	public ushort CurrentPower;

	// Token: 0x0400368A RID: 13962
	public ushort LastCurrentPower;

	// Token: 0x0400368B RID: 13963
	public ItemStack[] Stacks;

	// Token: 0x0400368C RID: 13964
	public static float PowerOutputModifier = 1f;

	// Token: 0x0400368D RID: 13965
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isOn;
}
