using System;
using System.Runtime.CompilerServices;

// Token: 0x0200057C RID: 1404
public interface IInventory
{
	// Token: 0x06002D60 RID: 11616
	bool AddItem(ItemStack _itemStack);

	// Token: 0x06002D61 RID: 11617
	[return: TupleElementNames(new string[] { "anyMoved", "allMoved" })]
	ValueTuple<bool, bool> TryStackItem(int _startIndex, ItemStack _itemStack);

	// Token: 0x06002D62 RID: 11618
	bool HasItem(ItemValue _item);
}
