using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009BD RID: 2493
[Preserve]
public class ObjectiveRepair : BaseObjective
{
	// Token: 0x170007E3 RID: 2019
	// (get) Token: 0x060048FC RID: 18684 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Number;
		}
	}

	// Token: 0x060048FD RID: 18685 RVA: 0x001CAE08 File Offset: 0x001C9008
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveRepair_keyword", false, null);
		this.expectedItem = ItemClass.GetItem(this.ID, false);
		this.expectedItemClass = ItemClass.GetItemClass(this.ID, false);
		this.repairCount = Convert.ToInt32(this.Value);
	}

	// Token: 0x060048FE RID: 18686 RVA: 0x001CAE5C File Offset: 0x001C905C
	public override void SetupDisplay()
	{
		base.Description = string.Format(this.keyword, this.expectedItemClass.GetLocalizedItemName());
		this.StatusText = string.Format("{0}/{1}", base.CurrentValue, this.repairCount);
	}

	// Token: 0x060048FF RID: 18687 RVA: 0x001CAEAB File Offset: 0x001C90AB
	public override void AddHooks()
	{
		QuestEventManager.Current.RepairItem += this.Current_RepairItem;
	}

	// Token: 0x06004900 RID: 18688 RVA: 0x001CAEC3 File Offset: 0x001C90C3
	public override void RemoveHooks()
	{
		QuestEventManager.Current.RepairItem -= this.Current_RepairItem;
	}

	// Token: 0x06004901 RID: 18689 RVA: 0x001CAEDC File Offset: 0x001C90DC
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_RepairItem(ItemValue itemValue)
	{
		if (base.Complete)
		{
			return;
		}
		if (itemValue.type == this.expectedItem.type && base.OwnerQuest.CheckRequirements())
		{
			byte currentValue = base.CurrentValue;
			base.CurrentValue = currentValue + 1;
			this.Refresh();
		}
	}

	// Token: 0x06004902 RID: 18690 RVA: 0x001CAF29 File Offset: 0x001C9129
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		base.Complete = (int)base.CurrentValue >= this.repairCount;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x06004903 RID: 18691 RVA: 0x001CAF64 File Offset: 0x001C9164
	public override BaseObjective Clone()
	{
		ObjectiveRepair objectiveRepair = new ObjectiveRepair();
		this.CopyValues(objectiveRepair);
		return objectiveRepair;
	}

	// Token: 0x06004904 RID: 18692 RVA: 0x001CAF7F File Offset: 0x001C917F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", this.expectedItem.ItemClass.Name);
		parameters.Add("count", this.repairCount);
	}

	// Token: 0x04003A4C RID: 14924
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	// Token: 0x04003A4D RID: 14925
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	// Token: 0x04003A4E RID: 14926
	[PublicizedFrom(EAccessModifier.Private)]
	public int repairCount;
}
