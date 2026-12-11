using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AEE RID: 2798
public class ProgressionClass
{
	// Token: 0x1700091C RID: 2332
	// (get) Token: 0x06005329 RID: 21289 RVA: 0x001FF6C8 File Offset: 0x001FD8C8
	public bool IsBookGroup
	{
		get
		{
			return this.Type == ProgressionType.BookGroup;
		}
	}

	// Token: 0x1700091D RID: 2333
	// (get) Token: 0x0600532A RID: 21290 RVA: 0x001FF6D3 File Offset: 0x001FD8D3
	public bool IsBook
	{
		get
		{
			return this.Type == ProgressionType.Book;
		}
	}

	// Token: 0x0600532B RID: 21291 RVA: 0x001FF6E0 File Offset: 0x001FD8E0
	public bool ValidDisplay(ProgressionClass.DisplayTypes displayType)
	{
		switch (displayType)
		{
		case ProgressionClass.DisplayTypes.Standard:
			return this.Type != ProgressionType.BookGroup && this.Type != ProgressionType.Crafting;
		case ProgressionClass.DisplayTypes.Book:
			return this.Type == ProgressionType.BookGroup;
		case ProgressionClass.DisplayTypes.Crafting:
			return this.Type == ProgressionType.Crafting;
		default:
			return false;
		}
	}

	// Token: 0x1700091E RID: 2334
	// (get) Token: 0x0600532C RID: 21292 RVA: 0x001FF730 File Offset: 0x001FD930
	public ProgressionCurrencyType CurrencyType
	{
		get
		{
			switch (this.Type)
			{
			case ProgressionType.Attribute:
				return ProgressionCurrencyType.SP;
			case ProgressionType.Skill:
				return ProgressionCurrencyType.XP;
			case ProgressionType.Perk:
				return ProgressionCurrencyType.SP;
			default:
				return ProgressionCurrencyType.None;
			}
		}
	}

	// Token: 0x1700091F RID: 2335
	// (get) Token: 0x0600532D RID: 21293 RVA: 0x001FF764 File Offset: 0x001FD964
	public ProgressionClass Parent
	{
		get
		{
			if (this.ParentName == null)
			{
				return this;
			}
			ProgressionClass progressionClass;
			if (Progression.ProgressionClasses.TryGetValue(this.ParentName, out progressionClass))
			{
				return progressionClass;
			}
			return null;
		}
	}

	// Token: 0x17000920 RID: 2336
	// (get) Token: 0x0600532E RID: 21294 RVA: 0x001FF792 File Offset: 0x001FD992
	public bool IsPerk
	{
		get
		{
			return this.Type == ProgressionType.Perk;
		}
	}

	// Token: 0x17000921 RID: 2337
	// (get) Token: 0x0600532F RID: 21295 RVA: 0x001FF79D File Offset: 0x001FD99D
	public bool IsSkill
	{
		get
		{
			return this.Type == ProgressionType.Skill;
		}
	}

	// Token: 0x17000922 RID: 2338
	// (get) Token: 0x06005330 RID: 21296 RVA: 0x001FF7A8 File Offset: 0x001FD9A8
	public bool IsAttribute
	{
		get
		{
			return this.Type == ProgressionType.Attribute;
		}
	}

	// Token: 0x17000923 RID: 2339
	// (get) Token: 0x06005331 RID: 21297 RVA: 0x001FF7B3 File Offset: 0x001FD9B3
	public bool IsCrafting
	{
		get
		{
			return this.Type == ProgressionType.Crafting;
		}
	}

	// Token: 0x17000924 RID: 2340
	// (get) Token: 0x06005332 RID: 21298 RVA: 0x001FF7C0 File Offset: 0x001FD9C0
	// (set) Token: 0x06005333 RID: 21299 RVA: 0x001FF815 File Offset: 0x001FDA15
	public float ListSortOrder
	{
		get
		{
			if (this.IsPerk)
			{
				return this.Parent.ListSortOrder + this.listSortOrder * 0.001f;
			}
			if (this.IsSkill)
			{
				return this.Parent.ListSortOrder + this.listSortOrder;
			}
			return this.listSortOrder * 100f;
		}
		set
		{
			this.listSortOrder = value;
		}
	}

