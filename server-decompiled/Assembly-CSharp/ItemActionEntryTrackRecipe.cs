using System;
using UnityEngine.Scripting;

// Token: 0x02000D85 RID: 3461
[Preserve]
public class ItemActionEntryTrackRecipe : BaseItemActionEntry
{
	// Token: 0x06006887 RID: 26759 RVA: 0x00298814 File Offset: 0x00296A14
	public ItemActionEntryTrackRecipe(XUiController _controller, int _craftingTier)
		: base(_controller, "lblContextActionTrack", "ui_game_symbol_compass", BaseItemActionEntry.GamepadShortCut.DPadLeft, "crafting/craft_click_craft", "ui/ui_denied")
	{
		Recipe recipe = ((XUiC_RecipeEntry)base.ItemController).Recipe;
		recipe.craftingTier = _craftingTier;
		this.selectedCraftingTier = _craftingTier;
	}

	// Token: 0x06006888 RID: 26760 RVA: 0x00298860 File Offset: 0x00296A60
	public override void OnActivated()
	{
		Recipe recipe = ((XUiC_RecipeEntry)base.ItemController).Recipe;
		recipe.craftingTier = this.selectedCraftingTier;
		XUi xui = base.ItemController.xui;
		EntityPlayerLocal entityPlayer = xui.playerUI.entityPlayer;
		if (xui.Recipes.TrackedRecipe != recipe || xui.Recipes.TrackedRecipeQuality != this.selectedCraftingTier)
		{
			if (xui.Recipes.TrackedRecipe == null)
			{
				xui.Recipes.SetPreviousTracked(entityPlayer);
			}
			xui.Recipes.TrackedRecipeQuality = this.selectedCraftingTier;
			xui.Recipes.TrackedRecipeCount = 1;
			xui.Recipes.TrackedRecipe = recipe;
			return;
		}
		xui.Recipes.TrackedRecipe = null;
		xui.Recipes.ResetToPreviousTracked(entityPlayer);
	}

	// Token: 0x04005084 RID: 20612
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int selectedCraftingTier;
}
