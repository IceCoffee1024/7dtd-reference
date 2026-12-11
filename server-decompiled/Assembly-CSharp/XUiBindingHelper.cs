using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020011A4 RID: 4516
[Preserve]
public class XUiBindingHelper
{
	// Token: 0x06009078 RID: 36984 RVA: 0x00365748 File Offset: 0x00363948
	public static string GetItemTypeIconValue(XUi xui, ItemStack itemStack)
	{
		ItemValue itemValue = itemStack.itemValue;
		ItemClass itemClass = ((itemValue != null) ? itemValue.ItemClass : null);
		if (itemStack.IsEmpty() || itemClass == null)
		{
			return string.Empty;
		}
		if (itemClass.IsBlock() && itemStack.itemValue.TextureFullArray.IsDefault)
		{
			return Block.list[itemStack.itemValue.type].ItemTypeIcon;
		}
		if (itemStack.itemValue.HasMods())
		{
			return "modded";
		}
		if (itemStack.itemValue.WasCombined)
		{
			return "add";
		}
		if (itemStack.itemValue.HasAnyBoostedStats())
		{
			return "star";
		}
		if (itemClass.AltItemTypeIcon != null && !string.IsNullOrEmpty(itemClass.Unlocks) && XUiM_ItemStack.CheckKnown(xui.playerUI.entityPlayer, itemClass, itemStack.itemValue))
		{
			return itemClass.AltItemTypeIcon;
		}
		return itemClass.ItemTypeIcon;
	}

	// Token: 0x06009079 RID: 36985 RVA: 0x00365824 File Offset: 0x00363A24
	public static string GetHasItemTypeIconValue(ItemStack itemStack)
	{
		return XUiBindingHelper.GetHasItemTypeIconValueInternal(itemStack).ToString();
	}

	// Token: 0x0600907A RID: 36986 RVA: 0x00365840 File Offset: 0x00363A40
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool GetHasItemTypeIconValueInternal(ItemStack itemStack)
	{
		ItemValue itemValue = itemStack.itemValue;
		ItemClass itemClass = ((itemValue != null) ? itemValue.ItemClass : null);
		if (itemStack.IsEmpty() || itemClass == null)
		{
			return false;
		}
		ItemValue itemValue2 = itemStack.itemValue;
		if (itemClass.IsBlock())
		{
			return !string.IsNullOrEmpty(Block.list[itemValue2.type].ItemTypeIcon);
		}
		return itemValue2.HasAnyBoostedStats() || itemValue2.HasMods() || itemValue2.WasCombined || !string.IsNullOrEmpty(itemClass.ItemTypeIcon);
	}

	// Token: 0x0600907B RID: 36987 RVA: 0x003658BE File Offset: 0x00363ABE
	public static string GetItemTypeIconTintValue(XUi xui, ItemStack itemStack, CachedStringFormatterXuiRgbaColor colorFormatter)
	{
		return colorFormatter.Format(XUiBindingHelper.GetItemTypeIconTintColor(xui, itemStack));
	}

	// Token: 0x0600907C RID: 36988 RVA: 0x003658D0 File Offset: 0x00363AD0
	public static Color32 GetItemTypeIconTintColor(XUi xui, ItemStack itemStack)
	{
		Color32 color = Color.white;
		ItemClass itemClass = itemStack.itemValue.ItemClass;
		if (!itemStack.IsEmpty() && itemClass != null && !string.IsNullOrEmpty(itemClass.Unlocks) && XUiM_ItemStack.CheckKnown(xui.playerUI.entityPlayer, itemClass, itemStack.itemValue))
		{
			color = itemClass.AltItemTypeIconColor;
		}
		else if (itemStack.itemValue.HasAnyBoostedStats())
		{
			color = XUiBindingHelper.StatBoostedColor;
		}
		else if (itemStack.itemValue.WasCombined)
		{
			color = XUiBindingHelper.CombinedIconColor;
		}
		else if (itemStack.itemValue.HasMods())
		{
			color = Color.white;
		}
		return color;
	}

	// Token: 0x040069BE RID: 27070
	public const string BoostedItemTypeIcon = "star";

	// Token: 0x040069BF RID: 27071
	public const string ModdedItemTypeIcon = "modded";

	// Token: 0x040069C0 RID: 27072
	public const string CombinedItemTypeIcon = "add";

	// Token: 0x040069C1 RID: 27073
	public static readonly Color32 StatBoostedColor = new Color32(byte.MaxValue, 175, 11, byte.MaxValue);

	// Token: 0x040069C2 RID: 27074
	public static readonly Color32 CombinedIconColor = new Color(0f, 194f, 153f, 255f);
}