	// Token: 0x06005334 RID: 21300 RVA: 0x001FF820 File Offset: 0x001FDA20
	public ProgressionClass.DisplayData AddDisplayData(string _item, int[] _qualityStarts, string[] _customIcon, string[] _customIconTint, string[] _customName, bool _customHasQuality)
	{
		if (this.DisplayDataList == null)
		{
			this.DisplayDataList = new List<ProgressionClass.DisplayData>();
		}
		ProgressionClass.DisplayData displayData = new ProgressionClass.DisplayData
		{
			ItemName = _item,
			QualityStarts = _qualityStarts,
			Owner = this,
			CustomIcon = _customIcon,
			CustomIconTint = _customIconTint,
			CustomName = _customName,
			CustomHasQuality = _customHasQuality
		};
		this.DisplayDataList.Add(displayData);
		return displayData;
	}

	// Token: 0x06005335 RID: 21301 RVA: 0x001FF888 File Offset: 0x001FDA88
	public ProgressionClass(string _name)
	{
		this.Name = _name;
		this.NameKey = this.Name;
		this.NameTag = FastTags<TagGroup.Global>.GetTag(_name);
		this.DescKey = "";
		this.ListSortOrder = float.MaxValue;
		this.ParentName = null;
		this.Type = ProgressionType.None;
	}

	// Token: 0x06005336 RID: 21302 RVA: 0x001FF906 File Offset: 0x001FDB06
	public void ModifyValue(EntityAlive _ea, ProgressionValue _pv, PassiveEffects _effect, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags = default(FastTags<TagGroup.Global>))
	{
		if (this.Effects == null)
		{
			return;
		}
		this.Effects.ModifyValue(_ea, _effect, ref _base_value, ref _perc_value, _pv.GetCalculatedLevel(_ea), _tags, 1);
	}

	// Token: 0x06005337 RID: 21303 RVA: 0x001FF92C File Offset: 0x001FDB2C
	public void GetModifiedValueData(List<EffectManager.ModifierValuesAndSources> _modValueSources, EffectManager.ModifierValuesAndSources.ValueSourceType _sourceType, EntityAlive _ea, ProgressionValue _pv, PassiveEffects _effect, ref float _base_value, ref float _perc_value, FastTags<TagGroup.Global> _tags = default(FastTags<TagGroup.Global>))
	{
		if (this.Effects == null)
		{
			return;
		}
		this.Effects.GetModifiedValueData(_modValueSources, _sourceType, _ea, _effect, ref _base_value, ref _perc_value, _pv.GetCalculatedLevel(_ea), _tags, 1);
	}

	// Token: 0x06005338 RID: 21304 RVA: 0x001FF961 File Offset: 0x001FDB61
	public bool HasEvents()
	{
		return this.Effects != null && this.Effects.HasEvents();
	}

	// Token: 0x06005339 RID: 21305 RVA: 0x001FF978 File Offset: 0x001FDB78
	public void FireEvent(MinEventTypes _eventType, MinEventParams _params)
	{
		if (this.Effects != null)
		{
			this.Effects.FireEvent(_eventType, _params);
		}
	}

	// Token: 0x0600533A RID: 21306 RVA: 0x001FF98F File Offset: 0x001FDB8F
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool canRun(RequirementGroup Requirements, MinEventParams _params)
	{
		return Requirements == null || Requirements.IsValid(_params);
	}

