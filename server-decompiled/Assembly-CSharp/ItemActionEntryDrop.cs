using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000D74 RID: 3444
[Preserve]
public class ItemActionEntryDrop : BaseItemActionEntry
{
	// Token: 0x0600684E RID: 26702 RVA: 0x00295E24 File Offset: 0x00294024
	public ItemActionEntryDrop(XUiController _controller)
		: base(_controller, "lblContextActionDrop", "ui_game_symbol_drop", BaseItemActionEntry.GamepadShortCut.DPadDown, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x0600684F RID: 26703 RVA: 0x00295E44 File Offset: 0x00294044
	public override void OnActivated()
	{
		LocalPlayerUI playerUI = base.ItemController.xui.playerUI;
		IItemStackController itemStackController = (IItemStackController)base.ItemController;
		base.ItemController.xui.CollectedItemList.RemoveItemStack(itemStackController.ItemStack);
		GameManager.Instance.ItemDropServer(itemStackController.ItemStack, playerUI.entityPlayer.GetDropPosition(), Vector3.zero, playerUI.entityPlayer.entityId, 60f, false);
		playerUI.entityPlayer.PlayOneShot("itemdropped", false, false, false, null, 1f);
		itemStackController.ItemStack = ItemStack.Empty;
	}

	// Token: 0x06006850 RID: 26704 RVA: 0x00295EE0 File Offset: 0x002940E0
	public override void RefreshEnabled()
	{
		IItemStackController itemStackController = (IItemStackController)base.ItemController;
		bool flag;
		if (!itemStackController.ItemStack.IsEmpty() && itemStackController.ItemStack.itemValue.ItemClass.CanDrop(itemStackController.ItemStack.itemValue))
		{
			XUiC_ItemStack xuiC_ItemStack = base.ItemController as XUiC_ItemStack;
			flag = xuiC_ItemStack == null || !xuiC_ItemStack.StackLock;
		}
		else
		{
			flag = false;
		}
		base.Enabled = flag;
	}

	// Token: 0x06006851 RID: 26705 RVA: 0x00295F4C File Offset: 0x0029414C
	public override void OnDisabledActivate()
	{
		GameManager.ShowTooltip(base.ItemController.xui.playerUI.entityPlayer, "This item cannot be dropped.", false, false, 0f);
	}
}
