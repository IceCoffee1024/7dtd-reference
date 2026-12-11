using System;
using UnityEngine.Scripting;

// Token: 0x02000D82 RID: 3458
[Preserve]
public class ItemActionEntryShowCosmetics : BaseItemActionEntry
{
	// Token: 0x0600687D RID: 26749 RVA: 0x0029852B File Offset: 0x0029672B
	public ItemActionEntryShowCosmetics(XUiController _controller)
		: base(_controller, "xuiCosmetics", "ui_game_symbol_wardrobe", BaseItemActionEntry.GamepadShortCut.DPadUp, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x0600687E RID: 26750 RVA: 0x00296AFE File Offset: 0x00294CFE
	public override void RefreshEnabled()
	{
		base.Enabled = true;
	}

	// Token: 0x0600687F RID: 26751 RVA: 0x0029854C File Offset: 0x0029674C
	public override void OnActivated()
	{
		XUiC_EquipmentStack xuiC_EquipmentStack = base.ItemController as XUiC_EquipmentStack;
		if (xuiC_EquipmentStack == null)
		{
			return;
		}
		ItemClassArmor itemClassArmor = xuiC_EquipmentStack.ItemValue.ItemClass as ItemClassArmor;
		if (itemClassArmor == null)
		{
			return;
		}
		XUiC_CharacterCosmeticWindowGroup.Open(base.ItemController.xui, itemClassArmor.EquipSlot);
	}
}