	// Token: 0x0600533B RID: 21307 RVA: 0x001FF9A0 File Offset: 0x001FDBA0
	public LevelRequirement GetRequirementsForLevel(int _level)
	{
		if (this.LevelRequirements.Count <= 0)
		{
			return new LevelRequirement(_level);
		}
		LevelRequirement levelRequirement;
		if (this.LevelRequirements.dict.TryGetValue(_level, out levelRequirement))
		{
			return levelRequirement;
		}
		return new LevelRequirement(_level);
	}

	// Token: 0x0600533C RID: 21308 RVA: 0x001FF9DF File Offset: 0x001FDBDF
	public void AddLevelRequirement(LevelRequirement _lr)
	{
		this.LevelRequirements.Add(_lr.Level, _lr);
	}

	// Token: 0x0600533D RID: 21309 RVA: 0x001FF9F3 File Offset: 0x001FDBF3
	public void PostInit()
	{
		this.LevelRequirements.list.Sort((LevelRequirement a, LevelRequirement b) => a.Level - b.Level);
	}

	// Token: 0x0600533E RID: 21310 RVA: 0x001FFA24 File Offset: 0x001FDC24
	public static int GetCalculatedMaxLevel(EntityAlive _ea, ProgressionValue _pv)
	{
		ProgressionClass progressionClass = _pv.ProgressionClass;
		int num = 0;
		if (progressionClass.LevelRequirements.Count > 0)
		{
			List<LevelRequirement> list = progressionClass.LevelRequirements.list;
			int i = 0;
			int num2 = list.Count;
			while (i < num2)
			{
				int num3 = (num2 + i) / 2;
				LevelRequirement levelRequirement = list[num3];
				if (ProgressionClass.canRun(levelRequirement.Requirements, _ea.MinEventContext))
				{
					num = levelRequirement.Level;
					i = num3 + 1;
				}
				else
				{
					num2 = num3;
				}
			}
			if (!progressionClass.IsAttribute)
			{
				if (num < progressionClass.MinLevel)
				{
					num = progressionClass.MinLevel;
				}
				if (num > progressionClass.MaxLevel)
				{
					num = progressionClass.MaxLevel;
				}
			}
		}
		else if (progressionClass.IsAttribute)
		{
			num = 20;
		}
		else
		{
			num = progressionClass.MaxLevel;
		}
		return num;
	}

	// Token: 0x0600533F RID: 21311 RVA: 0x001FFAE0 File Offset: 0x001FDCE0
	public int CalculatedCostForLevel(int _level)
	{
		if (this.OverrideCost == null)
		{
			return (int)(Mathf.Pow(this.CostMultiplier, (float)_level) * (float)this.BaseCostToLevel);
		}
		if (_level - 1 < this.OverrideCost.Length)
		{
			return this.OverrideCost[_level - 1];
		}
		return 0;
	}

	// Token: 0x06005340 RID: 21312 RVA: 0x001FFB1C File Offset: 0x001FDD1C
	public float GetPercentThisLevel(ProgressionValue _pv)
	{
		if (this.Type != ProgressionType.Skill)
		{
			return 0f;
		}
		if (_pv.Level == this.MaxLevel)
		{
			return 0f;
		}
		float num = (float)((int)(Mathf.Pow(this.CostMultiplier, (float)_pv.Level) * (float)this.BaseCostToLevel) - _pv.CostForNextLevel) / (Mathf.Pow(this.CostMultiplier, (float)_pv.Level) * (float)this.BaseCostToLevel);
		if (!float.IsNaN(num))
		{
			return num;
		}
		return 0f;
	}

	// Token: 0x06005341 RID: 21313 RVA: 0x001FFB9C File Offset: 0x001FDD9C
	public void HandleCheckCrafting(EntityPlayerLocal _player, int _oldLevel, int _newLevel)
	{
		if (this.DisplayDataList != null)
		{
			for (int i = 0; i < this.DisplayDataList.Count; i++)
			{
				ProgressionClass.DisplayData displayData = this.DisplayDataList[i];
				if (displayData.Enabled)
				{
					displayData.HandleCheckCrafting(_player, _oldLevel, _newLevel);
				}
			}
		}
	}

