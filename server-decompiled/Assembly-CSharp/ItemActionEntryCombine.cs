using System;
using UnityEngine.Scripting;

// Token: 0x02000D71 RID: 3441
[Preserve]
public class ItemActionEntryCombine : BaseItemActionEntry
{
	// Token: 0x06006845 RID: 26693 RVA: 0x0029553C File Offset: 0x0029373C
	public ItemActionEntryCombine(XUiController _controller)
		: base(_controller, "xuiCombine", "ui_game_symbol_add", BaseItemActionEntry.GamepadShortCut.DPadUp, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x06006846 RID: 26694 RVA: 0x0029555C File Offset: 0x0029375C
	public override void RefreshEnabled()
	{
		XUi xui = base.ItemController.xui;
		if (xui.CurrentCombineGrid == null)
		{
			base.Enabled = false;
			return;
		}
		base.Enabled = xui.CurrentCombineGrid.HasEmptySlot();
	}

	// Token: 0x06006847 RID: 26695 RVA: 0x00295598 File Offset: 0x00293798
	public override void OnActivated()
	{
		XUi xui = base.ItemController.xui;
		if (xui.CurrentCombineGrid == null)
		{
			return;
		}
		XUiC_ItemStack xuiC_ItemStack = (XUiC_ItemStack)base.ItemController;
		if (xui.CurrentCombineGrid.TryAddItemToSlot(xuiC_ItemStack.ItemStack.itemValue.ItemClass, xuiC_ItemStack.ItemStack))
		{
			xuiC_ItemStack.ItemStack = ItemStack.Empty;
		}
	}
}
