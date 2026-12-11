using System;
using Audio;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000D78 RID: 3448
[Preserve]
public class ItemActionEntryMarkup : BaseItemActionEntry
{
	// Token: 0x06006859 RID: 26713 RVA: 0x002962F8 File Offset: 0x002944F8
	public ItemActionEntryMarkup(XUiController _controller)
		: base(_controller, "OVERRIDDEN BELOW", "ui_game_symbol_add", BaseItemActionEntry.GamepadShortCut.DPadRight, "", "ui/ui_denied")
	{
		base.ActionName = string.Format(Localization.Get("lblContextActionPrice", false, null), 20);
		TileEntityVendingMachine tileEntityVendingMachine = _controller.xui.Trader.Trader as TileEntityVendingMachine;
		if (tileEntityVendingMachine != null)
		{
			TraderInfo traderInfo = _controller.xui.Trader.TraderData.TraderInfo;
			bool playerOwned = traderInfo.PlayerOwned;
			bool rentable = traderInfo.Rentable;
			this.isOwner = (playerOwned || rentable) && tileEntityVendingMachine.IsUserAllowed(PlatformManager.InternalLocalUserIdentifier);
			return;
		}
		this.isOwner = false;
	}

	// Token: 0x0600685A RID: 26714 RVA: 0x0029639C File Offset: 0x0029459C
	public override void OnActivated()
	{
		XUiC_TraderItemEntry xuiC_TraderItemEntry = (XUiC_TraderItemEntry)base.ItemController;
		TraderData traderData = base.ItemController.xui.Trader.TraderData;
		traderData.PrimaryInventory[xuiC_TraderItemEntry.SlotIndex].IncreaseMarkup();
		traderData.SetModified(base.ItemController.xui.Trader.Trader);
		xuiC_TraderItemEntry.InfoWindow.RefreshBindings();
		base.ItemController.xui.Trader.TraderWindowGroup.RefreshTraderItems();
		Manager.PlayInsidePlayerHead("ui_tab", -1, 0f, false, false);
	}

	// Token: 0x0400506A RID: 20586
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool isOwner;
}
