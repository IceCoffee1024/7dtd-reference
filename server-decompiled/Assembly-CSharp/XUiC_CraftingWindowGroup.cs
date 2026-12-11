using System;
using UnityEngine.Scripting;

// Token: 0x02000F2D RID: 3885
[Preserve]
public class XUiC_CraftingWindowGroup : XUiController
{
	// Token: 0x17000E4B RID: 3659
	// (get) Token: 0x06007939 RID: 31033 RVA: 0x002DFECB File Offset: 0x002DE0CB
	// (set) Token: 0x0600793A RID: 31034 RVA: 0x002DFED3 File Offset: 0x002DE0D3
	public string Workstation
	{
		get
		{
			return this.workstation;
		}
		set
		{
			this.workstation = value;
			if (this.recipeList != null)
			{
				this.recipeList.Workstation = this.workstation;
			}
		}
	}

	// Token: 0x0600793B RID: 31035 RVA: 0x002DFEF8 File Offset: 0x002DE0F8
	public override void Init()
	{
		base.Init();
		this.recipeList = base.GetChildByType<XUiC_RecipeList>();
		this.craftingQueue = base.GetChildByType<XUiC_CraftingQueue>();
		this.craftCountControl = base.GetChildByType<XUiC_RecipeCraftCount>();
		this.categoryList = base.GetChildByType<XUiC_CategoryList>();
		this.craftInfoWindow = base.GetChildByType<XUiC_CraftingInfoWindow>();
		this.recipeList.InfoWindow = this.craftInfoWindow;
	}

	// Token: 0x0600793C RID: 31036 RVA: 0x002DFF58 File Offset: 0x002DE158
	public virtual bool AddItemToQueue(Recipe _recipe)
	{
		if (this.craftCountControl != null)
		{
			return this.craftingQueue.AddRecipeToCraft(_recipe, this.craftCountControl.Count, -1f, true, -1f);
		}
		return this.craftingQueue.AddRecipeToCraft(_recipe, 1, -1f, true, -1f);
	}

	// Token: 0x0600793D RID: 31037 RVA: 0x002DFFA8 File Offset: 0x002DE1A8
	public virtual bool AddItemToQueue(Recipe _recipe, int _count)
	{
		return this.craftingQueue.AddRecipeToCraft(_recipe, _count, -1f, true, -1f);
	}

	// Token: 0x0600793E RID: 31038 RVA: 0x002DFFC2 File Offset: 0x002DE1C2
	public virtual bool AddItemToQueue(Recipe _recipe, int _count, float _craftTime)
	{
		return this.craftingQueue.AddRecipeToCraft(_recipe, _count, _craftTime, true, -1f);
	}

	// Token: 0x0600793F RID: 31039 RVA: 0x002DFFD8 File Offset: 0x002DE1D8
	public virtual bool AddRepairItemToQueue(float _repairTime, ItemValue _itemToRepair, int _amountToRepair)
	{
		return this.craftingQueue.AddItemToRepair(_repairTime, _itemToRepair, _amountToRepair);
	}

	// Token: 0x06007940 RID: 31040 RVA: 0x002DFFE8 File Offset: 0x002DE1E8
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.recipeList != null && this.categoryList != null && this.categoryList.SetupCategoriesByWorkstation(""))
		{
			this.recipeList.Workstation = "";
			this.recipeList.SetCategory("Basics");
			this.categoryList.SetCategory("Basics");
		}
		this.xui.playerUI.windowManager.Open("windowpaging", false);
		XUiC_WindowSelector childByType = this.xui.FindWindowGroupByName("windowpaging").GetChildByType<XUiC_WindowSelector>();
		if (childByType != null)
		{
			childByType.SetSelected("crafting");
		}
	}

	// Token: 0x06007941 RID: 31041 RVA: 0x002E008C File Offset: 0x002DE28C
	public override void OnClose()
	{
		base.OnClose();
		this.xui.playerUI.windowManager.Close("windowpaging");
	}

	// Token: 0x06007942 RID: 31042 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CraftingRequirementsValid(Recipe _recipe)
	{
		return true;
	}

	// Token: 0x06007943 RID: 31043 RVA: 0x00032197 File Offset: 0x00030397
	public virtual string CraftingRequirementsInvalidMessage(Recipe _recipe)
	{
		return "";
	}

	// Token: 0x040059E9 RID: 23017
	[PublicizedFrom(EAccessModifier.Protected)]
	public string workstation = "";

	// Token: 0x040059EA RID: 23018
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool firstRun = true;

	// Token: 0x040059EB RID: 23019
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_CategoryList categoryList;

	// Token: 0x040059EC RID: 23020
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_RecipeList recipeList;

	// Token: 0x040059ED RID: 23021
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_CraftingQueue craftingQueue;

	// Token: 0x040059EE RID: 23022
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_RecipeCraftCount craftCountControl;

	// Token: 0x040059EF RID: 23023
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_CraftingInfoWindow craftInfoWindow;
}
