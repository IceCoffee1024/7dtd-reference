using System;
using UnityEngine.Scripting;

// Token: 0x02000F76 RID: 3958
[Preserve]
public class XUiC_ItemCosmeticStackGrid : XUiController
{
	// Token: 0x17000E8E RID: 3726
	// (get) Token: 0x06007BC5 RID: 31685 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Backpack;
		}
	}

	// Token: 0x17000E8F RID: 3727
	// (get) Token: 0x06007BC6 RID: 31686 RVA: 0x002EFFEC File Offset: 0x002EE1EC
	// (set) Token: 0x06007BC7 RID: 31687 RVA: 0x002EFFF4 File Offset: 0x002EE1F4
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

	// Token: 0x17000E90 RID: 3728
	// (get) Token: 0x06007BC8 RID: 31688 RVA: 0x002F0003 File Offset: 0x002EE203
	// (set) Token: 0x06007BC9 RID: 31689 RVA: 0x002F000B File Offset: 0x002EE20B
	public XUiC_AssembleWindow AssembleWindow { get; set; }

	// Token: 0x06007BCA RID: 31690 RVA: 0x002F0014 File Offset: 0x002EE214
	public override void Init()
	{
		base.Init();
		XUiController[] childrenByType = base.GetChildrenByType<XUiC_ItemCosmeticStack>(null);
		this.itemControllers = childrenByType;
		this.IsDirty = false;
	}

	// Token: 0x06007BCB RID: 31691 RVA: 0x002EFDC9 File Offset: 0x002EDFC9
	public override void Update(float _dt)
	{
		if (GameManager.Instance == null && GameManager.Instance.World == null)
		{
			return;
		}
		base.Update(_dt);
	}

	// Token: 0x06007BCC RID: 31692 RVA: 0x002F0040 File Offset: 0x002EE240
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetParts()
	{
		ItemValue itemValue = this.currentItem.itemValue;
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_ItemCosmeticStack xuiC_ItemCosmeticStack = (XUiC_ItemCosmeticStack)this.itemControllers[i];
			if (i < itemValue.CosmeticModCount)
			{
				ItemValue cosmeticMod = itemValue.GetCosmeticMod(i);
				if (cosmeticMod != null && cosmeticMod.ItemClass is ItemClassModifier)
				{
					xuiC_ItemCosmeticStack.SlotType = (cosmeticMod.ItemClass as ItemClassModifier).Type.ToStringCached<ItemClassModifier.ModifierTypes>().ToLower();
				}
				xuiC_ItemCosmeticStack.SlotChangedEvent -= this.HandleSlotChangedEvent;
				xuiC_ItemCosmeticStack.ItemValue = ((cosmeticMod != null) ? cosmeticMod : ItemValue.None);
				xuiC_ItemCosmeticStack.SlotChangedEvent += this.HandleSlotChangedEvent;
				xuiC_ItemCosmeticStack.SlotNumber = i;
				xuiC_ItemCosmeticStack.InfoWindow = childByType;
				xuiC_ItemCosmeticStack.StackLocation = this.StackLocation;
				xuiC_ItemCosmeticStack.ViewComponent.IsVisible = true;
			}
			else
			{
				xuiC_ItemCosmeticStack.ViewComponent.IsVisible = false;
			}
		}
	}

	// Token: 0x06007BCD RID: 31693 RVA: 0x002F0140 File Offset: 0x002EE340
	public void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		XUiC_ItemCosmeticStack xuiC_ItemCosmeticStack = (XUiC_ItemCosmeticStack)this.itemControllers[slotNumber];
		ItemValue itemValue = (xuiC_ItemCosmeticStack.ItemStack.IsEmpty() ? ItemValue.None : xuiC_ItemCosmeticStack.ItemStack.itemValue);
		if (itemValue.ItemClass != null)
		{
			ItemClassModifier itemClassModifier = itemValue.ItemClass as ItemClassModifier;
			if (itemClassModifier != null)
			{
				if (!itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes) && this.CurrentItem.itemValue.ModificationCount > 0)
				{
					for (int i = 0; i < this.CurrentItem.itemValue.ModificationCount; i++)
					{
						ItemValue modification = this.CurrentItem.itemValue.GetModification(i);
						if (modification == null || modification.IsEmpty())
						{
							this.CurrentItem.itemValue.SetModification(i, itemValue);
							break;
						}
					}
					goto IL_00E7;
				}
				this.CurrentItem.itemValue.SetCosmeticMod(slotNumber, itemValue);
				goto IL_00E7;
			}
		}
		this.CurrentItem.itemValue.SetCosmeticMod(slotNumber, itemValue);
		IL_00E7:
		this.AssembleWindow.ItemStack = this.CurrentItem;
		this.AssembleWindow.OnChanged();
		this.xui.AssembleItem.RefreshAssembleItem();
	}

	// Token: 0x06007BCE RID: 31694 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateBackend(ItemStack[] stackList)
	{
	}

	// Token: 0x06007BCF RID: 31695 RVA: 0x002E77C1 File Offset: 0x002E59C1
	public override void OnOpen()
	{
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = true;
		}
		this.IsDirty = true;
	}

	// Token: 0x06007BD0 RID: 31696 RVA: 0x002EFFC9 File Offset: 0x002EE1C9
	public override void OnClose()
	{
		if (base.ViewComponent != null && base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = false;
		}
	}

	// Token: 0x04005BDB RID: 23515
	[PublicizedFrom(EAccessModifier.Protected)]
	public int curPageIdx;

	// Token: 0x04005BDC RID: 23516
	[PublicizedFrom(EAccessModifier.Protected)]
	public int numPages;

	// Token: 0x04005BDD RID: 23517
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiController[] itemControllers;

	// Token: 0x04005BDE RID: 23518
	[PublicizedFrom(EAccessModifier.Protected)]
	public ItemStack[] items;

	// Token: 0x04005BDF RID: 23519
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack currentItem;
}
