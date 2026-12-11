using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000576 RID: 1398
public class Bag : InventoryBase
{
	// Token: 0x14000036 RID: 54
	// (add) Token: 0x06002D0B RID: 11531 RVA: 0x001209F4 File Offset: 0x0011EBF4
	// (remove) Token: 0x06002D0C RID: 11532 RVA: 0x00120A2C File Offset: 0x0011EC2C
	public event XUiEvent_BackpackItemsChangedInternal OnBackpackItemsChangedInternal;

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x06002D0D RID: 11533 RVA: 0x00120A61 File Offset: 0x0011EC61
	public ItemStackGrid ItemGrid
	{
		get
		{
			return this.itemGrid;
		}
	}

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x06002D0E RID: 11534 RVA: 0x00120A69 File Offset: 0x0011EC69
	public XUiC_ItemStack.StackLocationTypes StackLocation
	{
		get
		{
			return this.itemGrid.StackLocation;
		}
	}

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x06002D0F RID: 11535 RVA: 0x00120A76 File Offset: 0x0011EC76
	public PackedBoolArray LockedSlots
	{
		get
		{
			return this.itemGrid.SlotLocks;
		}
	}

	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x06002D10 RID: 11536 RVA: 0x00120A83 File Offset: 0x0011EC83
	public PreferenceTracker preferences
	{
		get
		{
			return this.itemGrid.Preferences;
		}
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x06002D11 RID: 11537 RVA: 0x00120A90 File Offset: 0x0011EC90
	public bool Touched
	{
		get
		{
			return this.itemGrid.Touched;
		}
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06002D12 RID: 11538 RVA: 0x00120A9D File Offset: 0x0011EC9D
	public int SlotCount
	{
		get
		{
			return this.itemGrid.Length;
		}
	}

	// Token: 0x06002D13 RID: 11539 RVA: 0x00120AAA File Offset: 0x0011ECAA
	public Bag(Vector2i _containerSize, XUiC_ItemStack.StackLocationTypes _stackLocation, IItemStackGridHolder _holder)
	{
		this.itemGrid = ItemStackGrid.Create(_containerSize, _stackLocation, true, true, _holder);
		this.itemGrid.SlotChanged += this.onSlotChanged;
	}

	// Token: 0x06002D14 RID: 11540 RVA: 0x00120AD9 File Offset: 0x0011ECD9
	public void Write(PooledBinaryWriter bw, StreamModeWrite _eStreamMode)
	{
		bw.Write(2);
		this.itemGrid.Write(bw, _eStreamMode);
	}

	// Token: 0x06002D15 RID: 11541 RVA: 0x00120AEF File Offset: 0x0011ECEF
	public static Bag Read(PooledBinaryReader br, XUiC_ItemStack.StackLocationTypes stackLocation, StreamModeRead _eStreamMode, IItemStackGridHolder _holder)
	{
		return new Bag(new Vector2i(0, 0), stackLocation, _holder).ReadInto(br, _eStreamMode);
	}

	// Token: 0x06002D16 RID: 11542 RVA: 0x00120B08 File Offset: 0x0011ED08
	public Bag ReadInto(PooledBinaryReader br, StreamModeRead _eStreamMode)
	{
		this.isReading = true;
		Bag bag;
		try
		{
			bag = this.readInto(br, _eStreamMode);
		}
		finally
		{
			this.isReading = false;
		}
		return bag;
	}

	// Token: 0x06002D17 RID: 11543 RVA: 0x00120B40 File Offset: 0x0011ED40
	[PublicizedFrom(EAccessModifier.Private)]
	public Bag readInto(PooledBinaryReader br, StreamModeRead _eStreamMode)
	{
		byte b = br.ReadByte();
		if (b >= 2)
		{
			this.itemGrid.ReadInto(br, _eStreamMode);
		}
		else
		{
			int num = (int)br.ReadUInt16();
			ItemStack[] array = ItemStack.CreateArray(num);
			for (int i = 0; i < num; i++)
			{
				array[i].Read(br);
			}
			PackedBoolArray packedBoolArray;
			if (br.ReadBoolean())
			{
				packedBoolArray = new PackedBoolArray(0);
				packedBoolArray.Read(br);
				packedBoolArray.Length = num;
			}
			else
			{
				packedBoolArray = new PackedBoolArray(num);
			}
			bool flag = false;
			PreferenceTracker preferenceTracker = null;
			if (b >= 1)
			{
				flag = br.ReadBoolean();
				if (br.ReadBoolean())
				{
					preferenceTracker = new PreferenceTracker(-1);
					preferenceTracker.Read(br);
				}
			}
			this.itemGrid.Resize(new Vector2i(num, 1));
			this.itemGrid.SetItems(array, false);
			this.itemGrid.SetSlotLocks(packedBoolArray);
			this.itemGrid.SetPreferences(preferenceTracker);
			if (flag)
			{
				this.itemGrid.Touch();
			}
		}
		return this;
	}

	// Token: 0x06002D18 RID: 11544 RVA: 0x00120C2C File Offset: 0x0011EE2C
	public void Clear()
	{
		this.itemGrid.ClearItems();
	}

	// Token: 0x06002D19 RID: 11545 RVA: 0x00120C3C File Offset: 0x0011EE3C
	public List<ItemStack> Resize(Vector2i _newSize)
	{
		int length = this.itemGrid.Length;
		List<ItemStack> list = this.itemGrid.Resize(_newSize);
		if (this.itemGrid.Length != length)
		{
			this.onBackpackChanged();
		}
		return list;
	}

	// Token: 0x06002D1A RID: 11546 RVA: 0x00120C75 File Offset: 0x0011EE75
	public void onSlotChanged(int _index)
	{
		if (this.isReading)
		{
			return;
		}
		this.onBackpackChanged();
	}

	// Token: 0x06002D1B RID: 11547 RVA: 0x00120C86 File Offset: 0x0011EE86
	[PublicizedFrom(EAccessModifier.Private)]
	public void onBackpackChanged()
	{
		XUiEvent_BackpackItemsChangedInternal onBackpackItemsChangedInternal = this.OnBackpackItemsChangedInternal;
		if (onBackpackItemsChangedInternal == null)
		{
			return;
		}
		onBackpackItemsChangedInternal();
	}

	// Token: 0x06002D1C RID: 11548 RVA: 0x00120C98 File Offset: 0x0011EE98
	public bool CanStackNoEmpty(ItemStack _itemStack)
	{
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			int num;
			if (this.itemGrid[i].CanStackPartlyWith(_itemStack, out num))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002D1D RID: 11549 RVA: 0x00120CD4 File Offset: 0x0011EED4
	public bool IsEmpty()
	{
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			if (!this.itemGrid[i].IsEmpty())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002D1E RID: 11550 RVA: 0x00120D10 File Offset: 0x0011EF10
	public bool CanStack(ItemStack _itemStack)
	{
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			if (this.itemGrid[i].IsEmpty() || this.itemGrid[i].CanStackWith(_itemStack, false))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002D1F RID: 11551 RVA: 0x00120D60 File Offset: 0x0011EF60
	[return: TupleElementNames(new string[] { "anyMoved", "allMoved" })]
	public override ValueTuple<bool, bool> TryStackItem(int startIndex, ItemStack _itemStack)
	{
		if (!_itemStack.CanMoveTo(this.StackLocation, -1))
		{
			return new ValueTuple<bool, bool>(false, false);
		}
		int num = 0;
		bool flag = false;
		for (int i = startIndex; i < this.itemGrid.Length; i++)
		{
			num = _itemStack.count;
			if (_itemStack.itemValue.type == this.itemGrid[i].itemValue.type && this.itemGrid[i].CanStackPartly(ref num))
			{
				this.itemGrid[i].count += num;
				_itemStack.count -= num;
				flag = true;
				if (_itemStack.count == 0)
				{
					return new ValueTuple<bool, bool>(true, true);
				}
			}
		}
		return new ValueTuple<bool, bool>(flag, false);
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x00120E20 File Offset: 0x0011F020
	public bool CanTakeItem(ItemStack _itemStack)
	{
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			int num;
			if (this.itemGrid[i].CanStackPartlyWith(_itemStack, out num))
			{
				return true;
			}
			if (this.itemGrid[i].IsEmpty())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x00120E71 File Offset: 0x0011F071
	public void SetSlots(ItemStack[] _slots, bool _resize = true)
	{
		if (_resize)
		{
			this.itemGrid.Resize(new Vector2i(_slots.Length, 1));
		}
		this.itemGrid.SetItems(_slots, false);
		this.onBackpackChanged();
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x00120E9E File Offset: 0x0011F09E
	public void SetSlot(int index, ItemStack _stack)
	{
		if (index >= this.SlotCount)
		{
			return;
		}
		this.itemGrid.SetItem(index, _stack);
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x00120EB8 File Offset: 0x0011F0B8
	public override void PerformActionOnSlots(Action<ItemStack> _action)
	{
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			_action(this.itemGrid[i]);
		}
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x00120EED File Offset: 0x0011F0ED
	public override bool AddItem(ItemStack _itemStack)
	{
		return _itemStack.CanMoveTo(this.StackLocation, -1) && this.itemGrid.AddItem(_itemStack, -1) >= 0;
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x00120F14 File Offset: 0x0011F114
	public int DecItem(ItemValue _itemValue, int _count, bool _ignoreModdedItems = false, IList<ItemStack> _removedItems = null)
	{
		int num = _count;
		int num2 = 0;
		while (_count > 0 && num2 < this.itemGrid.Length)
		{
			ItemStack itemStack = this.itemGrid[num2];
			if (itemStack.itemValue.type == _itemValue.type && (!_ignoreModdedItems || !itemStack.itemValue.HasModSlots || !itemStack.itemValue.HasMods()))
			{
				if (ItemClass.GetForId(itemStack.itemValue.type).CanStack())
				{
					int count = itemStack.count;
					int num3 = ((count >= _count) ? _count : count);
					if (_removedItems != null)
					{
						_removedItems.Add(new ItemStack(itemStack.itemValue.Clone(), num3));
					}
					itemStack.count -= num3;
					_count -= num3;
					if (itemStack.count <= 0)
					{
						itemStack.Clear();
					}
				}
				else
				{
					if (_removedItems != null)
					{
						_removedItems.Add(itemStack.Clone());
					}
					itemStack.Clear();
					_count--;
				}
			}
			num2++;
		}
		return num - _count;
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x00121010 File Offset: 0x0011F210
	public int GetUsedSlotCount()
	{
		int num = 0;
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			if (!this.itemGrid[i].IsEmpty())
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x00121050 File Offset: 0x0011F250
	public int GetItemCount(ItemValue _itemValue, int _seed = -1, int _meta = -1, bool _ignoreModdedItems = true)
	{
		int num = 0;
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			ItemStack itemStack = this.itemGrid[i];
			if ((!_ignoreModdedItems || !itemStack.itemValue.HasModSlots || !itemStack.itemValue.HasMods()) && itemStack.itemValue.type == _itemValue.type && (_seed == -1 || _seed == (int)itemStack.itemValue.Seed) && (_meta == -1 || _meta == itemStack.itemValue.Meta))
			{
				num += itemStack.count;
			}
		}
		return num;
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x001210E4 File Offset: 0x0011F2E4
	public int GetItemCount(FastTags<TagGroup.Global> itemTags, int _seed = -1, int _meta = -1, bool _ignoreModdedItems = true)
	{
		int num = 0;
		for (int i = 0; i < this.itemGrid.Length; i++)
		{
			ItemStack itemStack = this.itemGrid[i];
			if ((!_ignoreModdedItems || !itemStack.itemValue.HasModSlots || !itemStack.itemValue.HasMods()) && !itemStack.itemValue.IsEmpty() && itemStack.itemValue.ItemClass.ItemTags.Test_AnySet(itemTags) && (_seed == -1 || _seed == (int)itemStack.itemValue.Seed) && (_meta == -1 || _meta == itemStack.itemValue.Meta))
			{
				num += itemStack.count;
			}
		}
		return num;
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x0012118D File Offset: 0x0011F38D
	public override bool HasItem(ItemValue _item)
	{
		return this.GetItemCount(_item, -1, -1, true) > 0;
	}

	// Token: 0x04002387 RID: 9095
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte Version = 2;

	// Token: 0x04002389 RID: 9097
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid itemGrid;

	// Token: 0x0400238A RID: 9098
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isReading;
}
