using System;
using System.Runtime.CompilerServices;

// Token: 0x0200057D RID: 1405
public abstract class InventoryBase : IInventory
{
	// Token: 0x06002D63 RID: 11619
	public abstract bool AddItem(ItemStack _itemStack);

	// Token: 0x06002D64 RID: 11620
	public abstract bool HasItem(ItemValue _item);

	// Token: 0x06002D65 RID: 11621
	[return: TupleElementNames(new string[] { "anyMoved", "allMoved" })]
	public abstract ValueTuple<bool, bool> TryStackItem(int startIndex, ItemStack _itemStack);

	// Token: 0x06002D66 RID: 11622
	public abstract void PerformActionOnSlots(Action<ItemStack> _action);

	// Token: 0x06002D67 RID: 11623 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public InventoryBase()
	{
	}
}
