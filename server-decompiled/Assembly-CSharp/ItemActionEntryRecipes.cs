using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000D7A RID: 3450
[Preserve]
public class ItemActionEntryRecipes : BaseItemActionEntry
{
	// Token: 0x0600685F RID: 26719 RVA: 0x00296AE0 File Offset: 0x00294CE0
	public ItemActionEntryRecipes(XUiController _controller)
		: base(_controller, "lblContextActionRecipes", "ui_game_symbol_hammer", BaseItemActionEntry.GamepadShortCut.DPadLeft, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x06006860 RID: 26720 RVA: 0x00296AFE File Offset: 0x00294CFE
	public override void RefreshEnabled()
	{
		base.Enabled = true;
	}

	// Token: 0x06006861 RID: 26721 RVA: 0x00296B08 File Offset: 0x00294D08
	public override void OnActivated()
	{
		XUi xui = base.ItemController.xui;
		xui.playerUI.windowManager.Close(XUiC_LootWindowGroup.ID);
		List<XUiC_RecipeList> childrenByType = xui.GetChildrenByType<XUiC_RecipeList>();
		XUiC_RecipeList xuiC_RecipeList = null;
		for (int i = 0; i < childrenByType.Count; i++)
		{
			if (childrenByType[i].WindowGroup != null && childrenByType[i].WindowGroup.isShowing)
			{
				xuiC_RecipeList = childrenByType[i];
				break;
			}
		}
		if (xuiC_RecipeList == null)
		{
			XUiC_WindowSelector.OpenSelectorAndWindow(xui.playerUI.entityPlayer, "crafting");
			xuiC_RecipeList = xui.GetChildByType<XUiC_RecipeList>();
		}
		ItemStack itemStack = ItemStack.Empty;
		IItemStackController itemStackController = base.ItemController as IItemStackController;
		if (itemStackController != null)
		{
			itemStack = itemStackController.ItemStack;
		}
		if (xuiC_RecipeList != null)
		{
			xuiC_RecipeList.SetRecipeDataByIngredientStack(itemStack);
		}
	}
}
