using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009BF RID: 2495
[Preserve]
public class ObjectiveScrap : BaseObjective
{
	// Token: 0x170007E5 RID: 2021
	// (get) Token: 0x0600490D RID: 18701 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Number;
		}
	}

	// Token: 0x0600490E RID: 18702 RVA: 0x001CB0FC File Offset: 0x001C92FC
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveScrap_keyword", false, null);
		this.expectedItem = ItemClass.GetItem(this.ID, false);
		this.expectedItemClass = ItemClass.GetItemClass(this.ID, false);
		this.scrapCount = Convert.ToInt32(this.Value);
	}

	// Token: 0x0600490F RID: 18703 RVA: 0x001CB150 File Offset: 0x001C9350
	public override void SetupDisplay()
	{
		base.Description = string.Format(this.keyword, this.expectedItemClass.GetLocalizedItemName());
		this.StatusText = string.Format("{0}/{1}", base.CurrentValue, this.scrapCount);
	}

	// Token: 0x06004910 RID: 18704 RVA: 0x001CB19F File Offset: 0x001C939F
	public override void AddHooks()
	{
		QuestEventManager.Current.ScrapItem += this.Current_ScrapItem;
	}

	// Token: 0x06004911 RID: 18705 RVA: 0x001CB1B7 File Offset: 0x001C93B7
	public override void RemoveHooks()
	{
		QuestEventManager.Current.ScrapItem -= this.Current_ScrapItem;
	}

	// Token: 0x06004912 RID: 18706 RVA: 0x001CB1D0 File Offset: 0x001C93D0
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_ScrapItem(ItemStack stack)
	{
		if (base.Complete)
		{
			return;
		}
		if (stack.itemValue.type == this.expectedItem.type && base.OwnerQuest.CheckRequirements())
		{
			base.CurrentValue += (byte)stack.count;
			this.Refresh();
		}
	}

	// Token: 0x06004913 RID: 18707 RVA: 0x001CB226 File Offset: 0x001C9426
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		base.Complete = (int)base.CurrentValue >= this.scrapCount;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x06004914 RID: 18708 RVA: 0x001CB260 File Offset: 0x001C9460
	public override BaseObjective Clone()
	{
		ObjectiveScrap objectiveScrap = new ObjectiveScrap();
		this.CopyValues(objectiveScrap);
		return objectiveScrap;
	}

	// Token: 0x06004915 RID: 18709 RVA: 0x001CB27B File Offset: 0x001C947B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", this.expectedItem.ItemClass.Name);
		parameters.Add("count", this.scrapCount);
	}

	// Token: 0x04003A4F RID: 14927
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	// Token: 0x04003A50 RID: 14928
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	// Token: 0x04003A51 RID: 14929
	[PublicizedFrom(EAccessModifier.Private)]
	public int scrapCount;
}
