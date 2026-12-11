using System;
using UnityEngine.Scripting;

// Token: 0x02000F12 RID: 3858
[Preserve]
public class XUiC_CollectorFuelGrid : XUiC_VariableHeightGrid, ITileEntityChangedListener
{
	// Token: 0x17000E37 RID: 3639
	// (get) Token: 0x0600785F RID: 30815 RVA: 0x002D9FB0 File Offset: 0x002D81B0
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			XUiC_ItemStack.StackLocationTypes stackLocationTypes = XUiC_ItemStack.StackLocationTypes.CollectorFuel;
			if (this.fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
			{
				stackLocationTypes = XUiC_ItemStack.StackLocationTypes.CollectorCatalysts;
			}
			return stackLocationTypes;
		}
	}

	// Token: 0x06007860 RID: 30816 RVA: 0x002D9FD0 File Offset: 0x002D81D0
	public override void OnOpen()
	{
		base.OnOpen();
		XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
		if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
		{
			this.xui.CurrentCollectorFuelGrid = this;
			return;
		}
		if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
		{
			return;
		}
		this.xui.currentCollectorCatalystGrid = this;
	}

	// Token: 0x06007861 RID: 30817 RVA: 0x002DA00C File Offset: 0x002D820C
	public override void OnClose()
	{
		base.OnClose();
		XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
		if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
		{
			this.xui.CurrentCollectorFuelGrid = null;
			return;
		}
		if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
		{
			return;
		}
		this.xui.currentCollectorCatalystGrid = null;
	}

	// Token: 0x06007862 RID: 30818 RVA: 0x002DA048 File Offset: 0x002D8248
	public override bool ParseAttribute(string _name, string _value)
	{
		bool flag;
		if (_name == "fuelbehavior")
		{
			if (!Enum.TryParse<XUiC_CollectorFuelGrid.FuelBehavior>(_value, out this.fuelBehavior))
			{
				this.fuelBehavior = XUiC_CollectorFuelGrid.FuelBehavior.Fuel;
			}
			flag = true;
		}
		else
		{
			flag = base.ParseAttribute(_name, _value);
		}
		return flag;
	}

	// Token: 0x06007863 RID: 30819 RVA: 0x002DA088 File Offset: 0x002D8288
	public bool TryAddFuel(ItemClass newItemClass, ItemStack newItemStack)
	{
		string text = "";
		string[] array = new string[0];
		XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
		if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
		{
			if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
			{
				array = this.tileEntity.GetCatalystTypes();
			}
		}
		else
		{
			array = this.tileEntity.GetFuelTypes();
		}
		foreach (string text2 in array)
		{
			if (newItemClass.Name == text2)
			{
				text = text2;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			int num = 0;
			fuelBehavior = this.fuelBehavior;
			if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
			{
				if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
				{
					num = this.tileEntity.CatalystGridLength;
				}
			}
			else
			{
				num = this.tileEntity.FuelGridLength;
			}
			for (int j = 0; j < num; j++)
			{
				XUiC_ItemStack xuiC_ItemStack = this.itemControllers[j];
				if (xuiC_ItemStack.ItemStack.IsEmpty())
				{
					xuiC_ItemStack.ItemStack = newItemStack.Clone();
					newItemStack.count = 0;
					break;
				}
				int num2 = xuiC_ItemStack.ItemStack.StackTransferCount(newItemStack);
				xuiC_ItemStack.ItemStack.count += num2;
				newItemStack.count -= num2;
				if (newItemStack.count == 0)
				{
					break;
				}
			}
		}
		this.UpdateBackend(this.getUISlots());
		return newItemStack.count == 0;
	}

	// Token: 0x06007864 RID: 30820 RVA: 0x002DA1C4 File Offset: 0x002D83C4
	public override void Init()
	{
		base.Init();
		XUiV_Grid xuiV_Grid = this.viewComponent as XUiV_Grid;
		XUiController childById = this.parent.Parent.GetChildById("slot_preview");
		XUiV_Grid xuiV_Grid2 = childById.ViewComponent as XUiV_Grid;
		base.InitVariableHeightGrids(new XUiV_Grid[] { xuiV_Grid, xuiV_Grid2 });
		XUiController[] childrenById = childById.GetChildrenById("slot", null);
		int num = childrenById.Length;
		this.previewSprites = new XUiV_Sprite[num];
		for (int i = 0; i < num; i++)
		{
			this.previewSprites[i] = childrenById[i].ViewComponent as XUiV_Sprite;
		}
	}

	// Token: 0x06007865 RID: 30821 RVA: 0x002DA260 File Offset: 0x002D8460
	public void SetTileEntity(TileEntityCollector te)
	{
		this.tileEntity = te;
		if (!this.tileEntity.listeners.Contains(this))
		{
			this.tileEntity.listeners.Add(this);
		}
		this.SetStacks(te.FuelSlots);
		this.blockCollector = te.blockValue.Block as BlockCollector;
		string[] array = new string[0];
		string[] array2 = new string[0];
		if (this.blockCollector != null)
		{
			if (this.fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
			{
				base.SetHeight(te.CatalystGridHeight);
				array = this.blockCollector.CatalystTypesSprites;
				array2 = this.blockCollector.CatalystTypesSpriteAtlases;
			}
			else
			{
				base.SetHeight(te.FuelGridHeight);
				array = this.blockCollector.FuelTypesSprites;
				array2 = this.blockCollector.FuelTypesSpriteAtlases;
			}
		}
		int num = array.Length;
		if (num > 0)
		{
			for (int i = 0; i < this.previewSprites.Length; i++)
			{
				int num2 = i % num;
				this.previewSprites[i].SpriteName = array[num2];
				this.previewSprites[i].UIAtlas = array2[num2];
			}
		}
	}

	// Token: 0x06007866 RID: 30822 RVA: 0x002DA36C File Offset: 0x002D856C
	public int GetHeight()
	{
		if (this.tileEntity != null)
		{
			XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
			if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
			{
				return this.tileEntity.FuelGridHeight;
			}
			if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
			{
				return this.tileEntity.CatalystGridHeight;
			}
		}
		return 0;
	}

	// Token: 0x06007867 RID: 30823 RVA: 0x002DA3AC File Offset: 0x002D85AC
	public void OnTileEntityChanged(ITileEntity te)
	{
		TileEntityCollector tileEntityCollector = te as TileEntityCollector;
		if (tileEntityCollector != null && tileEntityCollector == this.tileEntity)
		{
			XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
			if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
			{
				this.SetStacks(tileEntityCollector.FuelSlots);
				base.SetHeight(tileEntityCollector.FuelGridHeight);
				return;
			}
			if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
			{
				return;
			}
			this.SetStacks(tileEntityCollector.CatalystSlots);
			base.SetHeight(tileEntityCollector.CatalystGridHeight);
		}
	}

	// Token: 0x06007868 RID: 30824 RVA: 0x002DA40C File Offset: 0x002D860C
	public override void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		ItemStack[] uislots = this.getUISlots();
		XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
		if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Fuel && fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
		{
			BlockCollector.CatalystConvert[] catalystConverts = this.blockCollector.CatalystConverts;
			for (int i = 0; i < catalystConverts.Length; i++)
			{
				ItemStack itemStack = catalystConverts[i].Convert(stack);
				if (itemStack != null)
				{
					uislots[slotNumber] = itemStack;
					break;
				}
			}
		}
		if (this.items != null)
		{
			this.items[slotNumber] = stack.Clone();
		}
		this.UpdateBackend(uislots);
		fuelBehavior = this.fuelBehavior;
		if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Fuel && fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
		{
			this.SetStacks(this.tileEntity.CatalystSlots);
		}
	}

	// Token: 0x06007869 RID: 30825 RVA: 0x002DA49C File Offset: 0x002D869C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		base.UpdateBackend(stackList);
		XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior = this.fuelBehavior;
		if (fuelBehavior != XUiC_CollectorFuelGrid.FuelBehavior.Fuel)
		{
			if (fuelBehavior == XUiC_CollectorFuelGrid.FuelBehavior.Catalyst)
			{
				this.tileEntity.CatalystSlots = stackList;
			}
		}
		else
		{
			this.tileEntity.FuelSlots = stackList;
		}
		this.tileEntity.SetModified();
		this.windowGroup.Controller.SetAllChildrenDirty();
	}

	// Token: 0x0600786A RID: 30826 RVA: 0x002DA4F5 File Offset: 0x002D86F5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "container_slots")
		{
			_value = this.collectorFuelGridLength.ToString();
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x04005945 RID: 22853
	[PublicizedFrom(EAccessModifier.Protected)]
	public new TileEntityCollector tileEntity;

	// Token: 0x04005946 RID: 22854
	[PublicizedFrom(EAccessModifier.Protected)]
	public BlockCollector blockCollector;

	// Token: 0x04005947 RID: 22855
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_CollectorFuelGrid.FuelBehavior fuelBehavior;

	// Token: 0x04005948 RID: 22856
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite[] previewSprites;

	// Token: 0x04005949 RID: 22857
	[PublicizedFrom(EAccessModifier.Private)]
	public int collectorFuelGridLength;

	// Token: 0x0400594A RID: 22858
	public XUiC_CollectorFuelWindow Owner;

	// Token: 0x02000F13 RID: 3859
	[PublicizedFrom(EAccessModifier.Private)]
	public enum FuelBehavior
	{
		// Token: 0x0400594C RID: 22860
		Fuel,
		// Token: 0x0400594D RID: 22861
		Catalyst
	}
}
