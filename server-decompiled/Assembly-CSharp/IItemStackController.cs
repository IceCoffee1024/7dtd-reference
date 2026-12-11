using System;

// Token: 0x02000D6C RID: 3436
public interface IItemStackController
{
	// Token: 0x17000B27 RID: 2855
	// (get) Token: 0x06006818 RID: 26648
	// (set) Token: 0x06006819 RID: 26649
	ItemStack ItemStack { get; set; }

	// Token: 0x17000B28 RID: 2856
	// (get) Token: 0x0600681A RID: 26650
	// (set) Token: 0x0600681B RID: 26651
	bool IsSelected { get; set; }

	// Token: 0x17000B29 RID: 2857
	// (get) Token: 0x0600681C RID: 26652
	int SlotNumber { get; }

	// Token: 0x17000B2A RID: 2858
	// (get) Token: 0x0600681D RID: 26653
	ItemStackGrid Source { get; }

	// Token: 0x17000B2B RID: 2859
	// (get) Token: 0x0600681E RID: 26654
	XUiC_ItemStack.StackLocationTypes StackLocation { get; }

	// Token: 0x17000B2C RID: 2860
	// (get) Token: 0x0600681F RID: 26655
	// (set) Token: 0x06006820 RID: 26656
	XUiC_ItemInfoWindow InfoWindow { get; set; }

	// Token: 0x17000B2D RID: 2861
	// (get) Token: 0x06006821 RID: 26657
	XUiWindowGroup WindowGroup { get; }

	// Token: 0x17000B2E RID: 2862
	// (get) Token: 0x06006822 RID: 26658
	XUi xui { get; }

	// Token: 0x17000B2F RID: 2863
	// (get) Token: 0x06006823 RID: 26659
	XUiController Controller { get; }

	// Token: 0x06006824 RID: 26660
	void ForceRefreshItemStack();

	// Token: 0x06006825 RID: 26661
	void HandleMoveToPreferredLocation();
}
