using System;
using System.Collections.Generic;

// Token: 0x02000585 RID: 1413
public class ItemStackGrid
{
	// Token: 0x06002E06 RID: 11782 RVA: 0x00124958 File Offset: 0x00122B58
	public ItemStackGrid.Address GetAddress()
	{
		if (this.holder == null)
		{
			return default(ItemStackGrid.Address);
		}
		return new ItemStackGrid.Address(this.holder.GetAddress(), this.holder.GetItemStackGridKey(this));
	}

	// Token: 0x14000038 RID: 56
	// (add) Token: 0x06002E07 RID: 11783 RVA: 0x00124994 File Offset: 0x00122B94
	// (remove) Token: 0x06002E08 RID: 11784 RVA: 0x001249CC File Offset: 0x00122BCC
	public event Action<int> SlotChanged;

	// Token: 0x170004F5 RID: 1269
	// (get) Token: 0x06002E09 RID: 11785 RVA: 0x00124A01 File Offset: 0x00122C01
	// (set) Token: 0x06002E0A RID: 11786 RVA: 0x00124A09 File Offset: 0x00122C09
	public Vector2i ContainerSize
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170004F6 RID: 1270
	// (get) Token: 0x06002E0B RID: 11787 RVA: 0x00124A12 File Offset: 0x00122C12
	// (set) Token: 0x06002E0C RID: 11788 RVA: 0x00124A1A File Offset: 0x00122C1A
	public XUiC_ItemStack.StackLocationTypes StackLocation
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x170004F7 RID: 1271
	// (get) Token: 0x06002E0D RID: 11789 RVA: 0x00124A23 File Offset: 0x00122C23
	public int Length
	{
		get
		{
			return this.items.Length;
		}
	}

	// Token: 0x170004F8 RID: 1272
	public ItemStack this[int _index]
	{
		get
		{
			return this.items[_index];
		}
		set
		{
			this.SetItem(_index, value);
		}
	}

