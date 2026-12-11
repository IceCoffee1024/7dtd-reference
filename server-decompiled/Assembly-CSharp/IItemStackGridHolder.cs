using System;

// Token: 0x02000584 RID: 1412
public interface IItemStackGridHolder : IHasWorldAddress
{
	// Token: 0x06002E04 RID: 11780
	byte GetItemStackGridKey(ItemStackGrid _grid);

	// Token: 0x06002E05 RID: 11781
	ItemStackGrid GetItemStackGrid(byte _key);
}
