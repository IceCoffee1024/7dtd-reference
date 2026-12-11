using System;
using UnityEngine.Scripting;

// Token: 0x02000D81 RID: 3457
[Preserve]
public class ItemActionEntryShowChallenge : BaseItemActionEntry
{
	// Token: 0x0600687A RID: 26746 RVA: 0x00298484 File Offset: 0x00296684
	public ItemActionEntryShowChallenge(XUiController controller, RecipeUnlockData unlockData)
		: base(controller, "Challenge", "ui_game_symbol_challenge", BaseItemActionEntry.GamepadShortCut.DPadUp, "crafting/craft_click_craft", "ui/ui_denied")
	{
		this.UnlockData = unlockData;
		base.ActionName = Localization.Get("challenge", false, null);
		base.IconName = "ui_game_symbol_challenge";
	}

	// Token: 0x0600687B RID: 26747 RVA: 0x00296AFE File Offset: 0x00294CFE
	public override void RefreshEnabled()
	{
		base.Enabled = true;
	}

	// Token: 0x0600687C RID: 26748 RVA: 0x002984D4 File Offset: 0x002966D4
	public override void OnActivated()
	{
		XUi xui = base.ItemController.xui;
		xui.playerUI.windowManager.Close(XUiC_LootWindowGroup.ID);
		XUiC_WindowSelector.OpenSelectorAndWindow(xui.playerUI.entityPlayer, "challenges");
		XUiC_ChallengeEntryListWindow childByType = xui.GetChildByType<XUiC_ChallengeEntryListWindow>();
		if (childByType != null)
		{
			childByType.SetSelectedByUnlockData(this.UnlockData);
		}
	}

	// Token: 0x04005082 RID: 20610
	public RecipeUnlockData UnlockData;
}
