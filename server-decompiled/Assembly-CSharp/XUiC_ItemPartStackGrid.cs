using System;
using UnityEngine.Scripting;

// Token: 0x02000F75 RID: 3957
[Preserve]
public class XUiC_ItemPartStackGrid : XUiController
{
	// Token: 0x17000E8B RID: 3723
	// (get) Token: 0x06007BB8 RID: 31672 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Backpack;
		}
	}

	// Token: 0x17000E8C RID: 3724
	// (get) Token: 0x06007BB9 RID: 31673 RVA: 0x002EFD77 File Offset: 0x002EDF77
	// (set) Token: 0x06007BBA RID: 31674 RVA: 0x002EFD7F File Offset: 0x002EDF7F
	public ItemStack CurrentItem
	{
		get
		{
			return this.currentItem;
		}
		set
		{
			this.currentItem = value;
			this.SetParts();
		}
	}

	// Token: 0x17000E8D RID: 3725
	// (get) Token: 0x06007BBB RID: 31675 RVA: 0x002EFD8E File Offset: 0x002EDF8E
	// (set) Token: 0x06007BBC RID: 31676 RVA: 0x002EFD96 File Offset: 0x002EDF96
	public XUiC_AssembleWindow AssembleWindow { get; set; }

	// Token: 0x06007BBD RID: 31677 RVA: 0x002EFDA0 File Offset: 0x002EDFA0
	public override void Init()
	{
		base.Init();
		XUiController[] childrenByType = base.GetChildrenByType<XUiC_ItemPartStack>(null);
		this.itemControllers = childrenByType;
		this.IsDirty = false;
	}

	// Token: 0x06007BBE RID: 31678 RVA: 0x002EFDC9 File Offset: 0x002EDFC9
	public override void Update(float _dt)
	{
		if (GameManager.Instance == null && GameManager.Instance.World == null)
		{
			return;
		}
		base.Update(_dt);
	}

	// Token: 0x06007BBF RID: 31679 RVA: 0x002EFDEC File Offset: 0x002EDFEC
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetParts()
	{
		ItemValue itemValue = this.currentItem.itemValue;
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_ItemPartStack xuiC_ItemPartStack = (XUiC_ItemPartStack)this.itemControllers[i];
			if (i < itemValue.ModificationCount)
			{
				ItemValue modification = itemValue.GetModification(i);
				if (modification != null && modification.ItemClass is ItemClassModifier)
				{
					xuiC_ItemPartStack.SlotType = (modification.ItemClass as ItemClassModifier).Type.ToStringCached<ItemClassModifier.ModifierTypes>().ToLower();
				}
				xuiC_ItemPartStack.SlotChangedEvent -= this.HandleSlotChangedEvent;
				xuiC_ItemPartStack.ItemValue = ((modification != null) ? modification : ItemValue.None);
				xuiC_ItemPartStack.SlotChangedEvent += this.HandleSlotChangedEvent;
				xuiC_ItemPartStack.SlotNumber = i;
				xuiC_ItemPartStack.InfoWindow = childByType;
				xuiC_ItemPartStack.StackLocation = this.StackLocation;
				xuiC_ItemPartStack.ViewComponent.IsVisible = true;
			}
			else
			{
				xuiC_ItemPartStack.ViewComponent.IsVisible = false;
			}
		}
	}

	// Token: 0x06007BC0 RID: 31680 RVA: 0x002EFEEC File Offset: 0x002EE0EC
	public void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		XUiC_ItemPartStack xuiC_ItemPartStack = (XUiC_ItemPartStack)this.itemControllers[slotNumber];
		ItemValue itemValue = (xuiC_ItemPartStack.ItemStack.IsEmpty() ? ItemValue.None : xuiC_ItemPartStack.ItemStack.itemValue);
		if (itemValue.ItemClass != null)
		{
			ItemClassModifier itemClassModifier = itemValue.ItemClass as ItemClassModifier;
			if (itemClassModifier != null)
			{
				if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes) && this.CurrentItem.itemValue.CosmeticModCount > 0)
				{
					this.CurrentItem.itemValue.SetCosmeticMod(0, itemValue);
					goto IL_00A4;
				}
				this.CurrentItem.itemValue.SetModification(slotNumber, itemValue);
				goto IL_00A4;
			}
		}
		this.CurrentItem.itemValue.SetModification(slotNumber, itemValue);
		IL_00A4:
		this.AssembleWindow.ItemStack = this.CurrentItem;
		this.AssembleWindow.OnChanged();
		this.xui.AssembleItem.RefreshAssembleItem();
	}

	// Token: 0x06007BC1 RID: 31681 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateBackend(ItemStack[] stackList)
	{
	}

	// Token: 0x06007BC2 RID: 31682 RVA: 0x002E77C1 File Offset: 0x002E59C1
	public override void OnOpen()
	{
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = true;
		}
		this.IsDirty = true;
	}

	// Token: 0x06007BC3 RID: 31683 RVA: 0x002EFFC9 File Offset: 0x002EE1C9
	public override void OnClose()
	{
		if (base.ViewComponent != null && base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = false;
		}
	}

	// Token: 0x04005BD5 RID: 23509
	[PublicizedFrom(EAccessModifier.Protected)]
	public int curPageIdx;

	// Token: 0x04005BD6 RID: 23510
	[PublicizedFrom(EAccessModifier.Protected)]
	public int numPages;

	// Token: 0x04005BD7 RID: 23511
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController[] itemControllers;

	// Token: 0x04005BD8 RID: 23512
	[PublicizedFrom(EAccessModifier.Protected)]
	public ItemStack[] items;

	// Token: 0x04005BD9 RID: 23513
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack currentItem;
}
