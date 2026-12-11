using System;
using UnityEngine.Scripting;

// Token: 0x02000146 RID: 326
[Preserve]
public class BlockBatteryBank : BlockPowerSource
{
	// Token: 0x060008F4 RID: 2292 RVA: 0x0003E92B File Offset: 0x0003CB2B
	public override TileEntityPowerSource CreateTileEntity(Chunk chunk)
	{
		if (this.slotItem == null)
		{
			this.slotItem = ItemClass.GetItemClass(this.SlotItemName, false);
		}
		return new TileEntityPowerSource(chunk)
		{
			PowerItemType = PowerItem.PowerItemTypes.BatteryBank,
			SlotItem = this.slotItem
		};
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0003E960 File Offset: 0x0003CB60
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string GetPowerSourceIcon()
	{
		return "battery";
	}
}
