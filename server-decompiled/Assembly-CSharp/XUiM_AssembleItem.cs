using System;
using Services.Analytics.Events;

// Token: 0x0200114F RID: 4431
public class XUiM_AssembleItem : XUiModel
{
	// Token: 0x17001055 RID: 4181
	// (get) Token: 0x06008B9B RID: 35739 RVA: 0x00354741 File Offset: 0x00352941
	// (set) Token: 0x06008B9C RID: 35740 RVA: 0x00354749 File Offset: 0x00352949
	public ItemStack CurrentItem
	{
		get
		{
			return this.currentItem;
		}
		set
		{
			this.currentItem = value;
			if (value != null)
			{
				this.SetPartCount();
			}
		}
	}

	// Token: 0x17001056 RID: 4182
	// (get) Token: 0x06008B9D RID: 35741 RVA: 0x0035475B File Offset: 0x0035295B
	// (set) Token: 0x06008B9E RID: 35742 RVA: 0x00354763 File Offset: 0x00352963
	public XUiC_ItemStack CurrentItemStackController
	{
		get
		{
			return this.currentItemStackController;
		}
		set
		{
			if (this.currentItemStackController != null)
			{
				this.currentItemStackController.AssembleLock = false;
			}
			this.currentItemStackController = value;
			if (this.currentItemStackController != null)
			{
				this.currentItemStackController.AssembleLock = true;
			}
		}
	}

	// Token: 0x17001057 RID: 4183
	// (get) Token: 0x06008B9F RID: 35743 RVA: 0x00354794 File Offset: 0x00352994
	// (set) Token: 0x06008BA0 RID: 35744 RVA: 0x0035479C File Offset: 0x0035299C
	public XUiC_EquipmentStack CurrentEquipmentStackController
	{
		get
		{
			return this.currentEquipmentStackController;
		}
		set
		{
			this.currentEquipmentStackController = value;
		}
	}

	// Token: 0x17001058 RID: 4184
	// (get) Token: 0x06008BA1 RID: 35745 RVA: 0x003547A5 File Offset: 0x003529A5
	// (set) Token: 0x06008BA2 RID: 35746 RVA: 0x003547AD File Offset: 0x003529AD
	public int PartCount
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06008BA3 RID: 35747 RVA: 0x003547B8 File Offset: 0x003529B8
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetPartCount()
	{
		this.PartCount = 0;
		for (int i = 0; i < this.CurrentItem.itemValue.ModificationCount; i++)
		{
			if (this.CurrentItem.itemValue.GetModification(i) == null)
			{
				this.CurrentItem.itemValue.SetModification(i, ItemValue.None);
			}
			if (!this.CurrentItem.itemValue.GetModification(i).IsEmpty())
			{
				int partCount = this.PartCount;
				this.PartCount = partCount + 1;
			}
		}
	}

	// Token: 0x06008BA4 RID: 35748 RVA: 0x00354838 File Offset: 0x00352A38
	public void RefreshAssembleItem()
	{
		this.PartCount = 0;
		bool flag = false;
		for (int i = 0; i < this.CurrentItem.itemValue.ModificationCount; i++)
		{
			if (!this.CurrentItem.itemValue.GetModification(i).IsEmpty())
			{
				int partCount = this.PartCount;
				this.PartCount = partCount + 1;
			}
			else
			{
				flag = true;
			}
		}
		if (this.CurrentItemStackController != null)
		{
			Inventory inventory = ((this.CurrentItemStackController.StackLocation == XUiC_ItemStack.StackLocationTypes.ToolBelt) ? this.CurrentItemStackController.xui.PlayerInventory.Toolbelt : null);
			if (inventory != null)
			{
				inventory.ToolBeltChangeType = new ToolBeltUsageEventData.ChangeTypes?(ToolBeltUsageEventData.ChangeTypes.ChangedMod);
			}
			this.CurrentItemStackController.ItemStack = this.CurrentItem;
			if (inventory != null)
			{
				inventory.ToolBeltChangeType = null;
			}
			this.CurrentItemStackController.AssembleLock = true;
		}
		if (this.currentEquipmentStackController != null)
		{
			this.currentEquipmentStackController.ItemStack = this.CurrentItem;
		}
		if (flag)
		{
			QuestEventManager.Current.AssembledItem(this.CurrentItem);
		}
	}

