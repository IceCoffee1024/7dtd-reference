using System;
using System.Collections.Generic;

// Token: 0x020010FC RID: 4348
public class UIDisplayInfoManager
{
	// Token: 0x17001032 RID: 4146
	// (get) Token: 0x06008A2F RID: 35375 RVA: 0x0034DBE7 File Offset: 0x0034BDE7
	public static UIDisplayInfoManager Current
	{
		get
		{
			if (UIDisplayInfoManager.instance == null)
			{
				UIDisplayInfoManager.instance = new UIDisplayInfoManager();
			}
			return UIDisplayInfoManager.instance;
		}
	}

	// Token: 0x06008A30 RID: 35376 RVA: 0x0034DC00 File Offset: 0x0034BE00
	[PublicizedFrom(EAccessModifier.Private)]
	public UIDisplayInfoManager()
	{
	}

	// Token: 0x17001033 RID: 4147
	// (get) Token: 0x06008A31 RID: 35377 RVA: 0x0034DC55 File Offset: 0x0034BE55
	public static bool HasInstance
	{
		get
		{
			return UIDisplayInfoManager.instance != null;
		}
	}

	// Token: 0x06008A32 RID: 35378 RVA: 0x0034DC5F File Offset: 0x0034BE5F
	public static void Reset()
	{
		if (UIDisplayInfoManager.HasInstance)
		{
			UIDisplayInfoManager.Current.Cleanup();
		}
	}

	// Token: 0x06008A33 RID: 35379 RVA: 0x0034DC72 File Offset: 0x0034BE72
	public bool ContainsItemDisplayStats(string tag)
	{
		return this.ItemDisplayStats.ContainsKey(tag);
	}

	// Token: 0x06008A34 RID: 35380 RVA: 0x0034DC80 File Offset: 0x0034BE80
	public bool ContainsCraftingCategoryList(string tag)
	{
		return this.CraftingCategoryDisplayLists.ContainsKey(tag);
	}

	// Token: 0x06008A35 RID: 35381 RVA: 0x0034DC8E File Offset: 0x0034BE8E
	public ItemDisplayEntry GetDisplayStatsForTag(string tag)
	{
		if (this.ItemDisplayStats.ContainsKey(tag))
		{
			return this.ItemDisplayStats[tag];
		}
		return null;
	}

	// Token: 0x06008A36 RID: 35382 RVA: 0x0034DCAC File Offset: 0x0034BEAC
	public void AddItemDisplayStats(string tag, string group)
	{
		if (!this.ItemDisplayStats.ContainsKey(tag))
		{
			this.ItemDisplayStats.Add(tag, new ItemDisplayEntry
			{
				DisplayGroup = group
			});
		}
	}

	// Token: 0x06008A37 RID: 35383 RVA: 0x0034DCD4 File Offset: 0x0034BED4
	public void AddItemDisplayInfo(string tag, DisplayInfoEntry displayInfo)
	{
		this.ItemDisplayStats[tag].DisplayStats.Add(displayInfo);
		if (!this.StatLocalizationDictionary.ContainsKey(displayInfo.StatType))
		{
			this.StatLocalizationDictionary.Add(displayInfo.StatType, Localization.Get(displayInfo.StatType.ToStringCached<PassiveEffects>(), false, null));
		}
	}

	// Token: 0x06008A38 RID: 35384 RVA: 0x0034DD2E File Offset: 0x0034BF2E
	public void Cleanup()
	{
		this.ItemDisplayStats.Clear();
		this.CharacterDisplayStats.Clear();
		this.CraftingCategoryDisplayLists.Clear();
	}

	// Token: 0x06008A39 RID: 35385 RVA: 0x0034DD51 File Offset: 0x0034BF51
	public string GetLocalizedName(PassiveEffects statType)
	{
		if (this.StatLocalizationDictionary.ContainsKey(statType))
		{
			return this.StatLocalizationDictionary[statType];
		}
		return "";
	}

