using System;

// Token: 0x02000589 RID: 1417
public static class ItemValueExtensions
{
	// Token: 0x06002EA5 RID: 11941 RVA: 0x001278D4 File Offset: 0x00125AD4
	public static ItemValue[] CloneItemValueArray(this ItemValue[] _items)
	{
		if (_items == null)
		{
			return null;
		}
		ItemValue[] array = new ItemValue[_items.Length];
		for (int i = 0; i < _items.Length; i++)
		{
			ItemValue[] array2 = array;
			int num = i;
			ItemValue itemValue = _items[i];
			array2[num] = ((itemValue != null) ? itemValue.Clone() : null);
		}
		return array;
	}

	// Token: 0x06002EA6 RID: 11942 RVA: 0x00127910 File Offset: 0x00125B10
	public static void ClearItemValueArray(this ItemValue[] _items)
	{
		if (_items == null)
		{
			return;
		}
		for (int i = 0; i < _items.Length; i++)
		{
			_items[i] = ItemValue.None;
		}
	}
}
