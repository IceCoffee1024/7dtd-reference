using System;

// Token: 0x020002DB RID: 731
public class CraftCompleteData
{
	// Token: 0x060014FC RID: 5372 RVA: 0x0007EDEB File Offset: 0x0007CFEB
	public CraftCompleteData()
	{
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x0007EE0C File Offset: 0x0007D00C
	public CraftCompleteData(int crafterEntityID, ItemStack craftedItemStack, string recipeName, string itemScrapped, int craftExpGain, ushort recipeUsedCount)
	{
		this.CrafterEntityID = crafterEntityID;
		this.CraftedItemStack = craftedItemStack;
		this.RecipeName = recipeName;
		this.ItemScrapped = itemScrapped;
		this.RecipeUsedCount = recipeUsedCount;
		this.CraftExpGain = craftExpGain;
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x0007EE64 File Offset: 0x0007D064
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(1);
		_bw.Write(this.CrafterEntityID);
		this.CraftedItemStack.Write(_bw);
		_bw.Write(this.RecipeName);
		_bw.Write(this.CraftExpGain);
		_bw.Write(this.RecipeUsedCount);
		_bw.Write(this.ItemScrapped);
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x0007EEC0 File Offset: 0x0007D0C0
	public void Read(PooledBinaryReader _br)
	{
		_br.ReadUInt16();
		this.CrafterEntityID = _br.ReadInt32();
		this.CraftedItemStack = new ItemStack().Read(_br);
		this.RecipeName = _br.ReadString();
		this.CraftExpGain = _br.ReadInt32();
		this.RecipeUsedCount = _br.ReadUInt16();
		this.ItemScrapped = _br.ReadString();
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x0007EF24 File Offset: 0x0007D124
	public void ReadLegacy(PooledBinaryReader _br)
	{
		this.CrafterEntityID = _br.ReadInt32();
		this.CraftedItemStack = new ItemStack().Read(_br);
		this.RecipeName = _br.ReadString();
		this.CraftExpGain = _br.ReadInt32();
		this.RecipeUsedCount = _br.ReadUInt16();
		this.ItemScrapped = _br.ReadString();
	}

	// Token: 0x04000DF5 RID: 3573
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 1;

	// Token: 0x04000DF6 RID: 3574
	public int CrafterEntityID;

	// Token: 0x04000DF7 RID: 3575
	public ItemStack CraftedItemStack;

	// Token: 0x04000DF8 RID: 3576
	public string RecipeName = "";

	// Token: 0x04000DF9 RID: 3577
	public string ItemScrapped = "";

	// Token: 0x04000DFA RID: 3578
	public ushort RecipeUsedCount;

	// Token: 0x04000DFB RID: 3579
	public int CraftExpGain;
}
