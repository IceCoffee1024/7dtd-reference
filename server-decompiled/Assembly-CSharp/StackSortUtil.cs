using System;
using System.Collections.Generic;
using UniLinq;

// Token: 0x020014E0 RID: 5344
public static class StackSortUtil
{
	// Token: 0x0600A723 RID: 42787 RVA: 0x003E4BF8 File Offset: 0x003E2DF8
	public static ItemStack[] CombineAndSortStacks(ItemStack[] _stacks, int _ignoreSlots = 0, PackedBoolArray _ignoredSlots = null)
	{
		ItemStack[] array = new ItemStack[_stacks.Length];
		for (int i = 0; i < _stacks.Length; i++)
		{
			array[i] = _stacks[i].Clone();
		}
		_stacks = array;
		for (int j = _ignoreSlots; j < _stacks.Length - 1; j++)
		{
			if (_stacks[j].IsEmpty() && !StackSortUtil.IsIgnoredSlot(_ignoreSlots, _ignoredSlots, j))
			{
				for (int k = j + 1; k < _stacks.Length; k++)
				{
					if (!_stacks[k].IsEmpty() && !StackSortUtil.IsIgnoredSlot(_ignoreSlots, _ignoredSlots, k))
					{
						_stacks[j] = _stacks[k];
						_stacks[k] = ItemStack.Empty;
						break;
					}
				}
			}
			if (!_stacks[j].IsEmpty())
			{
				ItemClass itemClass = _stacks[j].itemValue.ItemClass;
				int num = itemClass.MaxCount - _stacks[j].count;
				if (!itemClass.HasQuality && num != 0)
				{
					for (int l = j + 1; l < _stacks.Length; l++)
					{
						if (!StackSortUtil.IsIgnoredSlot(_ignoreSlots, _ignoredSlots, l))
						{
							if (_stacks[j].itemValue.type == _stacks[l].itemValue.type)
							{
								int num2 = Utils.FastMin(_stacks[l].count, num);
								_stacks[j].count += num2;
								_stacks[l].count -= num2;
								num -= num2;
								if (_stacks[l].count == 0)
								{
									_stacks[l] = ItemStack.Empty;
								}
							}
							if (num == 0)
							{
								break;
							}
						}
					}
				}
			}
		}
		_stacks = StackSortUtil.SortStacks(_stacks, _ignoreSlots, _ignoredSlots);
		return _stacks;
	}

	// Token: 0x0600A724 RID: 42788 RVA: 0x003E4D68 File Offset: 0x003E2F68
	public static ItemStack[] SortStacks(ItemStack[] _stacks, int _ignoreSlots = 0, PackedBoolArray _ignoredSlots = null)
	{
		ItemStack[] array = new ItemStack[_stacks.Length];
		for (int i = 0; i < _stacks.Length; i++)
		{
			if (StackSortUtil.IsIgnoredSlot(_ignoreSlots, _ignoredSlots, i))
			{
				array[i] = _stacks[i];
				_stacks[i] = ItemStack.Empty;
			}
		}
		IEnumerator<ItemStack> enumerator = _stacks.OrderBy<ItemStack, string>(new Func<ItemStack, string>(StackSortUtil.getGroup)).ThenBy<ItemStack, string>(new Func<ItemStack, string>(StackSortUtil.getName)).ThenBy<ItemStack, ushort>((ItemStack _stack) => _stack.itemValue.Quality)
			.ThenByDescending<ItemStack, float>((ItemStack _stack) => _stack.itemValue.UseTimes)
			.GetEnumerator();
		bool flag = enumerator.MoveNext();
		int j = 0;
		while (j < array.Length && flag)
		{
			if (!StackSortUtil.IsIgnoredSlot(_ignoreSlots, _ignoredSlots, j))
			{
				array[j] = enumerator.Current;
				flag = enumerator.MoveNext();
			}
			j++;
		}
		while (j < array.Length)
		{
			array[j] = ItemStack.Empty;
			j++;
		}
		enumerator.Dispose();
		return array;
	}

	// Token: 0x0600A725 RID: 42789 RVA: 0x003E4E6B File Offset: 0x003E306B
	public static bool IsIgnoredSlot(int _ignoreSlots, PackedBoolArray _ignoredSlots, int _slot)
	{
		return _slot < _ignoreSlots || (_ignoredSlots != null && _slot < _ignoredSlots.Length && _ignoredSlots[_slot]);
	}

	// Token: 0x0600A726 RID: 42790 RVA: 0x003E4E88 File Offset: 0x003E3088
	[PublicizedFrom(EAccessModifier.Private)]
	public static string getGroup(ItemStack _stack)
	{
		ItemClass forId = ItemClass.GetForId(_stack.itemValue.type);
		if (forId == null)
		{
			return "zzzzz";
		}
		if (forId.IsBlock())
		{
			return "aaaaa";
		}
		return forId.Groups[0];
	}

	// Token: 0x0600A727 RID: 42791 RVA: 0x003E4EC8 File Offset: 0x003E30C8
	[PublicizedFrom(EAccessModifier.Private)]
	public static string getName(ItemStack _stack)
	{
		ItemClass forId = ItemClass.GetForId(_stack.itemValue.type);
		if (forId == null)
		{
			return "zzzzz";
		}
		return forId.GetLocalizedItemName();
	}
}
