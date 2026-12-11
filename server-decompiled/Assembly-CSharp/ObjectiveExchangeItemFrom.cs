using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009A2 RID: 2466
[Preserve]
public class ObjectiveExchangeItemFrom : BaseObjective
{
	// Token: 0x170007BD RID: 1981
	// (get) Token: 0x060047C4 RID: 18372 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Number;
		}
	}

	// Token: 0x060047C5 RID: 18373 RVA: 0x001C40E0 File Offset: 0x001C22E0
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveExchangeItemFrom_keyword", false, null);
		this.expectedItem = ItemClass.GetItem(this.ID, false);
		this.expectedItemClass = ItemClass.GetItemClass(this.ID, false);
		this.exchangeCount = Convert.ToInt32(this.Value);
	}

	// Token: 0x060047C6 RID: 18374 RVA: 0x001C4134 File Offset: 0x001C2334
	public override void SetupDisplay()
	{
		base.Description = string.Format(this.keyword, this.expectedItemClass.GetLocalizedItemName());
		this.StatusText = string.Format("{0}/{1}", base.CurrentValue, this.exchangeCount);
	}

	// Token: 0x060047C7 RID: 18375 RVA: 0x001C4183 File Offset: 0x001C2383
	public override void AddHooks()
	{
		QuestEventManager.Current.ExchangeFromItem += this.Current_ExchangeItem;
	}

	// Token: 0x060047C8 RID: 18376 RVA: 0x001C419B File Offset: 0x001C239B
	public override void RemoveHooks()
	{
		QuestEventManager.Current.ExchangeFromItem -= this.Current_ExchangeItem;
	}

	// Token: 0x060047C9 RID: 18377 RVA: 0x001C41B4 File Offset: 0x001C23B4
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_ExchangeItem(ItemStack itemStack)
	{
		if (base.Complete)
		{
			return;
		}
		if (itemStack.itemValue.type == this.expectedItem.type && base.OwnerQuest.CheckRequirements())
		{
			base.CurrentValue += (byte)itemStack.count;
			this.Refresh();
		}
	}

	// Token: 0x060047CA RID: 18378 RVA: 0x001C420A File Offset: 0x001C240A
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		base.Complete = (int)base.CurrentValue >= this.exchangeCount;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x060047CB RID: 18379 RVA: 0x001C4244 File Offset: 0x001C2444
	public override BaseObjective Clone()
	{
		ObjectiveExchangeItemFrom objectiveExchangeItemFrom = new ObjectiveExchangeItemFrom();
		this.CopyValues(objectiveExchangeItemFrom);
		return objectiveExchangeItemFrom;
	}

	// Token: 0x060047CC RID: 18380 RVA: 0x001C425F File Offset: 0x001C245F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", this.expectedItem.ItemClass.Name);
		parameters.Add("count", this.exchangeCount);
	}

	// Token: 0x040039B1 RID: 14769
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	// Token: 0x040039B2 RID: 14770
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	// Token: 0x040039B3 RID: 14771
	[PublicizedFrom(EAccessModifier.Private)]
	public int exchangeCount;
}
