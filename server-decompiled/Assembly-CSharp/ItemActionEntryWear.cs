using System;
using UnityEngine.Scripting;

// Token: 0x02000D8C RID: 3468
[Preserve]
public class ItemActionEntryWear : BaseItemActionEntry
{
	// Token: 0x0600689F RID: 26783 RVA: 0x002995A9 File Offset: 0x002977A9
	public ItemActionEntryWear(XUiController _controller)
		: base(_controller, "lblContextActionWear", "ui_game_symbol_shirt", BaseItemActionEntry.GamepadShortCut.DPadUp, "crafting/craft_click_craft", "ui/ui_denied")
	{
	}

	// Token: 0x060068A0 RID: 26784 RVA: 0x002995C8 File Offset: 0x002977C8
	public override void OnActivated()
	{
		XUiM_PlayerEquipment playerEquipment = base.ItemController.xui.PlayerEquipment;
		ItemStack itemStack = ((IItemStackController)base.ItemController).ItemStack.Clone();
		((IItemStackController)base.ItemController).ItemStack = playerEquipment.EquipItem(itemStack);
	}
}
