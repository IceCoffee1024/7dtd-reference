using System;

// Token: 0x0200116E RID: 4462
public class XUiM_Workstation : XUiModel
{
	// Token: 0x17001063 RID: 4195
	// (get) Token: 0x06008CA2 RID: 36002 RVA: 0x0035AC57 File Offset: 0x00358E57
	public TileEntityWorkstation TileEntity
	{
		get
		{
			return this.tileEntity;
		}
	}

	// Token: 0x06008CA3 RID: 36003 RVA: 0x0035AC5F File Offset: 0x00358E5F
	public XUiM_Workstation(TileEntityWorkstation _te)
	{
		this.tileEntity = _te;
	}

	// Token: 0x06008CA4 RID: 36004 RVA: 0x0035AC6E File Offset: 0x00358E6E
	public bool GetIsBurning()
	{
		return this.tileEntity.IsBurning;
	}

	// Token: 0x06008CA5 RID: 36005 RVA: 0x0035AC7B File Offset: 0x00358E7B
	public bool GetIsBesideWater()
	{
		return this.tileEntity.IsBesideWater;
	}

	// Token: 0x06008CA6 RID: 36006 RVA: 0x0035AC88 File Offset: 0x00358E88
	public void SetIsBurning(bool _isBurning)
	{
		this.tileEntity.IsBurning = _isBurning;
		this.tileEntity.ResetTickTime();
	}

	// Token: 0x06008CA7 RID: 36007 RVA: 0x0035ACA1 File Offset: 0x00358EA1
	public ItemStack[] GetInputStacks()
	{
		return this.tileEntity.Input;
	}

	// Token: 0x06008CA8 RID: 36008 RVA: 0x0035ACAE File Offset: 0x00358EAE
	public void SetInputStacks(ItemStack[] _itemStacks)
	{
		this.tileEntity.Input = _itemStacks;
	}

	// Token: 0x06008CA9 RID: 36009 RVA: 0x0035ACBC File Offset: 0x00358EBC
	public void SetInputInSlot(int _idx, ItemStack _itemStack)
	{
		this.tileEntity.Input[_idx] = _itemStack.Clone();
	}

	// Token: 0x06008CAA RID: 36010 RVA: 0x0035ACD1 File Offset: 0x00358ED1
	public ItemStack[] GetOutputStacks()
	{
		return this.tileEntity.Output;
	}

	// Token: 0x06008CAB RID: 36011 RVA: 0x0035ACDE File Offset: 0x00358EDE
	public void SetOutputStacks(ItemStack[] _itemStacks)
	{
		this.tileEntity.Output = _itemStacks;
	}

	// Token: 0x06008CAC RID: 36012 RVA: 0x0035ACEC File Offset: 0x00358EEC
	public void SetOutputInSlot(int _idx, ItemStack _itemStack)
	{
		this.tileEntity.Output[_idx] = _itemStack.Clone();
	}

	// Token: 0x06008CAD RID: 36013 RVA: 0x0035AD01 File Offset: 0x00358F01
	public ItemStack[] GetToolStacks()
	{
		return this.tileEntity.Tools;
	}

	// Token: 0x06008CAE RID: 36014 RVA: 0x0035AD0E File Offset: 0x00358F0E
	public void SetToolStacks(ItemStack[] _itemStacks)
	{
		this.tileEntity.Tools = _itemStacks;
	}

	// Token: 0x06008CAF RID: 36015 RVA: 0x0035AD1C File Offset: 0x00358F1C
	public void SetToolInSlot(int _idx, ItemStack _itemStack)
	{
		this.tileEntity.Tools[_idx] = _itemStack.Clone();
	}

	// Token: 0x06008CB0 RID: 36016 RVA: 0x0035AD31 File Offset: 0x00358F31
	public ItemStack[] GetFuelStacks()
	{
		return this.tileEntity.Fuel;
	}

	// Token: 0x06008CB1 RID: 36017 RVA: 0x0035AD3E File Offset: 0x00358F3E
	public void SetFuelStacks(ItemStack[] _itemStacks)
	{
		this.tileEntity.Fuel = _itemStacks;
	}

	// Token: 0x06008CB2 RID: 36018 RVA: 0x0035AD4C File Offset: 0x00358F4C
	public void SetFuelInSlot(int _idx, ItemStack _itemStack)
	{
		this.tileEntity.Fuel[_idx] = _itemStack.Clone();
	}

	// Token: 0x06008CB3 RID: 36019 RVA: 0x0035AD61 File Offset: 0x00358F61
	public float GetBurnTimeLeft()
	{
		if (this.tileEntity.BurnTimeLeft == 0f)
		{
			return 0f;
		}
		return this.tileEntity.BurnTimeLeft + 0.5f;
	}

	// Token: 0x06008CB4 RID: 36020 RVA: 0x0035AD8C File Offset: 0x00358F8C
	public float GetTotalBurnTimeLeft()
	{
		if (this.tileEntity.BurnTotalTimeLeft == 0f)
		{
			return 0f;
		}
		return this.tileEntity.BurnTotalTimeLeft + 0.5f;
	}

	// Token: 0x06008CB5 RID: 36021 RVA: 0x0035ADB7 File Offset: 0x00358FB7
	public RecipeQueueItem[] GetRecipeQueueItems()
	{
		return this.tileEntity.Queue;
	}

	// Token: 0x06008CB6 RID: 36022 RVA: 0x0035ADC4 File Offset: 0x00358FC4
	public void SetRecipeQueueItems(RecipeQueueItem[] _queueStacks)
	{
		this.tileEntity.Queue = _queueStacks;
	}

	// Token: 0x06008CB7 RID: 36023 RVA: 0x0035ADD2 File Offset: 0x00358FD2
	public void SetQueueInSlot(int _idx, RecipeQueueItem _queueStack)
	{
		this.tileEntity.Queue[_idx] = _queueStack;
	}

	// Token: 0x06008CB8 RID: 36024 RVA: 0x0035ADE2 File Offset: 0x00358FE2
	public void SetUserAccessing(bool _isUserAccessing)
	{
		this.tileEntity.SetUserAccessing(_isUserAccessing);
	}

	// Token: 0x06008CB9 RID: 36025 RVA: 0x0035ADF0 File Offset: 0x00358FF0
	public string[] GetMaterialNames()
	{
		return this.tileEntity.MaterialNames;
	}

	// Token: 0x040067FB RID: 26619
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly TileEntityWorkstation tileEntity;
}
