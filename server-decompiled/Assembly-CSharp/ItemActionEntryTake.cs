using System;
using UnityEngine.Scripting;

// Token: 0x02000D84 RID: 3460
[Preserve]
public class ItemActionEntryTake : BaseItemActionEntry
{
	// Token: 0x06006883 RID: 26755 RVA: 0x002986FD File Offset: 0x002968FD
	public ItemActionEntryTake(XUiController _controller)
		: base(_controller, "lblContextActionTake", "ui_game_symbol_hand", BaseItemActionEntry.GamepadShortCut.DPadUp, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x06006884 RID: 26756 RVA: 0x0029871C File Offset: 0x0029691C
	public override void RefreshEnabled()
	{
		ItemStack itemStack = this.getItemStack();
		if (itemStack == null || itemStack.itemValue.IsEmpty())
		{
			base.Enabled = false;
			return;
		}
		int num = base.ItemController.xui.PlayerInventory.CountAvailableSpaceForItem(itemStack.itemValue, true);
		base.Enabled = num >= 1;
	}

	// Token: 0x06006885 RID: 26757 RVA: 0x00298774 File Offset: 0x00296974
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack getItemStack()
	{
		XUiController itemController = base.ItemController;
		IItemStackController itemStackController = itemController as IItemStackController;
		ItemStack itemStack;
		if (itemStackController == null)
		{
			XUiC_EquipmentStack xuiC_EquipmentStack = itemController as XUiC_EquipmentStack;
			if (xuiC_EquipmentStack == null)
			{
				XUiC_BasePartStack xuiC_BasePartStack = itemController as XUiC_BasePartStack;
				if (xuiC_BasePartStack == null)
				{
					itemStack = null;
				}
				else
				{
					itemStack = xuiC_BasePartStack.ItemStack;
				}
			}
			else
			{
				itemStack = xuiC_EquipmentStack.ItemStack;
			}
		}
		else
		{
			itemStack = itemStackController.ItemStack;
		}
		return itemStack;
	}

	// Token: 0x06006886 RID: 26758 RVA: 0x002987CC File Offset: 0x002969CC
	public override void OnActivated()
	{
		XUiController itemController = base.ItemController;
		IItemStackController itemStackController = itemController as IItemStackController;
		if (itemStackController != null)
		{
			itemStackController.HandleMoveToPreferredLocation();
			return;
		}
		XUiC_EquipmentStack xuiC_EquipmentStack = itemController as XUiC_EquipmentStack;
		if (xuiC_EquipmentStack != null)
		{
			xuiC_EquipmentStack.HandleMoveToPreferredLocation();
			return;
		}
		XUiC_BasePartStack xuiC_BasePartStack = itemController as XUiC_BasePartStack;
		if (xuiC_BasePartStack == null)
		{
			return;
		}
		xuiC_BasePartStack.HandleMoveToPreferredLocation();
	}
}
