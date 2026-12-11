using System;
using UnityEngine.Scripting;

// Token: 0x02000D75 RID: 3445
[Preserve]
public class ItemActionEntryEquip : BaseItemActionEntry
{
	// Token: 0x06006852 RID: 26706 RVA: 0x00295F74 File Offset: 0x00294174
	public ItemActionEntryEquip(XUiController _controller)
		: base(_controller, "lblContextActionEquip", "ui_game_symbol_knife", BaseItemActionEntry.GamepadShortCut.DPadUp, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x06006853 RID: 26707 RVA: 0x00295F94 File Offset: 0x00294194
	public override void RefreshEnabled()
	{
		XUi xui = base.ItemController.xui;
		EntityPlayerLocal entityPlayer = xui.playerUI.entityPlayer;
		Inventory toolbelt = xui.PlayerInventory.Toolbelt;
		base.Enabled = !entityPlayer.AttachedToEntity && !toolbelt.IsHandBusy();
	}

	// Token: 0x06006854 RID: 26708 RVA: 0x00295FE4 File Offset: 0x002941E4
	public override void OnActivated()
	{
		XUi xui = base.ItemController.xui;
		XUiM_PlayerInventory playerInventory = xui.PlayerInventory;
		Inventory toolbelt = playerInventory.Toolbelt;
		int focusedItemIdx = playerInventory.Toolbelt.GetFocusedItemIdx();
		ItemStack itemStack = playerInventory.Toolbelt.GetItem(focusedItemIdx).Clone();
		ItemStack itemStack2 = ((IItemStackController)base.ItemController).ItemStack.Clone();
		if (xui.AssembleItem.CurrentItemStackController != null)
		{
			XUiC_ItemStack currentItemStackController = xui.AssembleItem.CurrentItemStackController;
			if (currentItemStackController.StackLocation == XUiC_ItemStack.StackLocationTypes.ToolBelt && currentItemStackController.SlotNumber == focusedItemIdx)
			{
				return;
			}
		}
		if (itemStack.Equals(itemStack2) || (!itemStack.IsEmpty() && itemStack.itemValue.ItemClass.IsQuestItem))
		{
			return;
		}
		toolbelt.SuppressToolBeltUsageLog = true;
		toolbelt.SetItem(focusedItemIdx, new ItemStack(new ItemValue(ItemClass.GetItem("UselessThing", false).GetItemId(), false), 1));
		toolbelt.SuppressToolBeltUsageLog = false;
		toolbelt.Hand.OnUpdate();
		((IItemStackController)base.ItemController).ItemStack = ItemStack.Empty;
		if (!xui.PlayerInventory.AddItem(itemStack))
		{
			((IItemStackController)base.ItemController).ItemStack = itemStack;
		}
		toolbelt.ToolBeltPreviousItem = itemStack.itemValue;
		toolbelt.SetItem(focusedItemIdx, itemStack2);
		toolbelt.ToolBeltPreviousItem = null;
		toolbelt.Hand.OnUpdate();
		toolbelt.SetHoldingItemIdx(focusedItemIdx);
	}
}
