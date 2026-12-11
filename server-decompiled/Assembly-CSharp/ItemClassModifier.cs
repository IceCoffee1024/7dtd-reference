using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000604 RID: 1540
[Preserve]
public class ItemClassModifier : ItemClass
{
	// Token: 0x0600326A RID: 12906 RVA: 0x00146B50 File Offset: 0x00144D50
	public static ItemClassModifier GetItemModWithAnyTags(FastTags<TagGroup.Global> tags, FastTags<TagGroup.Global> installedModTypes, GameRandom random)
	{
		for (int i = 0; i < ItemClass.list.Length; i++)
		{
			ItemClassModifier itemClassModifier = ItemClass.list[i] as ItemClassModifier;
			if (itemClassModifier != null && !itemClassModifier.HasAnyTags(installedModTypes) && itemClassModifier.InstallableTags.Test_AnySet(tags) && !itemClassModifier.DisallowedTags.Test_AnySet(tags))
			{
				ItemClassModifier.modIds.Add(itemClassModifier.Id);
			}
		}
		if (ItemClassModifier.modIds.Count == 0)
		{
			return null;
		}
		ItemClassModifier itemClassModifier2 = ItemClass.GetForId(ItemClassModifier.modIds[random.RandomRange(ItemClassModifier.modIds.Count)]) as ItemClassModifier;
		ItemClassModifier.modIds.Clear();
		return itemClassModifier2;
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x00146BF0 File Offset: 0x00144DF0
	public override bool HasAnyTags(FastTags<TagGroup.Global> _tags)
	{
		return this.ModifierTags.Test_AnySet(_tags);
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x00146BFE File Offset: 0x00144DFE
	public override bool HasAllTags(FastTags<TagGroup.Global> _tags)
	{
		return this.ModifierTags.Test_AllSet(_tags);
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x00146C0C File Offset: 0x00144E0C
	public static ItemClassModifier GetCosmeticItemMod(FastTags<TagGroup.Global> itemTags, FastTags<TagGroup.Global> installedModTypes, GameRandom random)
	{
		bool isEmpty = installedModTypes.IsEmpty;
		for (int i = 0; i < ItemClass.list.Length; i++)
		{
			ItemClassModifier itemClassModifier = ItemClass.list[i] as ItemClassModifier;
			if (itemClassModifier != null && (isEmpty || !itemClassModifier.HasAnyTags(installedModTypes)) && itemClassModifier.HasAnyTags(ItemClassModifier.CosmeticModTypes) && itemClassModifier.InstallableTags.Test_AnySet(itemTags) && !itemClassModifier.DisallowedTags.Test_AnySet(itemTags) && random.RandomFloat <= itemClassModifier.CosmeticInstallChance)
			{
				ItemClassModifier.modIds.Add(itemClassModifier.Id);
			}
		}
		if (ItemClassModifier.modIds.Count == 0)
		{
			return null;
		}
		ItemClassModifier itemClassModifier2 = ItemClass.GetForId(ItemClassModifier.modIds[random.RandomRange(ItemClassModifier.modIds.Count)]) as ItemClassModifier;
		ItemClassModifier.modIds.Clear();
		return itemClassModifier2;
	}

	// Token: 0x0600326E RID: 12910 RVA: 0x00146CD4 File Offset: 0x00144ED4
	public static ItemClassModifier GetDesiredItemModWithAnyTags(FastTags<TagGroup.Global> tags, FastTags<TagGroup.Global> installedModTypes, FastTags<TagGroup.Global> desiredModTypes, GameRandom random)
	{
		bool isEmpty = installedModTypes.IsEmpty;
		bool isEmpty2 = desiredModTypes.IsEmpty;
		for (int i = 0; i < ItemClass.list.Length; i++)
		{
			ItemClassModifier itemClassModifier = ItemClass.list[i] as ItemClassModifier;
			if (itemClassModifier != null && (isEmpty || !itemClassModifier.HasAnyTags(installedModTypes)) && (isEmpty2 || itemClassModifier.HasAnyTags(desiredModTypes)) && itemClassModifier.InstallableTags.Test_AnySet(tags) && !itemClassModifier.DisallowedTags.Test_AnySet(tags))
			{
				ItemClassModifier.modIds.Add(itemClassModifier.Id);
			}
		}
		if (ItemClassModifier.modIds.Count == 0)
		{
			return null;
		}
		ItemClassModifier itemClassModifier2 = ItemClass.GetForId(ItemClassModifier.modIds[random.RandomRange(ItemClassModifier.modIds.Count)]) as ItemClassModifier;
		ItemClassModifier.modIds.Clear();
		return itemClassModifier2;
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x00146D94 File Offset: 0x00144F94
	public bool GetPropertyOverride(string _propertyName, string _itemName, ref string _value)
	{
		if (this.PropertyOverrides.ContainsKey(_itemName) && this.PropertyOverrides[_itemName].Values.ContainsKey(_propertyName))
		{
			_value = this.PropertyOverrides[_itemName].Values[_propertyName];
			return true;
		}
		if (this.PropertyOverrides.ContainsKey("*") && this.PropertyOverrides["*"].Values.ContainsKey(_propertyName))
		{
			_value = this.PropertyOverrides["*"].Values[_propertyName];
			return true;
		}
		return false;
	}

	// Token: 0x040027A9 RID: 10153
	public static ItemClassModifier[] modList = new ItemClassModifier[1000];

	// Token: 0x040027AA RID: 10154
	public FastTags<TagGroup.Global> InstallableTags;

	// Token: 0x040027AB RID: 10155
	public FastTags<TagGroup.Global> DisallowedTags;

	// Token: 0x040027AC RID: 10156
	public FastTags<TagGroup.Global> ModifierTags;

	// Token: 0x040027AD RID: 10157
	public ItemClassModifier.ModifierTypes Type;

	// Token: 0x040027AE RID: 10158
	public Dictionary<string, DynamicProperties> PropertyOverrides;

	// Token: 0x040027AF RID: 10159
	public float CosmeticInstallChance;

	// Token: 0x040027B0 RID: 10160
	public static FastTags<TagGroup.Global> CosmeticModTypes = FastTags<TagGroup.Global>.Parse("dye,nametag,charm");

	// Token: 0x040027B1 RID: 10161
	public static FastTags<TagGroup.Global> CosmeticItemTags = FastTags<TagGroup.Global>.Parse("canHaveCosmetic");

	// Token: 0x040027B2 RID: 10162
	[PublicizedFrom(EAccessModifier.Private)]
	public static List<int> modIds = new List<int>();

	// Token: 0x02000605 RID: 1541
	public enum ModifierTypes
	{
		// Token: 0x040027B4 RID: 10164
		Mod,
		// Token: 0x040027B5 RID: 10165
		Attachment
	}
}