	// Token: 0x06005342 RID: 21314 RVA: 0x001FFBE8 File Offset: 0x001FDDE8
	public void UpdateForSandbox()
	{
		if (this.DisplayDataList != null)
		{
			ProgressionClass.DisplayData displayData = null;
			this.Enabled = false;
			for (int i = this.DisplayDataList.Count - 1; i >= 0; i--)
			{
				ProgressionClass.DisplayData displayData2 = this.DisplayDataList[i];
				if (displayData2.HandleCheckEnabled())
				{
					this.Enabled = true;
					if (displayData != null)
					{
						this.MaxLevel = displayData2.QualityStarts[displayData2.QualityStarts.Length - 1];
						displayData = null;
					}
				}
				else
				{
					displayData = displayData2;
				}
			}
		}
	}

	// Token: 0x06005343 RID: 21315 RVA: 0x001FFC5A File Offset: 0x001FDE5A
	public override string ToString()
	{
		return string.Format("{0}, {1}, lvl {2} to {3}", new object[]
		{
			base.ToString(),
			this.Name,
			this.MinLevel,
			this.MaxLevel
		});
	}

	// Token: 0x04004100 RID: 16640
	public readonly string Name;

	// Token: 0x04004101 RID: 16641
	public readonly FastTags<TagGroup.Global> NameTag;

	// Token: 0x04004102 RID: 16642
	public float ParentMaxLevelRatio = 1f;

	// Token: 0x04004103 RID: 16643
	public string NameKey;

	// Token: 0x04004104 RID: 16644
	public string DescKey;

	// Token: 0x04004105 RID: 16645
	public string LongDescKey;

	// Token: 0x04004106 RID: 16646
	public string Icon;

	// Token: 0x04004107 RID: 16647
	public int MinLevel;

	// Token: 0x04004108 RID: 16648
	public int MaxLevel;

	// Token: 0x04004109 RID: 16649
	public int BaseCostToLevel;

	// Token: 0x0400410A RID: 16650
	public float CostMultiplier;

	// Token: 0x0400410B RID: 16651
	public bool Hidden;

	// Token: 0x0400410C RID: 16652
	public int[] OverrideCost;

	// Token: 0x0400410D RID: 16653
	public bool Enabled = true;

	// Token: 0x0400410E RID: 16654
	public ProgressionClass.DisplayTypes DisplayType;

	// Token: 0x0400410F RID: 16655
	public MinEffectController Effects;

	// Token: 0x04004110 RID: 16656
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly DictionaryList<int, LevelRequirement> LevelRequirements = new DictionaryList<int, LevelRequirement>();

	// Token: 0x04004111 RID: 16657
	public readonly List<ProgressionClass> Children = new List<ProgressionClass>();

	// Token: 0x04004112 RID: 16658
	public string ParentName;

	// Token: 0x04004113 RID: 16659
	public ProgressionType Type;

	// Token: 0x04004114 RID: 16660
	[PublicizedFrom(EAccessModifier.Private)]
	public float listSortOrder;

	// Token: 0x04004115 RID: 16661
	public List<ProgressionClass.DisplayData> DisplayDataList;

	// Token: 0x02000AEF RID: 2799
	public enum DisplayTypes
	{
		// Token: 0x04004117 RID: 16663
		Standard,
		// Token: 0x04004118 RID: 16664
		Book,
		// Token: 0x04004119 RID: 16665
		Crafting
	}

	// Token: 0x02000AF0 RID: 2800
	public class ListSortOrderComparer : IComparer<ProgressionValue>
	{
		// Token: 0x06005344 RID: 21316 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Private)]
		public ListSortOrderComparer()
		{
		}

