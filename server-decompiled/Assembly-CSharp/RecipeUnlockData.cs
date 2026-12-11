using System;
using Challenges;
using UnityEngine;

// Token: 0x020002E1 RID: 737
public class RecipeUnlockData
{
	// Token: 0x17000247 RID: 583
	// (get) Token: 0x0600153D RID: 5437 RVA: 0x000800C4 File Offset: 0x0007E2C4
	// (set) Token: 0x0600153E RID: 5438 RVA: 0x000800E4 File Offset: 0x0007E2E4
	public RecipeUnlockData.UnlockTypes UnlockType
	{
		get
		{
			if (this.unlockText != "")
			{
				this.Init();
			}
			return this.unlockType;
		}
		set
		{
			this.unlockType = value;
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x0600153F RID: 5439 RVA: 0x000800ED File Offset: 0x0007E2ED
	// (set) Token: 0x06001540 RID: 5440 RVA: 0x000800F5 File Offset: 0x0007E2F5
	public ItemClass Item
	{
		get
		{
			return this.item;
		}
		set
		{
			this.item = value;
			this.unlockType = RecipeUnlockData.UnlockTypes.Schematic;
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06001541 RID: 5441 RVA: 0x00080105 File Offset: 0x0007E305
	// (set) Token: 0x06001542 RID: 5442 RVA: 0x0008010D File Offset: 0x0007E30D
	public ProgressionClass Perk
	{
		get
		{
			return this.perk;
		}
		set
		{
			this.perk = value;
			if (this.perk.IsBook)
			{
				this.unlockType = RecipeUnlockData.UnlockTypes.Book;
				return;
			}
			if (this.perk.IsCrafting)
			{
				this.unlockType = RecipeUnlockData.UnlockTypes.Skill;
				return;
			}
			this.unlockType = RecipeUnlockData.UnlockTypes.Perk;
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x06001543 RID: 5443 RVA: 0x00080147 File Offset: 0x0007E347
	// (set) Token: 0x06001544 RID: 5444 RVA: 0x0008014F File Offset: 0x0007E34F
	public ChallengeGroup ChallengeGroup
	{
		get
		{
			return this.challengeGroup;
		}
		set
		{
			this.challengeGroup = value;
			this.unlockType = RecipeUnlockData.UnlockTypes.ChallengeGroup;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x06001545 RID: 5445 RVA: 0x0008015F File Offset: 0x0007E35F
	// (set) Token: 0x06001546 RID: 5446 RVA: 0x00080167 File Offset: 0x0007E367
	public ChallengeClass Challenge
	{
		get
		{
			return this.challenge;
		}
		set
		{
			this.challenge = value;
			this.unlockType = RecipeUnlockData.UnlockTypes.Challenge;
		}
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x00080177 File Offset: 0x0007E377
	public RecipeUnlockData(string unlock)
	{
		this.unlockText = unlock;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x00080194 File Offset: 0x0007E394
	public void Init()
	{
		if (Progression.ProgressionClasses.ContainsKey(this.unlockText))
		{
			this.Perk = Progression.ProgressionClasses[this.unlockText];
			return;
		}
		ChallengeGroup group;
		if ((group = ChallengeGroup.GetGroup(this.unlockText)) != null)
		{
			this.ChallengeGroup = group;
			return;
		}
		ChallengeClass challengeClass;
		if ((challengeClass = ChallengeClass.GetChallenge(this.unlockText)) != null)
		{
			this.Challenge = challengeClass;
			return;
		}
		ItemClass itemClass = ItemClass.GetItemClass(this.unlockText, true);
		if (itemClass != null)
		{
			this.Item = itemClass;
			return;
		}
		this.UnlockType = (GameManager.Instance.IsEditMode() ? RecipeUnlockData.UnlockTypes.PrefabEditorInvalid : RecipeUnlockData.UnlockTypes.None);
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0008022C File Offset: 0x0007E42C
	public string GetName()
	{
		if (this.unlockText != "")
		{
			this.Init();
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Schematic)
		{
			return this.item.GetLocalizedItemName();
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.ChallengeGroup)
		{
			return this.ChallengeGroup.Title;
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Challenge)
		{
			return this.Challenge.Title;
		}
		return Localization.Get(this.perk.NameKey, false, null);
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x000802A4 File Offset: 0x0007E4A4
	public string GetIcon()
	{
		if (this.unlockText != "")
		{
			this.Init();
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Schematic)
		{
			return "ui_game_symbol_book";
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Perk)
		{
			return "ui_game_symbol_skills";
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Skill)
		{
			return "ui_game_symbol_hammer";
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.ChallengeGroup || this.unlockType == RecipeUnlockData.UnlockTypes.Challenge)
		{
			return "ui_game_symbol_challenge";
		}
		return "ui_game_symbol_book";
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x00080314 File Offset: 0x0007E514
	public string GetLevel(EntityPlayerLocal player, string recipeName)
	{
		if (this.unlockText != "")
		{
			this.Init();
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Skill)
		{
			for (int i = 0; i < this.perk.DisplayDataList.Count; i++)
			{
				ProgressionClass.DisplayData displayData = this.perk.DisplayDataList[i];
				if (displayData.Enabled)
				{
					for (int j = 0; j < displayData.UnlockDataList.Count; j++)
					{
						ProgressionClass.DisplayData.UnlockData unlockData = displayData.UnlockDataList[j];
						if (unlockData.ItemName == recipeName || (unlockData.RecipeList != null && unlockData.RecipeList.ContainsCaseInsensitive(recipeName)))
						{
							int unlockTier = unlockData.UnlockTier;
							ProgressionValue progressionValue = player.Progression.GetProgressionValue(this.perk.Name);
							return string.Format("{0}/{1}", progressionValue.Level, displayData.QualityStarts[unlockTier].ToString());
						}
					}
				}
			}
			return "--";
		}
		return "--";
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x00080421 File Offset: 0x0007E621
	public string GetIconAtlas()
	{
		return "UIAtlas";
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x00080428 File Offset: 0x0007E628
	public Color GetItemTint()
	{
		if (this.unlockText != "")
		{
			this.Init();
		}
		if (this.unlockType == RecipeUnlockData.UnlockTypes.Schematic && this.item != null)
		{
			return this.item.GetIconTint(null);
		}
		return Color.white;
	}

	// Token: 0x04000E2F RID: 3631
	[PublicizedFrom(EAccessModifier.Private)]
	public RecipeUnlockData.UnlockTypes unlockType;

	// Token: 0x04000E30 RID: 3632
	[PublicizedFrom(EAccessModifier.Private)]
	public string unlockText = "";

	// Token: 0x04000E31 RID: 3633
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass item;

	// Token: 0x04000E32 RID: 3634
	[PublicizedFrom(EAccessModifier.Private)]
	public ProgressionClass perk;

	// Token: 0x04000E33 RID: 3635
	[PublicizedFrom(EAccessModifier.Private)]
	public ChallengeGroup challengeGroup;

	// Token: 0x04000E34 RID: 3636
	[PublicizedFrom(EAccessModifier.Private)]
	public ChallengeClass challenge;

	// Token: 0x020002E2 RID: 738
	public enum UnlockTypes
	{
		// Token: 0x04000E36 RID: 3638
		None,
		// Token: 0x04000E37 RID: 3639
		Perk,
		// Token: 0x04000E38 RID: 3640
		Book,
		// Token: 0x04000E39 RID: 3641
		Skill,
		// Token: 0x04000E3A RID: 3642
		Schematic,
		// Token: 0x04000E3B RID: 3643
		ChallengeGroup,
		// Token: 0x04000E3C RID: 3644
		Challenge,
		// Token: 0x04000E3D RID: 3645
		PrefabEditorInvalid
	}
}
