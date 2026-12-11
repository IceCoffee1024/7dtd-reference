using System;
using UnityEngine.Scripting;

// Token: 0x02000F73 RID: 3955
[Preserve]
public class XUiC_ItemPartStack : XUiC_BasePartStack
{
	// Token: 0x17000E87 RID: 3719
	// (get) Token: 0x06007BA0 RID: 31648 RVA: 0x002EF51E File Offset: 0x002ED71E
	// (set) Token: 0x06007BA1 RID: 31649 RVA: 0x002EF526 File Offset: 0x002ED726
	public ItemValue ItemValue
	{
		get
		{
			return this.itemValue;
		}
		set
		{
			this.itemValue = value;
			base.ItemStack = new ItemStack(value, 1);
		}
	}

	// Token: 0x17000E88 RID: 3720
	// (get) Token: 0x06007BA2 RID: 31650 RVA: 0x002EF53C File Offset: 0x002ED73C
	// (set) Token: 0x06007BA3 RID: 31651 RVA: 0x002EF544 File Offset: 0x002ED744
	public ItemClass ExpectedItemClass
	{
		get
		{
			return this.expectedItemClass;
		}
		set
		{
			this.expectedItemClass = value;
			this.SetEmptySpriteName();
		}
	}

	// Token: 0x06007BA4 RID: 31652 RVA: 0x002EF553 File Offset: 0x002ED753
	public override void Init()
	{
		base.Init();
		this.lblStackMissing = Localization.Get("lblPartStackMissing", false, null);
	}

	// Token: 0x06007BA5 RID: 31653 RVA: 0x002EF56D File Offset: 0x002ED76D
	public override string GetAtlas()
	{
		if (base.ItemStack.IsEmpty())
		{
			return "ItemIconAtlasGreyscale";
		}
		return "ItemIconAtlas";
	}

	// Token: 0x06007BA6 RID: 31654 RVA: 0x002EF588 File Offset: 0x002ED788
	public override string GetPartName()
	{
		if (this.itemClass == null && this.expectedItemClass == null)
		{
			return "";
		}
		if (this.itemClass == null)
		{
			return string.Format(this.lblStackMissing, this.expectedItemClass.GetLocalizedItemName());
		}
		return this.itemClass.GetLocalizedItemName();
	}

	// Token: 0x06007BA7 RID: 31655 RVA: 0x002EF5D5 File Offset: 0x002ED7D5
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetEmptySpriteName()
	{
		if (this.expectedItemClass != null && this.expectedItemClass.Id != 0)
		{
			this.emptySpriteName = this.expectedItemClass.GetIconName();
			return;
		}
		this.emptySpriteName = "";
	}

	// Token: 0x06007BA8 RID: 31656 RVA: 0x002EF60C File Offset: 0x002ED80C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool CanSwap(ItemStack stack)
	{
		ItemClassModifier itemClassModifier = stack.itemValue.ItemClass as ItemClassModifier;
		if (itemClassModifier == null)
		{
			return false;
		}
		ItemValue itemValue = this.xui.AssembleItem.CurrentItem.itemValue;
		ItemClass itemClass = itemValue.ItemClass;
		if (itemClass.HasAnyTags(itemClassModifier.DisallowedTags))
		{
			return false;
		}
		if (!itemClass.HasAnyTags(itemClassModifier.InstallableTags))
		{
			return false;
		}
		if (itemClassModifier.HasAnyTags(EntityDrone.StorageModifierTags))
		{
			return true;
		}
		if (itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes) && itemValue.CosmeticModCount > 0)
		{
			for (int i = 0; i < itemValue.CosmeticModCount; i++)
			{
				if (itemValue.GetCosmeticMod(i) == null || itemValue.GetCosmeticMod(i).IsEmpty())
				{
					return true;
				}
			}
			return false;
		}
		bool flag = itemClassModifier.InstallableTags.IsEmpty || itemClass.HasAnyTags(itemClassModifier.InstallableTags);
		int num = 0;
		ItemClass itemClass2 = base.ItemClass;
		for (int j = 0; j < itemValue.ModificationCount; j++)
		{
			if (itemValue.GetModification(j).ItemClass != null)
			{
				ItemClassModifier itemClassModifier2 = itemValue.GetModification(j).ItemClass as ItemClassModifier;
				if (itemClassModifier2 != null && !itemValue.GetModification(j).Equals(this.itemValue) && itemClassModifier.ModifierTags.Test_AnySet(itemClassModifier2.ModifierTags))
				{
					num++;
				}
			}
		}
		return num < stack.itemValue.ItemClass.MaxModsAllowed && flag && (this.itemValue == null || this.itemValue.type == 0 || (this.itemValue.ItemClass as ItemClassModifier).Type == ItemClassModifier.ModifierTypes.Attachment);
	}

	// Token: 0x06007BA9 RID: 31657 RVA: 0x002EF7A4 File Offset: 0x002ED9A4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool CanRemove()
	{
		bool flag = true;
		ItemClassModifier itemClassModifier = this.itemClass as ItemClassModifier;
		if (itemClassModifier != null)
		{
			flag = flag && itemClassModifier.Type == ItemClassModifier.ModifierTypes.Attachment;
			if (itemClassModifier.ModifierTags.Test_AnySet(EntityVehicle.StorageModifierTags))
			{
				XUiC_VehicleWindowGroup xuiC_VehicleWindowGroup = base.WindowGroup.Controller as XUiC_VehicleWindowGroup;
				if (xuiC_VehicleWindowGroup != null)
				{
					flag = flag && xuiC_VehicleWindowGroup.CurrentVehicleEntity.CanRemoveInventoryMod();
				}
			}
		}
		return flag;
	}

	// Token: 0x06007BAA RID: 31658 RVA: 0x002EF80C File Offset: 0x002EDA0C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SwapItem()
	{
		ItemClassModifier itemClassModifier = this.xui.DragAndDropWindow.CurrentStack.itemValue.ItemClass as ItemClassModifier;
		base.SwapItem();
		if (itemClassModifier != null && itemClassModifier.ModifierTags.Test_AnySet(ItemClassModifier.CosmeticModTypes))
		{
			this.xui.DragAndDropWindow.SetCurrentStack(ItemStack.Empty, true);
			this.xui.DragAndDropWindow.PickUpType = base.StackLocation;
		}
	}

	// Token: 0x04005BCF RID: 23503
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue itemValue;

	// Token: 0x04005BD0 RID: 23504
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	// Token: 0x04005BD1 RID: 23505
	[PublicizedFrom(EAccessModifier.Private)]
	public string lblStackMissing;
}