	// Token: 0x06008A3A RID: 35386 RVA: 0x0034DD74 File Offset: 0x0034BF74
	public void AddCharacterDisplayInfo(DisplayInfoEntry displayInfo)
	{
		this.CharacterDisplayStats.Add(displayInfo);
		if (!this.StatLocalizationDictionary.ContainsKey(displayInfo.StatType))
		{
			this.StatLocalizationDictionary.Add(displayInfo.StatType, Localization.Get(displayInfo.StatType.ToStringCached<PassiveEffects>(), false, null));
		}
	}

	// Token: 0x06008A3B RID: 35387 RVA: 0x0034DDC3 File Offset: 0x0034BFC3
	public List<DisplayInfoEntry> GetCharacterDisplayInfo()
	{
		return this.CharacterDisplayStats;
	}

	// Token: 0x06008A3C RID: 35388 RVA: 0x0034DDCB File Offset: 0x0034BFCB
	public void AddCraftingCategoryDisplayItem(string categoryListName, CraftingCategoryDisplayEntry entry)
	{
		if (!this.CraftingCategoryDisplayLists.ContainsKey(categoryListName))
		{
			this.CraftingCategoryDisplayLists.Add(categoryListName, new List<CraftingCategoryDisplayEntry>());
		}
		this.CraftingCategoryDisplayLists[categoryListName].Add(entry);
	}

	// Token: 0x06008A3D RID: 35389 RVA: 0x0034DDFE File Offset: 0x0034BFFE
	public List<CraftingCategoryDisplayEntry> GetCraftingCategoryDisplayList(string categoryListName)
	{
		if (this.CraftingCategoryDisplayLists.ContainsKey(categoryListName))
		{
			return this.CraftingCategoryDisplayLists[categoryListName];
		}
		return null;
	}

	// Token: 0x06008A3E RID: 35390 RVA: 0x0034DE1C File Offset: 0x0034C01C
	public void AddTraderCategoryDIsplayItem(CraftingCategoryDisplayEntry entry)
	{
		if (!this.TraderCategoryDisplayDict.ContainsKey(entry.Name))
		{
			this.TraderCategoryDisplayDict.Add(entry.Name, entry);
			this.TraderCategoryDisplayList.Add(entry);
		}
	}

	// Token: 0x06008A3F RID: 35391 RVA: 0x0034DE4F File Offset: 0x0034C04F
	public CraftingCategoryDisplayEntry GetTraderCategoryDisplay(string name)
	{
		if (this.TraderCategoryDisplayDict.ContainsKey(name))
		{
			return this.TraderCategoryDisplayDict[name];
		}
		return null;
	}

	// Token: 0x06008A40 RID: 35392 RVA: 0x0034DE6D File Offset: 0x0034C06D
	public IReadOnlyList<CraftingCategoryDisplayEntry> GetTraderCategoryDisplayList()
	{
		return this.TraderCategoryDisplayList.AsReadOnly();
	}

	// Token: 0x040066BB RID: 26299
	[PublicizedFrom(EAccessModifier.Private)]
	public static UIDisplayInfoManager instance;

	// Token: 0x040066BC RID: 26300
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, ItemDisplayEntry> ItemDisplayStats = new Dictionary<string, ItemDisplayEntry>();

	// Token: 0x040066BD RID: 26301
	[PublicizedFrom(EAccessModifier.Private)]
	public List<DisplayInfoEntry> CharacterDisplayStats = new List<DisplayInfoEntry>();

	// Token: 0x040066BE RID: 26302
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, List<CraftingCategoryDisplayEntry>> CraftingCategoryDisplayLists = new Dictionary<string, List<CraftingCategoryDisplayEntry>>();

	// Token: 0x040066BF RID: 26303
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, CraftingCategoryDisplayEntry> TraderCategoryDisplayDict = new Dictionary<string, CraftingCategoryDisplayEntry>();

	// Token: 0x040066C0 RID: 26304
	[PublicizedFrom(EAccessModifier.Private)]
	public List<CraftingCategoryDisplayEntry> TraderCategoryDisplayList = new List<CraftingCategoryDisplayEntry>();

	// Token: 0x040066C1 RID: 26305
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<PassiveEffects, string> StatLocalizationDictionary = new EnumDictionary<PassiveEffects, string>();
}
