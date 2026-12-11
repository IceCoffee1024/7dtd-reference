using System;
using System.Collections.Generic;

// Token: 0x02000581 RID: 1409
public class ItemStack
{
	// Token: 0x170004F2 RID: 1266
	// (get) Token: 0x06002DDB RID: 11739 RVA: 0x00124173 File Offset: 0x00122373
	public static ItemStack Empty
	{
		get
		{
			return new ItemStack(ItemValue.None, 0);
		}
	}

	// Token: 0x170004F3 RID: 1267
	// (get) Token: 0x06002DDC RID: 11740 RVA: 0x00124180 File Offset: 0x00122380
	// (set) Token: 0x06002DDD RID: 11741 RVA: 0x00124188 File Offset: 0x00122388
	public ItemValue itemValue
	{
		get
		{
			return this.itemValueField;
		}
		set
		{
			if (this.itemValueField == value)
			{
				return;
			}
			ItemValue itemValue = this.itemValueField;
			if (itemValue != null)
			{
				itemValue.BindItemStack(null);
			}
			this.itemValueField = value;
			ItemValue itemValue2 = this.itemValueField;
			if (itemValue2 != null)
			{
				itemValue2.BindItemStack(this);
			}
			this.NotifyChanged();
		}
	}

	// Token: 0x170004F4 RID: 1268
	// (get) Token: 0x06002DDE RID: 11742 RVA: 0x001241C5 File Offset: 0x001223C5
	// (set) Token: 0x06002DDF RID: 11743 RVA: 0x001241CD File Offset: 0x001223CD
	public int count
	{
		get
		{
			return this.countField;
		}
		set
		{
			if (this.countField == value)
			{
				return;
			}
			this.countField = value;
			this.NotifyChanged();
		}
	}

	// Token: 0x06002DE0 RID: 11744 RVA: 0x001241E6 File Offset: 0x001223E6
	public void BindGridSlot(ItemStackGrid _owner, int _slot = -1)
	{
		this.owner = _owner;
		this.ownerSlot = _slot;
	}

	// Token: 0x06002DE1 RID: 11745 RVA: 0x001241F6 File Offset: 0x001223F6
	public void OnValueChanged()
	{
		this.NotifyChanged();
	}

	// Token: 0x06002DE2 RID: 11746 RVA: 0x001241FE File Offset: 0x001223FE
	[PublicizedFrom(EAccessModifier.Private)]
	public void NotifyChanged()
	{
		ItemStackGrid itemStackGrid = this.owner;
		if (itemStackGrid == null)
		{
			return;
		}
		itemStackGrid.OnSlotChanged(this.ownerSlot);
	}

