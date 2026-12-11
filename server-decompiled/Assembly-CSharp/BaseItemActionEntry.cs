using System;
using UnityEngine.Scripting;

// Token: 0x02000D6D RID: 3437
[Preserve]
public class BaseItemActionEntry
{
	// Token: 0x17000B30 RID: 2864
	// (get) Token: 0x06006826 RID: 26662 RVA: 0x00294F48 File Offset: 0x00293148
	// (set) Token: 0x06006827 RID: 26663 RVA: 0x00294F50 File Offset: 0x00293150
	public string ActionName { get; set; }

	// Token: 0x17000B31 RID: 2865
	// (get) Token: 0x06006828 RID: 26664 RVA: 0x00294F59 File Offset: 0x00293159
	// (set) Token: 0x06006829 RID: 26665 RVA: 0x00294F61 File Offset: 0x00293161
	public string IconName { get; set; }

	// Token: 0x17000B32 RID: 2866
	// (get) Token: 0x0600682A RID: 26666 RVA: 0x00294F6A File Offset: 0x0029316A
	// (set) Token: 0x0600682B RID: 26667 RVA: 0x00294F72 File Offset: 0x00293172
	public bool Enabled { get; set; }

	// Token: 0x17000B33 RID: 2867
	// (get) Token: 0x0600682C RID: 26668 RVA: 0x00294F7B File Offset: 0x0029317B
	// (set) Token: 0x0600682D RID: 26669 RVA: 0x00294F83 File Offset: 0x00293183
	public string SoundName { get; set; }

	// Token: 0x17000B34 RID: 2868
	// (get) Token: 0x0600682E RID: 26670 RVA: 0x00294F8C File Offset: 0x0029318C
	// (set) Token: 0x0600682F RID: 26671 RVA: 0x00294F94 File Offset: 0x00293194
	public string DisabledSound { get; set; }

	// Token: 0x17000B35 RID: 2869
	// (get) Token: 0x06006830 RID: 26672 RVA: 0x00294F9D File Offset: 0x0029319D
	// (set) Token: 0x06006831 RID: 26673 RVA: 0x00294FA5 File Offset: 0x002931A5
	public XUiController ItemController { get; set; }

	// Token: 0x17000B36 RID: 2870
	// (get) Token: 0x06006832 RID: 26674 RVA: 0x00294FAE File Offset: 0x002931AE
	// (set) Token: 0x06006833 RID: 26675 RVA: 0x00294FB6 File Offset: 0x002931B6
	public XUiC_ItemActionEntry ParentItem { get; set; }

	// Token: 0x17000B37 RID: 2871
	// (get) Token: 0x06006834 RID: 26676 RVA: 0x00294FBF File Offset: 0x002931BF
	// (set) Token: 0x06006835 RID: 26677 RVA: 0x00294FC7 File Offset: 0x002931C7
	public XUiC_ItemActionList ParentActionList { get; set; }

	// Token: 0x17000B38 RID: 2872
	// (get) Token: 0x06006836 RID: 26678 RVA: 0x00294FD0 File Offset: 0x002931D0
	// (set) Token: 0x06006837 RID: 26679 RVA: 0x00294FD8 File Offset: 0x002931D8
	public BaseItemActionEntry.GamepadShortCut ShortCut { get; set; }

	// Token: 0x06006838 RID: 26680 RVA: 0x00294FE4 File Offset: 0x002931E4
	public BaseItemActionEntry(XUiController itemController, string actionName, string spriteName, BaseItemActionEntry.GamepadShortCut shortcut = BaseItemActionEntry.GamepadShortCut.None, string soundName = "crafting/craft_click_craft", string disabledSoundName = "ui/ui_denied")
	{
		this.ItemController = itemController;
		this.ActionName = Localization.Get(actionName, false, null);
		this.IconName = spriteName;
		this.SoundName = soundName;
		this.DisabledSound = disabledSoundName;
		this.Enabled = true;
		this.ShortCut = shortcut;
	}

	// Token: 0x06006839 RID: 26681 RVA: 0x00295032 File Offset: 0x00293232
	public virtual void RefreshEnabled()
	{
		if (this.ItemController is XUiC_ItemStack)
		{
			this.Enabled = !((XUiC_ItemStack)this.ItemController).StackLock;
		}
	}

	// Token: 0x0600683A RID: 26682 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnActivated()
	{
	}

	// Token: 0x0600683B RID: 26683 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnDisabledActivate()
	{
	}

	// Token: 0x0600683C RID: 26684 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnTimerCompleted()
	{
	}

	// Token: 0x0600683D RID: 26685 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void DisableEvents()
	{
	}

	// Token: 0x02000D6E RID: 3438
	public enum GamepadShortCut
	{
		// Token: 0x04005055 RID: 20565
		DPadUp,
		// Token: 0x04005056 RID: 20566
		DPadLeft,
		// Token: 0x04005057 RID: 20567
		DPadRight,
		// Token: 0x04005058 RID: 20568
		DPadDown,
		// Token: 0x04005059 RID: 20569
		None,
		// Token: 0x0400505A RID: 20570
		Max
	}
}