	// Token: 0x170004F9 RID: 1273
	// (get) Token: 0x06002E10 RID: 11792 RVA: 0x00124A41 File Offset: 0x00122C41
	public PackedBoolArray SlotLocks
	{
		get
		{
			return this.slotLocks;
		}
	}

	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06002E11 RID: 11793 RVA: 0x00124A49 File Offset: 0x00122C49
	public PreferenceTracker Preferences
	{
		get
		{
			return this.preferences;
		}
	}

	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06002E12 RID: 11794 RVA: 0x00124A51 File Offset: 0x00122C51
	public bool Touched
	{
		get
		{
			return this.worldTimeTouched > 0UL;
		}
	}

	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x06002E13 RID: 11795 RVA: 0x00124A5D File Offset: 0x00122C5D
	// (set) Token: 0x06002E14 RID: 11796 RVA: 0x00124A65 File Offset: 0x00122C65
	public ulong WorldTimeTouched
	{
		get
		{
			return this.worldTimeTouched;
		}
		set
		{
			this.worldTimeTouched = value;
		}
	}

	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x06002E15 RID: 11797 RVA: 0x00124A6E File Offset: 0x00122C6E
	// (set) Token: 0x06002E16 RID: 11798 RVA: 0x00124A76 File Offset: 0x00122C76
	public bool PlayerOwned
	{
		get
		{
			return this.playerOwned;
		}
		set
		{
			this.playerOwned = value;
		}
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x00124A7F File Offset: 0x00122C7F
	public static ItemStackGrid Create(Vector2i _containerSize, XUiC_ItemStack.StackLocationTypes _stackLocation, bool _hasLocks, bool _hasPreferences, IItemStackGridHolder _holder)
	{
		return new ItemStackGrid(_containerSize, _stackLocation, _hasLocks, _hasPreferences, _holder);
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x00124A8C File Offset: 0x00122C8C
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid(Vector2i _containerSize, XUiC_ItemStack.StackLocationTypes _stackLocation, bool _hasLocks, bool _hasPreferences, IItemStackGridHolder _holder)
	{
		this.holder = _holder;
		this.ContainerSize = _containerSize;
		this.StackLocation = _stackLocation;
		int num = _containerSize.x * _containerSize.y;
		this.items = new ItemStack[num];
		for (int i = 0; i < num; i++)
		{
			this.items[i] = this.CreateSlot(i);
		}
		this.slotLocks = (_hasLocks ? new PackedBoolArray(num) : null);
		this.preferences = (_hasPreferences ? new PreferenceTracker(-1) : null);
		this.worldTimeTouched = 0UL;
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x00124B17 File Offset: 0x00122D17
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid()
	{
		this.items = Array.Empty<ItemStack>();
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x00124B2A File Offset: 0x00122D2A
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack CreateSlot(int _slotIndex)
	{
		ItemStack itemStack = new ItemStack();
		itemStack.BindGridSlot(this, _slotIndex);
		return itemStack;
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x00124B39 File Offset: 0x00122D39
	public void OnSlotChanged(int _slotIndex)
	{
		if (!this.suppressChanged)
		{
			Action<int> slotChanged = this.SlotChanged;
			if (slotChanged == null)
			{
				return;
			}
			slotChanged(_slotIndex);
		}
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x00124B54 File Offset: 0x00122D54
	public void Touch()
	{
		this.worldTimeTouched = GameManager.Instance.World.GetWorldTime();
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x00124B6C File Offset: 0x00122D6C
	public void CopyFrom(ItemStackGrid _other, bool _resize = true)
	{
		if (_resize)
		{
			this.Resize(_other.ContainerSize);
		}
		this.suppressChanged = true;
		int num = Utils.FastMin(this.items.Length, _other.items.Length);
		for (int i = 0; i < num; i++)
		{
			ItemStack itemStack = _other.items[i];
			this.items[i].Set(itemStack.itemValue.Clone(), itemStack.count);
		}
		this.suppressChanged = false;
		if (this.slotLocks != null && _other.slotLocks != null && this.slotLocks.Length == _other.slotLocks.Length)
		{
			this.slotLocks.CopyFrom(_other.slotLocks);
		}
		PreferenceTracker preferenceTracker = _other.preferences;
		this.preferences = ((preferenceTracker != null) ? preferenceTracker.Clone() : null);
		this.worldTimeTouched = _other.worldTimeTouched;
		this.playerOwned = _other.playerOwned;
		for (int j = 0; j < num; j++)
		{
			Action<int> slotChanged = this.SlotChanged;
			if (slotChanged != null)
			{
				slotChanged(j);
			}
		}
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x00124C68 File Offset: 0x00122E68
	public List<ItemStack> Resize(Vector2i _containerSize)
	{
		int num = _containerSize.x * _containerSize.y;
		bool flag = num == this.Length;
		this.ContainerSize = _containerSize;
		if (flag)
		{
			return null;
		}
		ItemStack[] array = new ItemStack[num];
		List<ItemStack> list = null;
		for (int i = 0; i < this.items.Length; i++)
		{
			if (i < num)
			{
				array[i] = this.items[i];
			}
			else
			{
				this.items[i].BindGridSlot(null, -1);
				if (!this.items[i].IsEmpty())
				{
					if (list == null)
					{
						list = new List<ItemStack>();
					}
					list.Add(this.items[i]);
				}
			}
		}
		for (int j = this.items.Length; j < num; j++)
		{
			array[j] = this.CreateSlot(j);
		}
		this.items = array;
		if (this.slotLocks != null)
		{
			this.slotLocks.Length = num;
		}
		return list;
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x00124D38 File Offset: 0x00122F38
	public bool Reset()
	{
		if (this.PlayerOwned)
		{
			return false;
		}
		this.Clear();
		this.worldTimeTouched = 0UL;
		return true;
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x00124D53 File Offset: 0x00122F53
	public void Clear()
	{
		this.ClearItems();
		PackedBoolArray packedBoolArray = this.slotLocks;
		if (packedBoolArray != null)
		{
			packedBoolArray.Clear();
		}
		PreferenceTracker preferenceTracker = this.preferences;
		if (preferenceTracker == null)
		{
			return;
		}
		preferenceTracker.Clear();
	}

	// Token: 0x06002E21 RID: 11809 RVA: 0x00124D7C File Offset: 0x00122F7C
	public void SetSlotLocks(PackedBoolArray _slotLocks)
	{
		if (_slotLocks == null)
		{
			this.slotLocks = null;
			return;
		}
		if (_slotLocks.Length != this.Length)
		{
			Log.Error(string.Format("[{0}] Cannot set slot locks. Expected length {1}, received {2}. {3} should be called first.", new object[]
			{
				"ItemStackGrid",
				this.items.Length,
				_slotLocks.Length,
				"Resize"
			}));
			return;
		}
		this.slotLocks = _slotLocks;
	}

	// Token: 0x06002E22 RID: 11810 RVA: 0x00124DED File Offset: 0x00122FED
	public void SetPreferences(PreferenceTracker _preferences)
	{
		this.preferences = _preferences;
	}

	// Token: 0x06002E23 RID: 11811 RVA: 0x00124DF6 File Offset: 0x00122FF6
	public bool IsLocked(int _index)
	{
		return this.slotLocks != null && this.slotLocks[_index];
	}

	// Token: 0x06002E24 RID: 11812 RVA: 0x00124E10 File Offset: 0x00123010
	public bool IsSlotLocked(int _index)
	{
		PackedBoolArray packedBoolArray = this.slotLocks;
		int? num = ((packedBoolArray != null) ? new int?(packedBoolArray.Length) : null);
		return !((_index >= num.GetValueOrDefault()) & (num != null)) && this.slotLocks != null && this.slotLocks[_index];
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x00124E6C File Offset: 0x0012306C
	public void SetLocked(int _index, bool _value)
	{
		if (this.slotLocks == null || this.slotLocks[_index] == _value)
		{
			return;
		}
		this.slotLocks[_index] = _value;
		Action<int> slotChanged = this.SlotChanged;
		if (slotChanged == null)
		{
			return;
		}
		slotChanged(_index);
	}

	// Token: 0x06002E26 RID: 11814 RVA: 0x00124EA4 File Offset: 0x001230A4
	public static ItemStackGrid Read(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		ItemStackGrid itemStackGrid = new ItemStackGrid();
		itemStackGrid.ReadInto(_br, _eStreamMode);
		return itemStackGrid;
	}

	// Token: 0x06002E27 RID: 11815 RVA: 0x00124EB4 File Offset: 0x001230B4
	public void ReadInto(PooledBinaryReader _br, StreamModeRead _eStreamMode)
	{
		ushort num = _br.ReadUInt16();
		Vector2i vector2i = StreamUtils.ReadVector2i(_br);
		int num2 = (int)_br.ReadInt16();
		if (vector2i.x < 0 || vector2i.y < 0 || (long)num2 != (long)vector2i.x * (long)vector2i.y)
		{
			throw new InvalidOperationException(string.Format("[{0}] Stream slot count {1} does not match container size {2}", "ItemStackGrid", num2, vector2i));
		}
		this.Resize(vector2i);
		this.suppressChanged = true;
		for (int i = 0; i < num2; i++)
		{
			this.items[i].Read(_br);
		}
		this.suppressChanged = false;
		if (_br.ReadBoolean())
		{
			if (this.slotLocks == null)
			{
				this.slotLocks = new PackedBoolArray(this.items.Length);
			}
			this.slotLocks.Read(_br);
		}
		else
		{
			this.slotLocks = null;
		}
		if (_br.ReadBoolean())
		{
			if (this.preferences == null)
			{
				this.preferences = new PreferenceTracker(-1);
			}
			this.preferences.Read(_br);
		}
		else
		{
			this.preferences = null;
		}
		if (num >= 2)
		{
			this.worldTimeTouched = _br.ReadUInt64();
			this.playerOwned = _br.ReadBoolean();
		}
	}

	// Token: 0x06002E28 RID: 11816 RVA: 0x00124FD4 File Offset: 0x001231D4
	public void Write(PooledBinaryWriter _bw, StreamModeWrite _eStreamMode)
	{
		_bw.Write(2);
		StreamUtils.Write(_bw, this.ContainerSize);
		_bw.Write((short)this.items.Length);
		for (int i = 0; i < this.items.Length; i++)
		{
			this.items[i].Write(_bw);
		}
		bool flag = this.slotLocks != null;
		_bw.Write(flag);
		if (flag)
		{
			this.slotLocks.Write(_bw);
		}
		bool flag2 = this.preferences != null;
		_bw.Write(flag2);
		if (flag2)
		{
			this.preferences.Write(_bw);
		}
		_bw.Write(this.worldTimeTouched);
		_bw.Write(this.playerOwned);
	}

	// Token: 0x06002E29 RID: 11817 RVA: 0x00124A2D File Offset: 0x00122C2D
	public ItemStack GetItem(int _index)
	{
		return this.items[_index];
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x0012507C File Offset: 0x0012327C
	public ItemStack GetItemClone(int _index)
	{
		return this.items[_index].Clone();
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x0012508B File Offset: 0x0012328B
	public void SetItem(int _index, ItemStack _stack)
	{
		if (_stack == null || _stack.count <= 0)
		{
			this.items[_index].Clear();
			return;
		}
		this.items[_index].Set(_stack.itemValue.Clone(), _stack.count);
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x001250C8 File Offset: 0x001232C8
	public void SetItems(ItemStack[] _items, bool _fireSlotChanged = true)
	{
		if (_items == null || _items.Length != this.Length)
		{
			Log.Error(string.Format("[{0}] Cannot set slots. Expected length {1}, received {2}. {3} should be called first.", new object[]
			{
				"ItemStackGrid",
				this.items.Length,
				(_items != null) ? _items.Length : 0,
				"Resize"
			}));
			return;
		}
		this.suppressChanged = !_fireSlotChanged;
		for (int i = 0; i < _items.Length; i++)
		{
			ItemStack itemStack = _items[i];
			if (itemStack == null)
			{
				this.items[i].Set(ItemValue.None, 0);
			}
			else
			{
				this.items[i].Set(itemStack.itemValue.Clone(), itemStack.count);
			}
		}
		this.suppressChanged = false;
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x00125184 File Offset: 0x00123384
	public int AddItem(ItemStack _itemStack, int _maxIndex = -1)
	{
		for (int i = 0; i < this.items.Length; i++)
		{
			if (this.items[i].CanStackWith(_itemStack, false))
			{
				this.items[i].count += _itemStack.count;
				_itemStack.count = 0;
				return i;
			}
		}
		int num = ((_maxIndex < 0) ? this.items.Length : Utils.FastMin(_maxIndex, this.items.Length));
		for (int j = 0; j < num; j++)
		{
			if (this.items[j].IsEmpty())
			{
				this.items[j].Set(_itemStack.itemValue.Clone(), _itemStack.count);
				return j;
			}
		}
		return -1;
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x00125234 File Offset: 0x00123434
	public int ChangeCount(int _index, int _delta)
	{
		if (_delta == 0)
		{
			return 0;
		}
		ItemStack itemStack = this.items[_index];
		if (itemStack.IsEmpty())
		{
			return 0;
		}
		int num;
		if (_delta > 0)
		{
			num = _delta;
			if (!itemStack.CanStackPartly(ref num))
			{
				return 0;
			}
			itemStack.count += num;
		}
		else
		{
			num = -Utils.FastMin(-_delta, itemStack.count);
			if (itemStack.count + num <= 0)
			{
				itemStack.Clear();
			}
			else
			{
				itemStack.count += num;
			}
		}
		return num;
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x001252AC File Offset: 0x001234AC
	public IList<ItemStack> CopyItemsFrom(ItemStackGrid _source)
	{
		int num = Utils.FastMin(this.items.Length, _source.items.Length);
		for (int i = 0; i < num; i++)
		{
			this.SetItem(i, _source.items[i]);
		}
		List<ItemStack> list = null;
		for (int j = num; j < _source.items.Length; j++)
		{
			ItemStack itemStack = _source.items[j];
			if (!itemStack.IsEmpty())
			{
				if (list == null)
				{
					list = new List<ItemStack>();
				}
				list.Add(itemStack.Clone());
			}
		}
		return list;
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x0012532C File Offset: 0x0012352C
	public ItemStack[] CloneItems()
	{
		ItemStack[] array = new ItemStack[this.items.Length];
		for (int i = 0; i < this.items.Length; i++)
		{
			array[i] = this.items[i].Clone();
		}
		return array;
	}

	// Token: 0x06002E31 RID: 11825 RVA: 0x0012536C File Offset: 0x0012356C
	public void ClearItems()
	{
		for (int i = 0; i < this.items.Length; i++)
		{
			this.items[i].Clear();
		}
	}

	// Token: 0x06002E32 RID: 11826 RVA: 0x00125399 File Offset: 0x00123599
	public void Compact()
	{
		this.suppressChanged = true;
		this.CompactSlots();
		this.suppressChanged = false;
		this.NotifyUnlockedSlotsChanged();
	}

	// Token: 0x06002E33 RID: 11827 RVA: 0x001253B8 File Offset: 0x001235B8
	public void Sort()
	{
		this.suppressChanged = true;
		this.CompactSlots();
		for (int i = 0; i < this.items.Length; i++)
		{
			if (!this.IsLocked(i))
			{
				int num = i;
				for (int j = i + 1; j < this.items.Length; j++)
				{
					if (!this.IsLocked(j) && ItemStackGrid.CompareForSort(this.items[j], this.items[num]) < 0)
					{
						num = j;
					}
				}
				if (num != i)
				{
					this.items[i].SwapWith(this.items[num]);
				}
			}
		}
		this.suppressChanged = false;
		this.NotifyUnlockedSlotsChanged();
	}

	// Token: 0x06002E34 RID: 11828 RVA: 0x00125450 File Offset: 0x00123650
	[PublicizedFrom(EAccessModifier.Private)]
	public void NotifyUnlockedSlotsChanged()
	{
		for (int i = 0; i < this.items.Length; i++)
		{
			if (!this.IsLocked(i))
			{
				Action<int> slotChanged = this.SlotChanged;
				if (slotChanged != null)
				{
					slotChanged(i);
				}
			}
		}
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x0012548C File Offset: 0x0012368C
	[PublicizedFrom(EAccessModifier.Private)]
	public void CompactSlots()
	{
		for (int i = 0; i < this.items.Length; i++)
		{
			ItemStack itemStack = this.items[i];
			if (!this.IsLocked(i))
			{
				if (itemStack.IsEmpty())
				{
					for (int j = i + 1; j < this.items.Length; j++)
					{
						if (!this.IsLocked(j) && !this.items[j].IsEmpty())
						{
							itemStack.SwapWith(this.items[j]);
							break;
						}
					}
					if (itemStack.IsEmpty())
					{
						return;
					}
				}
				ItemClass itemClass = itemStack.itemValue.ItemClass;
				if (itemClass != null && !itemClass.HasQuality)
				{
					int num = itemClass.MaxCount - itemStack.count;
					int num2 = i + 1;
					while (num2 < this.items.Length && num > 0)
					{
						ItemStack itemStack2 = this.items[num2];
						if (!this.IsLocked(num2) && !itemStack2.IsEmpty() && itemStack2.itemValue.type == itemStack.itemValue.type)
						{
							int num3 = Utils.FastMin(itemStack2.count, num);
							itemStack.count += num3;
							itemStack2.count -= num3;
							num -= num3;
							if (itemStack2.count == 0)
							{
								itemStack2.Clear();
							}
						}
						num2++;
					}
				}
			}
		}
	}

	// Token: 0x06002E36 RID: 11830 RVA: 0x001255E4 File Offset: 0x001237E4
	[PublicizedFrom(EAccessModifier.Private)]
	public static int CompareForSort(ItemStack _a, ItemStack _b)
	{
		bool flag = _a.IsEmpty();
		bool flag2 = _b.IsEmpty();
		if (flag || flag2)
		{
			return flag.CompareTo(flag2);
		}
		ItemClass itemClass = _a.itemValue.ItemClass;
		ItemClass itemClass2 = _b.itemValue.ItemClass;
		int num;
		if (itemClass == null || itemClass2 == null)
		{
			num = (itemClass == null).CompareTo(itemClass2 == null);
		}
		else
		{
			bool flag3 = itemClass.IsBlock();
			num = itemClass2.IsBlock().CompareTo(flag3);
			if (num == 0 && !flag3)
			{
				num = string.Compare(itemClass.Groups[0], itemClass2.Groups[0], StringComparison.CurrentCulture);
			}
			if (num == 0)
			{
				num = string.Compare(itemClass.GetLocalizedItemName(), itemClass2.GetLocalizedItemName(), StringComparison.CurrentCulture);
			}
		}
		if (num == 0)
		{
			num = _a.itemValue.Quality.CompareTo(_b.itemValue.Quality);
		}
		if (num == 0)
		{
			num = _b.itemValue.UseTimes.CompareTo(_a.itemValue.UseTimes);
		}
		return num;
	}

	// Token: 0x040023DC RID: 9180
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IItemStackGridHolder holder;

	// Token: 0x040023DD RID: 9181
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 2;

	// Token: 0x040023DE RID: 9182
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack[] items;

	// Token: 0x040023DF RID: 9183
	[PublicizedFrom(EAccessModifier.Private)]
	public PackedBoolArray slotLocks;

	// Token: 0x040023E0 RID: 9184
	[PublicizedFrom(EAccessModifier.Private)]
	public PreferenceTracker preferences;

	// Token: 0x040023E1 RID: 9185
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong worldTimeTouched;

	// Token: 0x040023E2 RID: 9186
	[PublicizedFrom(EAccessModifier.Private)]
	public bool suppressChanged;

	// Token: 0x040023E3 RID: 9187
	[PublicizedFrom(EAccessModifier.Private)]
	public bool playerOwned;

	// Token: 0x02000586 RID: 1414
	public readonly struct Address
	{
		// Token: 0x06002E37 RID: 11831 RVA: 0x001256DF File Offset: 0x001238DF
		public Address(WorldAddress _holderAddress, byte _key)
		{
			this.HolderAddress = _holderAddress;
			this.Key = _key;
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x001256EF File Offset: 0x001238EF
		public ItemStackGrid Resolve()
		{
			IItemStackGridHolder itemStackGridHolder = this.HolderAddress.Resolve<IItemStackGridHolder>();
			if (itemStackGridHolder == null)
			{
				return null;
			}
			return itemStackGridHolder.GetItemStackGrid(this.Key);
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x0012570D File Offset: 0x0012390D
		public void Write(PooledBinaryWriter _bw)
		{
			this.HolderAddress.Write(_bw);
			_bw.Write(this.Key);
		}

		// Token: 0x06002E3A RID: 11834 RVA: 0x00125727 File Offset: 0x00123927
		public static ItemStackGrid.Address Read(PooledBinaryReader _br)
		{
			return new ItemStackGrid.Address(WorldAddress.Read(_br), _br.ReadByte());
		}

		// Token: 0x040023E7 RID: 9191
		public readonly WorldAddress HolderAddress;

		// Token: 0x040023E8 RID: 9192
		public readonly byte Key;
	}
}