	// Token: 0x06002DE3 RID: 11747 RVA: 0x00124216 File Offset: 0x00122416
	public ItemStack()
	{
		this.itemValue = ItemValue.None;
		this.count = 0;
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x00124237 File Offset: 0x00122437
	public ItemStack(ItemValue _itemValue, int _count)
	{
		this.itemValue = _itemValue;
		this.count = _count;
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x00124254 File Offset: 0x00122454
	public ItemStack Clone()
	{
		if (this.itemValue != null)
		{
			return new ItemStack(this.itemValue.Clone(), this.count);
		}
		return new ItemStack(ItemValue.None, this.count);
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00124288 File Offset: 0x00122488
	public static ItemStack[] CreateArray(int _size)
	{
		ItemStack[] array = new ItemStack[_size];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ItemStack.Empty;
		}
		return array;
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x001242B3 File Offset: 0x001224B3
	public bool IsEmpty()
	{
		return this.count < 1 || this.itemValue.type == 0;
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x001242CE File Offset: 0x001224CE
	public void Clear()
	{
		this.countField = 0;
		this.itemValue.Clear();
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x001242E2 File Offset: 0x001224E2
	public void Set(ItemValue _itemValue, int _count)
	{
		this.countField = _count;
		this.itemValue = _itemValue;
		this.NotifyChanged();
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x001242F8 File Offset: 0x001224F8
	public void SwapWith(ItemStack _other)
	{
		ItemValue itemValue = this.itemValueField;
		int num = this.countField;
		this.itemValueField = _other.itemValueField;
		this.countField = _other.countField;
		_other.itemValueField = itemValue;
		_other.countField = num;
		ItemValue itemValue2 = this.itemValueField;
		if (itemValue2 != null)
		{
			itemValue2.BindItemStack(this);
		}
		ItemValue itemValue3 = _other.itemValueField;
		if (itemValue3 != null)
		{
			itemValue3.BindItemStack(_other);
		}
		this.NotifyChanged();
		_other.NotifyChanged();
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x0012436C File Offset: 0x0012256C
	public static int AddToItemStackArray(ItemStack[] _itemStackArr, ItemStack _itemStack, int maxItemCount = -1)
	{
		int num = -1;
		int num2 = 0;
		while (num == -1 && num2 < _itemStackArr.Length)
		{
			if (_itemStackArr[num2].CanStackWith(_itemStack, false))
			{
				_itemStackArr[num2].count += _itemStack.count;
				_itemStack.count = 0;
				num = num2;
			}
			num2++;
		}
		int num3 = 0;
		while (num == -1 && num3 < _itemStackArr.Length && (maxItemCount == -1 || num3 != maxItemCount))
		{
			if (_itemStackArr[num3].IsEmpty())
			{
				_itemStackArr[num3].Set(_itemStack.itemValue.Clone(), _itemStack.count);
				num = num3;
			}
			num3++;
		}
		return num;
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x001243F7 File Offset: 0x001225F7
	public ItemStack ReadOld(PooledBinaryReader _br)
	{
		this.itemValue.ReadOld(_br);
		this.count = (int)_br.ReadInt16();
		return this;
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x00124412 File Offset: 0x00122612
	public ItemStack Read(PooledBinaryReader _br)
	{
		this.countField = (int)_br.ReadUInt16();
		if (this.countField > 0)
		{
			this.itemValue.Read(_br);
		}
		else
		{
			this.itemValue = ItemValue.None;
		}
		return this;
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x00124444 File Offset: 0x00122644
	public ItemStack ReadDelta(PooledBinaryReader _br, ItemStack _last)
	{
		this.itemValue.Read(_br);
		int num = (int)_br.ReadInt16();
		this.count = _last.count + num;
		return this;
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x00124474 File Offset: 0x00122674
	public void Write(PooledBinaryWriter _bw)
	{
		int num = this.count;
		if (num > 65535)
		{
			num = 65535;
		}
		_bw.Write((ushort)num);
		if (this.count != 0)
		{
			this.itemValue.Write(_bw);
		}
	}

	// Token: 0x06002DF0 RID: 11760 RVA: 0x001244B2 File Offset: 0x001226B2
	public void WriteDelta(PooledBinaryWriter _bw, ItemStack _last)
	{
		this.itemValue.Write(_bw);
		_bw.Write((short)(this.count - _last.count));
		_last.count += this.count - _last.count;
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x001244F0 File Offset: 0x001226F0
	public static ItemStack[] ReadArray(PooledBinaryReader _br)
	{
		int num = (int)_br.ReadInt16();
		if (num == -1)
		{
			return null;
		}
		ItemStack[] array = ItemStack.CreateArray(num);
		for (int i = 0; i < num; i++)
		{
			array[i].Read(_br);
		}
		return array;
	}

	// Token: 0x06002DF2 RID: 11762 RVA: 0x00124528 File Offset: 0x00122728
	public static void WriteArray(PooledBinaryWriter _bw, ItemStack[] _items)
	{
		if (_items == null)
		{
			_bw.Write(-1);
			return;
		}
		_bw.Write((short)_items.Length);
		for (int i = 0; i < _items.Length; i++)
		{
			_items[i].Write(_bw);
		}
	}

	// Token: 0x06002DF3 RID: 11763 RVA: 0x00124564 File Offset: 0x00122764
	public override bool Equals(object _other)
	{
		ItemStack itemStack = _other as ItemStack;
		return itemStack != null && itemStack.count == this.count && itemStack.itemValue.Equals(this.itemValue);
	}

	// Token: 0x06002DF4 RID: 11764 RVA: 0x0012459E File Offset: 0x0012279E
	public override int GetHashCode()
	{
		return this.itemValue.GetHashCode() * 13 + this.count;
	}

	// Token: 0x06002DF5 RID: 11765 RVA: 0x001245B8 File Offset: 0x001227B8
	public int StackTransferCount(ItemStack _other)
	{
		if (_other.itemValue.type != this.itemValue.type)
		{
			return 0;
		}
		return Math.Min(ItemClass.GetForId(this.itemValue.type).MaxCount - this.count, _other.count);
	}

	// Token: 0x06002DF6 RID: 11766 RVA: 0x00124608 File Offset: 0x00122808
	public bool CanStackWith(ItemStack _other, bool allowPartialStack = false)
	{
		int count = _other.count;
		if (_other.itemValue == null || this.itemValue == null || _other.itemValue.type != this.itemValue.type || (this.itemValue.type < Block.ItemsStartHere && !(_other.itemValue.TextureFullArray == this.itemValue.TextureFullArray) && !this.itemValue.IsShapeHelperBlock))
		{
			return false;
		}
		if (!allowPartialStack)
		{
			return this.CanStack(_other.count);
		}
		return this.CanStackPartly(ref count);
	}

	// Token: 0x06002DF7 RID: 11767 RVA: 0x0012469A File Offset: 0x0012289A
	public bool CanStack(int _count)
	{
		return this.itemValue.type == 0 || ItemClass.GetForId(this.itemValue.type).MaxCount >= _count + this.count;
	}

	// Token: 0x06002DF8 RID: 11768 RVA: 0x001246CD File Offset: 0x001228CD
	public bool CanStackPartlyWith(ItemStack _other, out int _count)
	{
		_count = _other.count;
		return this.CanStackWith(_other, true) && this.CanStackPartly(ref _count);
	}

	// Token: 0x06002DF9 RID: 11769 RVA: 0x001246EA File Offset: 0x001228EA
	public bool CanStackPartly(ref int _count)
	{
		if (this.itemValue.type == 0)
		{
			return false;
		}
		_count = Utils.FastMin(ItemClass.GetForId(this.itemValue.type).MaxCount - this.count, _count);
		return _count > 0;
	}

	// Token: 0x06002DFA RID: 11770 RVA: 0x00124728 File Offset: 0x00122928
	public void Deactivate()
	{
		ItemClass forId = ItemClass.GetForId(this.itemValue.type);
		if (forId != null)
		{
			forId.Deactivate(this.itemValue);
		}
	}

	// Token: 0x06002DFB RID: 11771 RVA: 0x00124758 File Offset: 0x00122958
	public static ItemStack[] Clone(IList<ItemStack> _itemStackArr)
	{
		if (_itemStackArr == null)
		{
			return null;
		}
		ItemStack[] array = new ItemStack[_itemStackArr.Count];
		for (int i = 0; i < array.Length; i++)
		{
			ItemStack itemStack = _itemStackArr[i];
			array[i] = ((itemStack != null) ? itemStack.Clone() : ItemStack.Empty);
		}
		return array;
	}

	// Token: 0x06002DFC RID: 11772 RVA: 0x001247A0 File Offset: 0x001229A0
	public static ItemStack[] Clone(ItemStack[] _itemStackArr, int _startIdx, int _length)
	{
		if (_itemStackArr == null)
		{
			return null;
		}
		ItemStack[] array = new ItemStack[_length];
		for (int i = 0; i < _length; i++)
		{
			ItemStack itemStack = ((_startIdx + i < _itemStackArr.Length) ? _itemStackArr[_startIdx + i] : null);
			array[i] = ((itemStack != null) ? itemStack.Clone() : ItemStack.Empty);
		}
		return array;
	}

	// Token: 0x06002DFD RID: 11773 RVA: 0x001247EC File Offset: 0x001229EC
	public static ItemStack FromString(string _s)
	{
		ItemStack empty = ItemStack.Empty;
		int num = _s.IndexOf("=");
		if (num >= 0)
		{
			int num2 = 0;
			if (int.TryParse(_s.Substring(num + 1), out num2))
			{
				empty.count = num2;
			}
			_s = _s.Substring(0, num);
		}
		else
		{
			empty.count = 1;
		}
		empty.itemValue = ItemClass.GetItem(_s, false);
		return empty;
	}

	// Token: 0x06002DFE RID: 11774 RVA: 0x0012484C File Offset: 0x00122A4C
	public override string ToString()
	{
		ItemValue itemValue = this.itemValue;
		return ((itemValue != null) ? itemValue.ToString() : null) + " cnt=" + this.count.ToString();
	}

	// Token: 0x06002DFF RID: 11775 RVA: 0x00124884 File Offset: 0x00122A84
	public static bool IsEmpty(ItemStack[] _slots)
	{
		if (_slots == null || _slots.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < _slots.Length; i++)
		{
			if (!_slots[i].IsEmpty())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002E00 RID: 11776 RVA: 0x001248B8 File Offset: 0x00122AB8
	public bool CanMoveTo(XUiC_ItemStack.StackLocationTypes locationType, int slotNumber = -1)
	{
		bool flag = true;
		ItemClass itemClass = this.itemValue.ItemClass;
		if (itemClass != null)
		{
			flag = itemClass.CanMoveToLocation(locationType, slotNumber);
		}
		return flag;
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x001248E0 File Offset: 0x00122AE0
	public void AdjustForSandboxOptions()
	{
		ItemValue itemValue = this.itemValue;
		if (itemValue == null)
		{
			return;
		}
		itemValue.AdjustForSandboxOptions();
	}

	// Token: 0x040023D3 RID: 9171
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid owner;

	// Token: 0x040023D4 RID: 9172
	[PublicizedFrom(EAccessModifier.Private)]
	public int ownerSlot = -1;

	// Token: 0x040023D5 RID: 9173
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue itemValueField;

	// Token: 0x040023D6 RID: 9174
	[PublicizedFrom(EAccessModifier.Private)]
	public int countField;

	// Token: 0x02000582 RID: 1410
	public enum EnumDragType
	{
		// Token: 0x040023D8 RID: 9176
		DragTypeStart,
		// Token: 0x040023D9 RID: 9177
		DragTypeAdd,
		// Token: 0x040023DA RID: 9178
		DragTypeExchange,
		// Token: 0x040023DB RID: 9179
		DragTypeOther
	}
}
