using System;
using UnityEngine.Scripting;

// Token: 0x02000144 RID: 324
[Preserve]
public class BlockGenerator : BlockPowerSource
{
	// Token: 0x060008EA RID: 2282 RVA: 0x0003E808 File Offset: 0x0003CA08
	public override TileEntityPowerSource CreateTileEntity(Chunk chunk)
	{
		if (this.slotItem == null)
		{
			this.slotItem = ItemClass.GetItemClass(this.SlotItemName, false);
		}
		return new TileEntityPowerSource(chunk)
		{
			PowerItemType = PowerItem.PowerItemTypes.Generator,
			SlotItem = this.slotItem
		};
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0003E83D File Offset: 0x0003CA3D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string GetPowerSourceIcon()
	{
		return "electric_generator";
	}

	// Token: 0x04000998 RID: 2456
	public static FastTags<TagGroup.Global> tag = FastTags<TagGroup.Global>.Parse("gasoline");
}
