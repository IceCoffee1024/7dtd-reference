using System;

// Token: 0x02000590 RID: 1424
public class PreferenceTracker
{
	// Token: 0x17000518 RID: 1304
	// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x00128F18 File Offset: 0x00127118
	// (set) Token: 0x06002EDA RID: 11994 RVA: 0x00128F20 File Offset: 0x00127120
	public int PlayerID
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000519 RID: 1305
	// (get) Token: 0x06002EDB RID: 11995 RVA: 0x00128F29 File Offset: 0x00127129
	// (set) Token: 0x06002EDC RID: 11996 RVA: 0x00128F31 File Offset: 0x00127131
	public ItemStack[] toolbelt
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x06002EDD RID: 11997 RVA: 0x00128F3A File Offset: 0x0012713A
	// (set) Token: 0x06002EDE RID: 11998 RVA: 0x00128F42 File Offset: 0x00127142
	public ItemStack[] bag
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x06002EDF RID: 11999 RVA: 0x00128F4B File Offset: 0x0012714B
	// (set) Token: 0x06002EE0 RID: 12000 RVA: 0x00128F53 File Offset: 0x00127153
	public ItemValue[] equipment
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x00128F5C File Offset: 0x0012715C
	public bool AnyPreferences
	{
		get
		{
			return this.toolbelt != null || this.bag != null || this.equipment != null;
		}
	}

	// Token: 0x06002EE2 RID: 12002 RVA: 0x00128F79 File Offset: 0x00127179
	public PreferenceTracker(int playerId)
	{
		this.PlayerID = playerId;
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x00128F88 File Offset: 0x00127188
	public PreferenceTracker Clone()
	{
		PreferenceTracker preferenceTracker = new PreferenceTracker(this.PlayerID);
		preferenceTracker.toolbelt = ((this.toolbelt != null) ? ItemStack.Clone(this.toolbelt) : null);
		preferenceTracker.bag = ((this.bag != null) ? ItemStack.Clone(this.bag) : null);
		if (this.equipment != null)
		{
			preferenceTracker.equipment = new ItemValue[this.equipment.Length];
			for (int i = 0; i < this.equipment.Length; i++)
			{
				preferenceTracker.equipment[i] = this.equipment[i].Clone();
			}
		}
		return preferenceTracker;
	}

	// Token: 0x06002EE4 RID: 12004 RVA: 0x0012901D File Offset: 0x0012721D
	public void CopyFrom(PreferenceTracker _other)
	{
		this.PlayerID = _other.PlayerID;
		this.toolbelt = _other.toolbelt;
		this.bag = _other.bag;
		this.equipment = _other.equipment;
	}

	// Token: 0x06002EE5 RID: 12005 RVA: 0x00129050 File Offset: 0x00127250
	public void SetToolbelt(ItemStack[] _itemStacks, Predicate<ItemStack> _includeCondition)
	{
		if (_itemStacks == null || _itemStacks.Length == 0)
		{
			return;
		}
		this.toolbelt = new ItemStack[_itemStacks.Length];
		for (int i = 0; i < this.toolbelt.Length; i++)
		{
			if (_includeCondition(_itemStacks[i]))
			{
				this.toolbelt[i] = _itemStacks[i].Clone();
			}
			else
			{
				this.toolbelt[i] = new ItemStack();
			}
		}
	}

	// Token: 0x06002EE6 RID: 12006 RVA: 0x001290B0 File Offset: 0x001272B0
	public void SetBag(ItemStackGrid _itemStacks, Predicate<ItemStack> _includeCondition)
	{
		if (_itemStacks == null || _itemStacks.Length == 0)
		{
			return;
		}
		this.bag = new ItemStack[_itemStacks.Length];
		for (int i = 0; i < this.bag.Length; i++)
		{
			if (_includeCondition(_itemStacks[i]))
			{
				this.bag[i] = _itemStacks[i].Clone();
			}
			else
			{
				this.bag[i] = new ItemStack();
			}
		}
	}

	// Token: 0x06002EE7 RID: 12007 RVA: 0x00129120 File Offset: 0x00127320
	public void SetEquipment(ItemValue[] _itemValues, Predicate<ItemValue> _includeCondition)
	{
		if (_itemValues == null && _itemValues.Length != 0)
		{
			return;
		}
		this.equipment = new ItemValue[_itemValues.Length];
		for (int i = 0; i < this.equipment.Length; i++)
		{
			if (_includeCondition(_itemValues[i]))
			{
				this.equipment[i] = _itemValues[i].Clone();
			}
			else
			{
				this.equipment[i] = new ItemValue();
			}
		}
	}

	// Token: 0x06002EE8 RID: 12008 RVA: 0x00129180 File Offset: 0x00127380
	public void Clear()
	{
		this.toolbelt.ClearItemStackArray();
		this.bag.ClearItemStackArray();
		this.equipment.ClearItemValueArray();
	}

	// Token: 0x06002EE9 RID: 12009 RVA: 0x001291A4 File Offset: 0x001273A4
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(this.PlayerID);
		bool flag = this.toolbelt != null && this.toolbelt.Length != 0;
		_bw.Write(flag);
		if (flag)
		{
			GameUtils.WriteItemStack(_bw, this.toolbelt);
		}
		bool flag2 = this.equipment != null && this.equipment.Length != 0;
		_bw.Write(flag2);
		if (flag2)
		{
			GameUtils.WriteItemValueArray(_bw, this.equipment);
		}
		bool flag3 = this.bag != null && this.bag.Length != 0;
		_bw.Write(flag3);
		if (flag3)
		{
			GameUtils.WriteItemStack(_bw, this.bag);
		}
	}

	// Token: 0x06002EEA RID: 12010 RVA: 0x00129244 File Offset: 0x00127444
	public void Read(PooledBinaryReader _br)
	{
		this.PlayerID = _br.ReadInt32();
		if (_br.ReadBoolean())
		{
			this.toolbelt = GameUtils.ReadItemStack(_br);
		}
		if (_br.ReadBoolean())
		{
			this.equipment = GameUtils.ReadItemValueArray(_br);
		}
		if (_br.ReadBoolean())
		{
			this.bag = GameUtils.ReadItemStack(_br);
		}
	}
}
