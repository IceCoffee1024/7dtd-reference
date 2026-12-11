using System;

// Token: 0x02000583 RID: 1411
public static class ItemStackExtensions
{
	// Token: 0x06002E02 RID: 11778 RVA: 0x001248F4 File Offset: 0x00122AF4
	public static int GetArrayHashCode(this ItemStack[] _items)
	{
		if (_items == null)
		{
			return 0;
		}
		int num = 17;
		for (int i = 0; i < _items.Length; i++)
		{
			int num2 = ((_items[i] != null) ? _items[i].GetHashCode() : 0);
			num = num * 31 + num2;
		}
		return num;
	}

	// Token: 0x06002E03 RID: 11779 RVA: 0x00124930 File Offset: 0x00122B30
	public static void ClearItemStackArray(this ItemStack[] _items)
	{
		if (_items == null)
		{
			return;
		}
		for (int i = 0; i < _items.Length; i++)
		{
			_items[i] = ItemStack.Empty;
		}
	}
}
