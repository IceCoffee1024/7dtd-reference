using System;
using UnityEngine.Scripting;

// Token: 0x02000A0A RID: 2570
[Preserve]
public class RewardRecipe : BaseReward
{
	// Token: 0x06004C28 RID: 19496 RVA: 0x001DACB6 File Offset: 0x001D8EB6
	public override void SetupReward()
	{
		base.Description = Localization.Get("RewardRecipe_keyword", false, null);
		base.ValueText = base.ID;
		base.Icon = "ui_game_symbol_hammer";
	}

	// Token: 0x06004C29 RID: 19497 RVA: 0x001DACE4 File Offset: 0x001D8EE4
	public override void GiveReward(EntityPlayer player)
	{
		LocalPlayerUI uiforPlayer = LocalPlayerUI.GetUIForPlayer(player as EntityPlayerLocal);
		if (!XUiM_Recipes.GetRecipeIsUnlocked(uiforPlayer.xui, base.ID))
		{
			CraftingManager.UnlockRecipe(base.ID, uiforPlayer.entityPlayer);
		}
	}

	// Token: 0x06004C2A RID: 19498 RVA: 0x001DAD24 File Offset: 0x001D8F24
	public override BaseReward Clone()
	{
		RewardRecipe rewardRecipe = new RewardRecipe();
		base.CopyValues(rewardRecipe);
		return rewardRecipe;
	}

	// Token: 0x06004C2B RID: 19499 RVA: 0x001DAD3F File Offset: 0x001D8F3F
	public override void SetupGlobalRewardSettings()
	{
		CraftingManager.LockRecipe(base.ID, CraftingManager.RecipeLockTypes.Quest);
	}
}
