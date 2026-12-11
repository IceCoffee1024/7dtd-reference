using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001034 RID: 4148
[Preserve]
public class XUiC_RecipeTrackerIngredientsList : XUiController
{
	// Token: 0x17000F5E RID: 3934
	// (get) Token: 0x060082A4 RID: 33444 RVA: 0x0031CECD File Offset: 0x0031B0CD
	// (set) Token: 0x060082A5 RID: 33445 RVA: 0x0031CED5 File Offset: 0x0031B0D5
	public Recipe Recipe
	{
		get
		{
			return this.recipe;
		}
		set
		{
			this.recipe = value;
			Recipe recipe = this.recipe;
			this.selectedCraftingTier = ((recipe != null) ? recipe.craftingTier : (-1));
			this.IsDirty = true;
			this.firstSetup = true;
		}
	}

	// Token: 0x17000F5F RID: 3935
	// (get) Token: 0x060082A6 RID: 33446 RVA: 0x0031CF04 File Offset: 0x0031B104
	// (set) Token: 0x060082A7 RID: 33447 RVA: 0x0031CF0C File Offset: 0x0031B10C
	public int Count
	{
		get
		{
			return this.count;
		}
		set
		{
			this.count = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x060082A8 RID: 33448 RVA: 0x0031CF1C File Offset: 0x0031B11C
	public override void Init()
	{
		base.Init();
		XUiC_RecipeTrackerIngredientEntry[] childrenByType = base.GetChildrenByType<XUiC_RecipeTrackerIngredientEntry>(null);
		for (int i = 0; i < childrenByType.Length; i++)
		{
			if (childrenByType[i] != null)
			{
				childrenByType[i].Owner = this;
				this.ingredientEntries.Add(childrenByType[i]);
			}
		}
	}

	// Token: 0x060082A9 RID: 33449 RVA: 0x0031CF61 File Offset: 0x0031B161
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.PlayerInventory.OnBackpackItemsChanged += this.PlayerInventory_OnBackpackItemsChanged;
		this.xui.PlayerInventory.OnToolbeltItemsChanged += this.PlayerInventory_OnToolbeltItemsChanged;
	}

	// Token: 0x060082AA RID: 33450 RVA: 0x0031CFA1 File Offset: 0x0031B1A1
	public override void OnClose()
	{
		base.OnClose();
		this.xui.PlayerInventory.OnBackpackItemsChanged -= this.PlayerInventory_OnBackpackItemsChanged;
		this.xui.PlayerInventory.OnToolbeltItemsChanged -= this.PlayerInventory_OnToolbeltItemsChanged;
	}

	// Token: 0x060082AB RID: 33451 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void PlayerInventory_OnToolbeltItemsChanged()
	{
		this.IsDirty = true;
	}

	// Token: 0x060082AC RID: 33452 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void PlayerInventory_OnBackpackItemsChanged()
	{
		this.IsDirty = true;
	}

	// Token: 0x060082AD RID: 33453 RVA: 0x0031CFE4 File Offset: 0x0031B1E4
	public override void Update(float _dt)
	{
		if (this.IsDirty)
		{
			if (this.recipe != null)
			{
				bool flag = true;
				int num = this.ingredientEntries.Count;
				int num2 = this.recipe.ingredients.Count;
				int num3 = ((this.selectedCraftingTier == -1) ? this.recipe.GetCraftingTier(this.xui.playerUI.entityPlayer) : this.selectedCraftingTier);
				for (int i = 0; i < num; i++)
				{
					XUiC_RecipeTrackerIngredientEntry xuiC_RecipeTrackerIngredientEntry = this.ingredientEntries[i];
					ItemStack itemStack = ((i < num2) ? this.recipe.ingredients[i].Clone() : null);
					if (itemStack != null && this.recipe.UseIngredientModifier)
					{
						itemStack.count = (int)EffectManager.GetValue(PassiveEffects.CraftingIngredientCount, null, (float)itemStack.count, this.xui.playerUI.entityPlayer, this.recipe, FastTags<TagGroup.Global>.Parse(itemStack.itemValue.ItemClass.GetItemName()), true, true, true, true, true, num3, true, false);
						if (itemStack.count > 0)
						{
							itemStack.count = (int)((float)itemStack.count * XUiM_Recipes.GetCraftingInputModifier(this.recipe));
							if (XUiM_Recipes.CraftingInputModifier > 0f)
							{
								itemStack.count = Utils.FastMax(1, itemStack.count);
							}
						}
					}
					if (itemStack == null || (itemStack != null && itemStack.count > 0))
					{
						xuiC_RecipeTrackerIngredientEntry.Ingredient = itemStack;
					}
					else
					{
						xuiC_RecipeTrackerIngredientEntry.Ingredient = null;
					}
					if (xuiC_RecipeTrackerIngredientEntry.Ingredient != null && !xuiC_RecipeTrackerIngredientEntry.IsComplete)
					{
						flag = false;
					}
				}
				if (this.firstSetup)
				{
					this.lastComplete = flag;
					this.firstSetup = false;
				}
				if (flag && !this.lastComplete)
				{
					GameManager.ShowTooltip(this.xui.playerUI.entityPlayer, "ttAllIngredientsFound", Localization.Get(this.recipe.GetName(), false, null), null, null, false, false, 0f);
					this.lastComplete = flag;
					this.IsDirty = false;
					base.Update(_dt);
					return;
				}
				this.lastComplete = flag;
			}
			else
			{
				int num4 = this.ingredientEntries.Count;
				for (int j = 0; j < num4; j++)
				{
					this.ingredientEntries[j].Ingredient = null;
				}
			}
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x060082AE RID: 33454 RVA: 0x0031D234 File Offset: 0x0031B434
	public int GetActiveIngredientCount()
	{
		if (this.recipe == null)
		{
			return 0;
		}
		int num = ((this.selectedCraftingTier == -1) ? this.recipe.GetCraftingTier(this.xui.playerUI.entityPlayer) : this.selectedCraftingTier);
		int num2 = 0;
		for (int i = 0; i < this.recipe.ingredients.Count; i++)
		{
			ItemStack itemStack = this.recipe.ingredients[i];
			if (this.recipe.UseIngredientModifier)
			{
				int num3 = (int)EffectManager.GetValue(PassiveEffects.CraftingIngredientCount, null, (float)itemStack.count, this.xui.playerUI.entityPlayer, this.recipe, FastTags<TagGroup.Global>.Parse(itemStack.itemValue.ItemClass.GetItemName()), true, true, true, true, true, num, true, false);
				if (num3 > 0)
				{
					num3 = (int)((float)num3 * XUiM_Recipes.GetCraftingInputModifier(this.recipe));
					if (XUiM_Recipes.CraftingInputModifier > 0f)
					{
						num3 = Utils.FastMax(1, num3);
					}
				}
				if (num3 > 0)
				{
					num2++;
				}
			}
		}
		return num2;
	}

	// Token: 0x060082AF RID: 33455 RVA: 0x0031D33C File Offset: 0x0031B53C
	public override bool ParseAttribute(string name, string value)
	{
		if (name == "complete_icon")
		{
			this.completeIconName = value;
			return true;
		}
		if (name == "incomplete_icon")
		{
			this.incompleteIconName = value;
			return true;
		}
		if (name == "complete_color")
		{
			Color32 color = StringParsers.ParseColor(value);
			this.completeColor = string.Format("{0},{1},{2},{3}", new object[] { color.r, color.g, color.b, color.a });
			this.completeHexColor = Utils.ColorToHex(color);
			return true;
		}
		if (!(name == "incomplete_color"))
		{
			return base.ParseAttribute(name, value);
		}
		Color32 color2 = StringParsers.ParseColor(value);
		this.incompleteColor = string.Format("{0},{1},{2},{3}", new object[] { color2.r, color2.g, color2.b, color2.a });
		this.incompleteHexColor = Utils.ColorToHex(color2);
		return true;
	}

	// Token: 0x040060D6 RID: 24790
	[PublicizedFrom(EAccessModifier.Private)]
	public Recipe recipe;

	// Token: 0x040060D7 RID: 24791
	[PublicizedFrom(EAccessModifier.Private)]
	public int selectedCraftingTier;

	// Token: 0x040060D8 RID: 24792
	[PublicizedFrom(EAccessModifier.Private)]
	public int count = 1;

	// Token: 0x040060D9 RID: 24793
	[PublicizedFrom(EAccessModifier.Private)]
	public List<XUiC_RecipeTrackerIngredientEntry> ingredientEntries = new List<XUiC_RecipeTrackerIngredientEntry>();

	// Token: 0x040060DA RID: 24794
	[PublicizedFrom(EAccessModifier.Private)]
	public bool firstSetup;

	// Token: 0x040060DB RID: 24795
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastComplete;

	// Token: 0x040060DC RID: 24796
	public string completeIconName = "";

	// Token: 0x040060DD RID: 24797
	public string incompleteIconName = "";

	// Token: 0x040060DE RID: 24798
	public string completeHexColor = "FF00FF00";

	// Token: 0x040060DF RID: 24799
	public string incompleteHexColor = "FFB400";

	// Token: 0x040060E0 RID: 24800
	public string warningHexColor = "FFFF00FF";

	// Token: 0x040060E1 RID: 24801
	public string inactiveHexColor = "888888FF";

	// Token: 0x040060E2 RID: 24802
	public string activeHexColor = "FFFFFFFF";

	// Token: 0x040060E3 RID: 24803
	public string completeColor = "0,255,0,255";

	// Token: 0x040060E4 RID: 24804
	public string incompleteColor = "255, 180, 0, 255";

	// Token: 0x040060E5 RID: 24805
	public string warningColor = "255,255,0,255";
}