		// Token: 0x06005345 RID: 21317 RVA: 0x001FFC9C File Offset: 0x001FDE9C
		public int Compare(ProgressionValue _x, ProgressionValue _y)
		{
			return _x.ProgressionClass.ListSortOrder.CompareTo(_y.ProgressionClass.ListSortOrder);
		}

		// Token: 0x0400411A RID: 16666
		public static ProgressionClass.ListSortOrderComparer Instance = new ProgressionClass.ListSortOrderComparer();
	}

	// Token: 0x02000AF1 RID: 2801
	public class DisplayData
	{
		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06005347 RID: 21319 RVA: 0x001FFCD3 File Offset: 0x001FDED3
		public ItemClass Item
		{
			get
			{
				if (this.item == null)
				{
					this.item = ItemClass.GetItemClass(this.ItemName, false);
				}
				return this.item;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06005348 RID: 21320 RVA: 0x001FFCF5 File Offset: 0x001FDEF5
		public bool HasQuality
		{
			get
			{
				if (this.ItemName != "")
				{
					return this.Item.HasQuality;
				}
				return this.CustomHasQuality;
			}
		}

		// Token: 0x06005349 RID: 21321 RVA: 0x001FFD1C File Offset: 0x001FDF1C
		public string GetName(int level)
		{
			if (this.ItemName != "")
			{
				return this.Item.GetLocalizedItemName();
			}
			if (this.CustomName == null)
			{
				return "";
			}
			int num = this.GetQualityLevel(level);
			if (num >= this.CustomName.Length)
			{
				num = 0;
			}
			return this.CustomName[num];
		}

		// Token: 0x0600534A RID: 21322 RVA: 0x001FFD74 File Offset: 0x001FDF74
		public string GetIcon(int level)
		{
			if (this.ItemName != "")
			{
				return this.Item.GetIconName();
			}
			if (this.CustomIcon == null)
			{
				return "";
			}
			int num = this.GetQualityLevel(level);
			if (num >= this.CustomIcon.Length)
			{
				num = 0;
			}
			return this.CustomIcon[num];
		}

		// Token: 0x0600534B RID: 21323 RVA: 0x001FFDCC File Offset: 0x001FDFCC
		public string GetIconTint(int level)
		{
			if (this.ItemName != "")
			{
				return Utils.ColorToHex(this.Item.GetIconTint(null));
			}
			if (this.CustomIconTint == null)
			{
				return "FFFFFF";
			}
			int num = this.GetQualityLevel(level);
			if (num >= this.CustomName.Length)
			{
				num = 0;
			}
			return this.CustomIconTint[num];
		}

		// Token: 0x0600534C RID: 21324 RVA: 0x001FFE30 File Offset: 0x001FE030
		public int GetQualityLevel(int level)
		{
			for (int i = 0; i < this.QualityStarts.Length; i++)
			{
				if (this.QualityStarts[i] > level)
				{
					return i;
				}
			}
			return this.QualityStarts.Length;
		}

		// Token: 0x0600534D RID: 21325 RVA: 0x001FFE68 File Offset: 0x001FE068
		public int GetNextPoints(int level)
		{
			for (int i = 0; i < this.QualityStarts.Length; i++)
			{
				if (this.QualityStarts[i] > level)
				{
					return this.QualityStarts[i];
				}
			}
			return 0;
		}

		// Token: 0x0600534E RID: 21326 RVA: 0x001FFEA0 File Offset: 0x001FE0A0
		public bool IsComplete(int level)
		{
			for (int i = 0; i < this.QualityStarts.Length; i++)
			{
				if (this.QualityStarts[i] > level)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600534F RID: 21327 RVA: 0x001FFECE File Offset: 0x001FE0CE
		public void AddUnlockData(string itemName, int unlockTier, string[] recipeList)
		{
			if (this.UnlockDataList == null)
			{
				this.UnlockDataList = new List<ProgressionClass.DisplayData.UnlockData>();
			}
			this.UnlockDataList.Add(new ProgressionClass.DisplayData.UnlockData
			{
				ItemName = itemName,
				UnlockTier = unlockTier,
				RecipeList = recipeList
			});
		}

		// Token: 0x06005350 RID: 21328 RVA: 0x001FFF08 File Offset: 0x001FE108
		public ItemClass GetUnlockItem(int index)
		{
			if (this.UnlockDataList == null)
			{
				return null;
			}
			if (index >= this.UnlockDataList.Count)
			{
				return null;
			}
			ProgressionClass.DisplayData.UnlockData unlockData = this.UnlockDataList[index];
			if (!unlockData.Enabled)
			{
				return null;
			}
			return unlockData.Item;
		}

		// Token: 0x06005351 RID: 21329 RVA: 0x001FFF4C File Offset: 0x001FE14C
		[PublicizedFrom(EAccessModifier.Private)]
		public ProgressionClass.DisplayData.UnlockData GetUnlockData(int index)
		{
			if (this.UnlockDataList == null)
			{
				return null;
			}
			if (index >= this.UnlockDataList.Count)
			{
				return null;
			}
			ProgressionClass.DisplayData.UnlockData unlockData = this.UnlockDataList[index];
			if (!unlockData.Enabled)
			{
				return null;
			}
			return unlockData;
		}

		// Token: 0x06005352 RID: 21330 RVA: 0x001FFF8C File Offset: 0x001FE18C
		public string GetUnlockItemIconName(int index)
		{
			ItemClass unlockItem = this.GetUnlockItem(index);
			if (unlockItem != null)
			{
				return unlockItem.GetIconName();
			}
			return "";
		}

		// Token: 0x06005353 RID: 21331 RVA: 0x001FFFB0 File Offset: 0x001FE1B0
		public string GetUnlockItemName(int index)
		{
			ItemClass unlockItem = this.GetUnlockItem(index);
			if (unlockItem != null)
			{
				return unlockItem.GetLocalizedItemName();
			}
			return "";
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x001FFFD4 File Offset: 0x001FE1D4
		public List<int> GetUnlockItemRecipes(int index)
		{
			if (this.UnlockDataList == null)
			{
				return null;
			}
			if (index >= this.UnlockDataList.Count)
			{
				return null;
			}
			List<int> list = new List<int>();
			if (this.Item != null)
			{
				list.Add(this.Item.Id);
			}
			else
			{
				ProgressionClass.DisplayData.UnlockData unlockData = this.UnlockDataList[index];
				if (unlockData != null)
				{
					if (unlockData.RecipeList != null)
					{
						for (int i = 0; i < unlockData.RecipeList.Length; i++)
						{
							list.Add(ItemClass.GetItemClass(unlockData.RecipeList[i], true).Id);
						}
					}
					else if (unlockData.Item != null)
					{
						list.Add(unlockData.Item.Id);
					}
				}
			}
			return list;
		}

		// Token: 0x06005355 RID: 21333 RVA: 0x0020007C File Offset: 0x001FE27C
		public string GetUnlockItemIconAtlas(EntityPlayerLocal player, int index)
		{
			ProgressionClass.DisplayData.UnlockData unlockData = this.GetUnlockData(index);
			if (unlockData == null)
			{
				return "ItemIconAtlas";
			}
			if (this.GetQualityLevel(player.Progression.GetProgressionValue(this.Owner.Name).Level) <= unlockData.UnlockTier)
			{
				return "ItemIconAtlasGreyscale";
			}
			return "ItemIconAtlas";
		}

		// Token: 0x06005356 RID: 21334 RVA: 0x002000D0 File Offset: 0x001FE2D0
		public bool GetUnlockItemLocked(EntityPlayerLocal player, int index)
		{
			ProgressionClass.DisplayData.UnlockData unlockData = this.GetUnlockData(index);
			return unlockData != null && this.GetQualityLevel(player.Progression.GetProgressionValue(this.Owner.Name).Level) <= unlockData.UnlockTier;
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x00200118 File Offset: 0x001FE318
		public void HandleCheckCrafting(EntityPlayerLocal _player, int _oldLevel, int _newLevel)
		{
			if (this.UnlockDataList == null)
			{
				return;
			}
			for (int i = 0; i < this.QualityStarts.Length; i++)
			{
				int num = this.QualityStarts[i];
				if (_oldLevel < num && _newLevel >= num)
				{
					if (this.HasQuality)
					{
						GameManager.ShowTooltip(_player, Localization.Get("ttCraftingSkillUnlockQuality", false, null), new string[]
						{
							Localization.Get(this.Owner.NameKey, false, null),
							this.GetName(_newLevel),
							(i + 1).ToString()
						}, ProgressionClass.DisplayData.CompletionSound, null, false, false, 0f);
					}
					else
					{
						GameManager.ShowTooltip(_player, Localization.Get("ttCraftingSkillUnlock", false, null), new string[]
						{
							Localization.Get(this.Owner.NameKey, false, null),
							this.GetName(_oldLevel)
						}, ProgressionClass.DisplayData.CompletionSound, null, false, false, 0f);
					}
				}
			}
		}

		// Token: 0x06005358 RID: 21336 RVA: 0x00200200 File Offset: 0x001FE400
		public bool HandleCheckEnabled()
		{
			if (this.UnlockDataList == null)
			{
				this.Enabled = true;
				return true;
			}
			bool flag = false;
			for (int i = 0; i < this.UnlockDataList.Count; i++)
			{
				ProgressionClass.DisplayData.UnlockData unlockData = this.UnlockDataList[i];
				unlockData.Enabled = unlockData.Item == null || unlockData.Item.ItemTechType <= ItemClass.MaxTechType;
				if (unlockData.Enabled)
				{
					flag = true;
				}
			}
			this.Enabled = flag;
			return this.Enabled;
		}

		// Token: 0x0400411B RID: 16667
		[PublicizedFrom(EAccessModifier.Private)]
		public ItemClass item;

		// Token: 0x0400411C RID: 16668
		public string ItemName = "";

		// Token: 0x0400411D RID: 16669
		public string[] CustomIcon;

		// Token: 0x0400411E RID: 16670
		public string[] CustomIconTint;

		// Token: 0x0400411F RID: 16671
		public string[] CustomName;

		// Token: 0x04004120 RID: 16672
		public bool CustomHasQuality;

		// Token: 0x04004121 RID: 16673
		public int[] QualityStarts;

		// Token: 0x04004122 RID: 16674
		public bool Enabled = true;

		// Token: 0x04004123 RID: 16675
		public List<ProgressionClass.DisplayData.UnlockData> UnlockDataList = new List<ProgressionClass.DisplayData.UnlockData>();

		// Token: 0x04004124 RID: 16676
		public static string CompletionSound = "";

		// Token: 0x04004125 RID: 16677
		public ProgressionClass Owner;

		// Token: 0x02000AF2 RID: 2802
		public class UnlockData
		{
			// Token: 0x17000927 RID: 2343
			// (get) Token: 0x0600535B RID: 21339 RVA: 0x002002B1 File Offset: 0x001FE4B1
			public ItemClass Item
			{
				get
				{
					if (this.item == null)
					{
						this.item = ItemClass.GetItemClass(this.ItemName, false);
					}
					return this.item;
				}
			}

			// Token: 0x04004126 RID: 16678
			[PublicizedFrom(EAccessModifier.Private)]
			public ItemClass item;

			// Token: 0x04004127 RID: 16679
			public string[] RecipeList;

			// Token: 0x04004128 RID: 16680
			public string ItemName = "";

			// Token: 0x04004129 RID: 16681
			public bool Enabled = true;

			// Token: 0x0400412A RID: 16682
			public int UnlockTier;
		}
	}
}
