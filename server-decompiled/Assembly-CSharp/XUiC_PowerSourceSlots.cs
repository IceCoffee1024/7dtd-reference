using System;
using UnityEngine.Scripting;

// Token: 0x02000FDA RID: 4058
[Preserve]
public class XUiC_PowerSourceSlots : XUiC_ItemStackGrid
{
	// Token: 0x17000F0E RID: 3854
	// (get) Token: 0x06007FB6 RID: 32694 RVA: 0x00309FE2 File Offset: 0x003081E2
	// (set) Token: 0x06007FB7 RID: 32695 RVA: 0x00309FEA File Offset: 0x003081EA
	public TileEntityPowerSource TileEntity
	{
		get
		{
			return this.tileEntity;
		}
		set
		{
			this.tileEntity = value;
			this.SetSlots(this.tileEntity.ItemSlots);
		}
	}

	// Token: 0x06007FB8 RID: 32696 RVA: 0x0030A004 File Offset: 0x00308204
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetRequirements()
	{
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_RequiredItemStack xuiC_RequiredItemStack = this.itemControllers[i] as XUiC_RequiredItemStack;
			if (xuiC_RequiredItemStack != null)
			{
				xuiC_RequiredItemStack.RequiredType = XUiC_RequiredItemStack.RequiredTypes.ItemClass;
				xuiC_RequiredItemStack.SetAllowedItemClassSingle(this.tileEntity.SlotItem);
			}
		}
	}

	// Token: 0x17000F0F RID: 3855
	// (get) Token: 0x06007FB9 RID: 32697 RVA: 0x0006046D File Offset: 0x0005E66D
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Workstation;
		}
	}

	// Token: 0x17000F10 RID: 3856
	// (get) Token: 0x06007FBA RID: 32698 RVA: 0x0030A04D File Offset: 0x0030824D
	// (set) Token: 0x06007FBB RID: 32699 RVA: 0x0030A055 File Offset: 0x00308255
	public XUiC_PowerSourceWindowGroup Owner { get; set; }

	// Token: 0x06007FBC RID: 32700 RVA: 0x00309397 File Offset: 0x00307597
	public virtual void SetSlots(ItemStack[] stacks)
	{
		this.items = stacks;
		base.SetStacks(stacks);
	}

	// Token: 0x06007FBD RID: 32701 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool HasRequirement(Recipe recipe)
	{
		return true;
	}

	// Token: 0x06007FBE RID: 32702 RVA: 0x0030A060 File Offset: 0x00308260
	public override void OnOpen()
	{
		base.OnOpen();
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.OnOpen();
			base.ViewComponent.IsVisible = true;
		}
		this.IsDirty = true;
		this.SetRequirements();
		this.xui.CurrentPowerSourceSlots = this;
		XUiC_PowerSourceSlots.Current = this;
	}

	// Token: 0x06007FBF RID: 32703 RVA: 0x0030A0C0 File Offset: 0x003082C0
	public override void OnClose()
	{
		base.OnClose();
		if (base.ViewComponent != null && base.ViewComponent.IsVisible)
		{
			base.ViewComponent.OnClose();
			base.ViewComponent.IsVisible = false;
		}
		this.IsDirty = true;
		XUiC_PowerSourceSlots.Current = (this.xui.CurrentPowerSourceSlots = null);
	}

	// Token: 0x06007FC0 RID: 32704 RVA: 0x0030A11C File Offset: 0x0030831C
	[PublicizedFrom(EAccessModifier.Internal)]
	public void SetOn(bool isOn)
	{
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_RequiredItemStack xuiC_RequiredItemStack = this.itemControllers[i] as XUiC_RequiredItemStack;
			if (xuiC_RequiredItemStack != null)
			{
				xuiC_RequiredItemStack.ToolLock = isOn;
			}
		}
	}

	// Token: 0x06007FC1 RID: 32705 RVA: 0x0030A154 File Offset: 0x00308354
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		base.UpdateBackend(stackList);
		this.tileEntity.ItemSlots = stackList;
		this.tileEntity.SetSendSlots();
		this.windowGroup.Controller.SetAllChildrenDirty();
	}

	// Token: 0x06007FC2 RID: 32706 RVA: 0x0030A184 File Offset: 0x00308384
	public override void Update(float _dt)
	{
		if (GameManager.Instance == null && GameManager.Instance.World == null)
		{
			return;
		}
		if (this.tileEntity == null)
		{
			return;
		}
		base.Update(_dt);
		if (this.tileEntity.IsOn)
		{
			this.SetSlots(this.tileEntity.ItemSlots);
		}
		base.RefreshBindings();
	}

	// Token: 0x06007FC3 RID: 32707 RVA: 0x0030A1DF File Offset: 0x003083DF
	public void Refresh()
	{
		this.SetSlots(this.tileEntity.ItemSlots);
	}

	// Token: 0x06007FC4 RID: 32708 RVA: 0x0030A1F2 File Offset: 0x003083F2
	[PublicizedFrom(EAccessModifier.Internal)]
	public bool TryAddItemToSlot(ItemClass itemClass, ItemStack itemStack)
	{
		if (itemClass != this.tileEntity.SlotItem)
		{
			return false;
		}
		bool flag = this.tileEntity.TryAddItemToSlot(itemClass, itemStack);
		if (flag)
		{
			this.SetSlots(this.tileEntity.ItemSlots);
		}
		return flag;
	}

	// Token: 0x04005ECE RID: 24270
	public static XUiC_PowerSourceSlots Current;

	// Token: 0x04005ECF RID: 24271
	[PublicizedFrom(EAccessModifier.Private)]
	public TileEntityPowerSource tileEntity;
}
