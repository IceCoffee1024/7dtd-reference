using System;

// Token: 0x02000920 RID: 2336
public class PowerRangedTrap : PowerConsumer
{
	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x06004314 RID: 17172 RVA: 0x000817E9 File Offset: 0x0007F9E9
	public override PowerItem.PowerItemTypes PowerItemType
	{
		get
		{
			return PowerItem.PowerItemTypes.RangedTrap;
		}
	}

	// Token: 0x06004315 RID: 17173 RVA: 0x001A5138 File Offset: 0x001A3338
	public PowerRangedTrap()
	{
		this.Stacks = new ItemStack[3];
		for (int i = 0; i < this.Stacks.Length; i++)
		{
			this.Stacks[i] = ItemStack.Empty;
		}
	}

	// Token: 0x17000743 RID: 1859
	// (get) Token: 0x06004316 RID: 17174 RVA: 0x001A517F File Offset: 0x001A337F
	// (set) Token: 0x06004317 RID: 17175 RVA: 0x001A5187 File Offset: 0x001A3387
	public bool IsLocked
	{
		get
		{
			return this.isLocked;
		}
		set
		{
			if (this.isLocked != value)
			{
				this.isLocked = value;
			}
		}
	}

	// Token: 0x06004318 RID: 17176 RVA: 0x001A519C File Offset: 0x001A339C
	public bool TryStackItem(ItemStack itemStack)
	{
		int num = 0;
		for (int i = 0; i < this.Stacks.Length; i++)
		{
			num = itemStack.count;
			if (this.Stacks[i].IsEmpty())
			{
				this.Stacks[i] = itemStack.Clone();
				itemStack.count = 0;
				return true;
			}
			if (this.Stacks[i].itemValue.type == itemStack.itemValue.type && this.Stacks[i].CanStackPartly(ref num))
			{
				this.Stacks[i].count += num;
				itemStack.count -= num;
				if (itemStack.count == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004319 RID: 17177 RVA: 0x001A5250 File Offset: 0x001A3450
	public bool AddItem(ItemStack _itemStack)
	{
		if (!_itemStack.CanMoveTo(XUiC_ItemStack.StackLocationTypes.Workstation, -1))
		{
			return false;
		}
		if (!this.isLocked)
		{
			for (int i = 0; i < this.Stacks.Length; i++)
			{
				if (this.Stacks[i].IsEmpty())
				{
					this.Stacks[i] = _itemStack;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600431A RID: 17178 RVA: 0x001A529F File Offset: 0x001A349F
	public void SetSlots(ItemStack[] _stacks)
	{
		this.Stacks = _stacks;
	}

	// Token: 0x0600431B RID: 17179 RVA: 0x001A52A8 File Offset: 0x001A34A8
	public override void read(PooledBinaryReader _br, byte _version)
	{
		base.read(_br, _version);
		this.isLocked = _br.ReadBoolean();
		this.SetSlots(GameUtils.ReadItemStack(_br));
		this.TargetType = (PowerRangedTrap.TargetTypes)_br.ReadInt32();
	}

	// Token: 0x0600431C RID: 17180 RVA: 0x001A52D6 File Offset: 0x001A34D6
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.isLocked);
		GameUtils.WriteItemStack(_bw, this.Stacks);
		_bw.Write((int)this.TargetType);
	}

	// Token: 0x04003675 RID: 13941
	public ItemStack[] Stacks;

	// Token: 0x04003676 RID: 13942
	public PowerRangedTrap.TargetTypes TargetType = PowerRangedTrap.TargetTypes.Strangers | PowerRangedTrap.TargetTypes.Zombies;

	// Token: 0x04003677 RID: 13943
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool isLocked;

	// Token: 0x02000921 RID: 2337
	[Flags]
	public enum TargetTypes
	{
		// Token: 0x04003679 RID: 13945
		None = 0,
		// Token: 0x0400367A RID: 13946
		Self = 1,
		// Token: 0x0400367B RID: 13947
		Allies = 2,
		// Token: 0x0400367C RID: 13948
		Strangers = 4,
		// Token: 0x0400367D RID: 13949
		Zombies = 8
	}
}
