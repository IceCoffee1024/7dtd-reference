using System;

// Token: 0x020002D9 RID: 729
public class CraftingData
{
	// Token: 0x060014F8 RID: 5368 RVA: 0x0007ECC6 File Offset: 0x0007CEC6
	public CraftingData()
	{
		this.items = new ItemStack[0];
		this.outputItems = new ItemStack[0];
		this.breakDownType = CraftingData.BreakdownType.None;
		this.RecipeQueueItems = new RecipeQueueItem[0];
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x0007ECFC File Offset: 0x0007CEFC
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(2);
		int num = this.RecipeQueueItems.Length;
		_bw.Write((byte)num);
		for (int i = 0; i < num; i++)
		{
			if (this.RecipeQueueItems[i] == null)
			{
				this.RecipeQueueItems[i] = new RecipeQueueItem();
			}
			this.RecipeQueueItems[i].Write(_bw);
		}
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x0007ED54 File Offset: 0x0007CF54
	public void Read(PooledBinaryReader _br)
	{
		_br.ReadUInt16();
		int num = (int)_br.ReadByte();
		this.RecipeQueueItems = new RecipeQueueItem[num];
		for (int i = 0; i < num; i++)
		{
			this.RecipeQueueItems[i] = new RecipeQueueItem();
			this.RecipeQueueItems[i].Read(_br);
		}
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x0007EDA4 File Offset: 0x0007CFA4
	public void ReadLegacy(PooledBinaryReader _br)
	{
		int num = (int)_br.ReadByte();
		this.RecipeQueueItems = new RecipeQueueItem[num];
		for (int i = 0; i < num; i++)
		{
			this.RecipeQueueItems[i] = new RecipeQueueItem();
			this.RecipeQueueItems[i].ReadLegacy(_br);
		}
	}

	// Token: 0x04000DE3 RID: 3555
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 2;

	// Token: 0x04000DE4 RID: 3556
	public ItemStack[] items;

	// Token: 0x04000DE5 RID: 3557
	public ItemStack[] outputItems;

	// Token: 0x04000DE6 RID: 3558
	public bool isCrafting;

	// Token: 0x04000DE7 RID: 3559
	public ulong lastWorldTick;

	// Token: 0x04000DE8 RID: 3560
	public int totalLeftToCraft;

	// Token: 0x04000DE9 RID: 3561
	public float currentRecipeTimer;

	// Token: 0x04000DEA RID: 3562
	public Recipe currentRecipeToCraft;

	// Token: 0x04000DEB RID: 3563
	public Recipe lastRecipeToCraft;

	// Token: 0x04000DEC RID: 3564
	public ItemValue repairedItem;

	// Token: 0x04000DED RID: 3565
	public CraftingData.BreakdownType breakDownType;

	// Token: 0x04000DEE RID: 3566
	public bool isItemPlacedByUser;

	// Token: 0x04000DEF RID: 3567
	public ulong savedWorldTick;

	// Token: 0x04000DF0 RID: 3568
	public RecipeQueueItem[] RecipeQueueItems;

	// Token: 0x020002DA RID: 730
	public enum BreakdownType
	{
		// Token: 0x04000DF2 RID: 3570
		None,
		// Token: 0x04000DF3 RID: 3571
		Part,
		// Token: 0x04000DF4 RID: 3572
		Recipe
	}
}