	// Token: 0x06008BA5 RID: 35749 RVA: 0x0035492C File Offset: 0x00352B2C
	public bool AddPartToItem(ItemStack _partStack, out ItemStack _resultStack)
	{
		if (this.CurrentItem == null || this.CurrentItem.IsEmpty())
		{
			_resultStack = _partStack;
			return false;
		}
		ItemClassModifier itemClassModifier = _partStack.itemValue.ItemClass as ItemClassModifier;
		if (itemClassModifier != null)
		{
			if (this.CurrentItem.itemValue.ItemClass.HasAnyTags(itemClassModifier.DisallowedTags))
			{
				_resultStack = _partStack;
				return false;
			}
			if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes))
			{
				for (int i = 0; i < this.CurrentItem.itemValue.CosmeticModCount; i++)
				{
					if (this.CurrentItem.itemValue.GetCosmeticMod(i) != null && this.CurrentItem.itemValue.GetCosmeticMod(i).ItemClass != null)
					{
						ItemClassModifier itemClassModifier2 = this.CurrentItem.itemValue.GetCosmeticMod(i).ItemClass as ItemClassModifier;
						if (itemClassModifier2 != null && itemClassModifier.ModifierTags.Test_AnySet(itemClassModifier2.ModifierTags))
						{
							_resultStack = _partStack;
							return false;
						}
					}
				}
			}
			else
			{
				int num = 0;
				for (int j = 0; j < this.CurrentItem.itemValue.ModificationCount; j++)
				{
					if (this.CurrentItem.itemValue.GetModification(j) != null && this.CurrentItem.itemValue.GetModification(j).ItemClass != null && !itemClassModifier.HasAnyTags(EntityDrone.StorageModifierTags))
					{
						ItemClassModifier itemClassModifier3 = this.CurrentItem.itemValue.GetModification(j).ItemClass as ItemClassModifier;
						if (itemClassModifier3 != null && itemClassModifier.ModifierTags.Test_AnySet(itemClassModifier3.ModifierTags))
						{
							num++;
						}
					}
				}
				if (num >= itemClassModifier.MaxModsAllowed)
				{
					_resultStack = _partStack;
					return false;
				}
			}
		}
		if (this.CurrentItem.itemValue.ItemClass.HasAnyTags(itemClassModifier.InstallableTags))
		{
			if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes))
			{
				if (this.CurrentItem.itemValue.CosmeticModCount > 0)
				{
					for (int k = 0; k < this.CurrentItem.itemValue.CosmeticModCount; k++)
					{
						if (this.CurrentItem.itemValue.GetCosmeticMod(k) == null || this.CurrentItem.itemValue.GetCosmeticMod(k).IsEmpty())
						{
							float num2 = 1f - this.CurrentItem.itemValue.PercentUsesLeft;
							this.CurrentItem.itemValue.SetCosmeticMod(k, _partStack.itemValue.Clone());
							if (this.CurrentItemStackController != null)
							{
								XUiC_AssembleWindowGroup.GetWindowGroup(this.CurrentItemStackController.xui).ItemStack = this.CurrentItem;
							}
							if (this.currentEquipmentStackController != null)
							{
								XUiC_AssembleWindowGroup.GetWindowGroup(this.CurrentEquipmentStackController.xui).ItemStack = this.CurrentItem;
							}
							this.RefreshAssembleItem();
							if (this.CurrentItem.itemValue.MaxUseTimes > 0)
							{
								this.CurrentItem.itemValue.UseTimes = (float)((int)(num2 * (float)this.CurrentItem.itemValue.MaxUseTimes));
							}
							this.UpdateAssembleWindow();
							_resultStack = ItemStack.Empty;
							return true;
						}
					}
				}
			}
			else if (this.CurrentItem.itemValue.ModificationCount > 0)
			{
				for (int l = 0; l < this.CurrentItem.itemValue.ModificationCount; l++)
				{
					if (this.CurrentItem.itemValue.GetModification(l) == null || this.CurrentItem.itemValue.GetModification(l).IsEmpty())
					{
						float num3 = 1f - this.CurrentItem.itemValue.PercentUsesLeft;
						this.CurrentItem.itemValue.SetModification(l, _partStack.itemValue.Clone());
						if (this.CurrentItemStackController != null)
						{
							XUiC_AssembleWindowGroup.GetWindowGroup(this.CurrentItemStackController.xui).ItemStack = this.CurrentItem;
						}
						if (this.currentEquipmentStackController != null)
						{
							XUiC_AssembleWindowGroup.GetWindowGroup(this.CurrentEquipmentStackController.xui).ItemStack = this.CurrentItem;
						}
						this.RefreshAssembleItem();
						if (this.CurrentItem.itemValue.MaxUseTimes > 0)
						{
							this.CurrentItem.itemValue.UseTimes = (float)((int)(num3 * (float)this.CurrentItem.itemValue.MaxUseTimes));
						}
						this.UpdateAssembleWindow();
						_resultStack = ItemStack.Empty;
						return true;
					}
				}
			}
		}
		_resultStack = _partStack;
		return false;
	}

	// Token: 0x06008BA6 RID: 35750 RVA: 0x00354D6F File Offset: 0x00352F6F
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateAssembleWindow()
	{
		if (this.AssembleWindow != null)
		{
			this.AssembleWindow.ItemStack = this.CurrentItem;
			this.AssembleWindow.OnChanged();
		}
	}

	// Token: 0x04006793 RID: 26515
	public XUiC_AssembleWindow AssembleWindow;

	// Token: 0x04006794 RID: 26516
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack currentItem;

	// Token: 0x04006795 RID: 26517
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ItemStack currentItemStackController;

	// Token: 0x04006796 RID: 26518
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_EquipmentStack currentEquipmentStackController;
}
