using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000996 RID: 2454
[Preserve]
public class ObjectiveAssemble : BaseObjective
{
	// Token: 0x06004743 RID: 18243 RVA: 0x001C237D File Offset: 0x001C057D
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveAssemble_keyword", false, null);
		this.expectedItem = ItemClass.GetItem(this.ID, false);
		this.expectedItemClass = ItemClass.GetItemClass(this.ID, false);
	}

	// Token: 0x06004744 RID: 18244 RVA: 0x001C23B5 File Offset: 0x001C05B5
	public override void SetupDisplay()
	{
		base.Description = string.Format(this.keyword, this.expectedItemClass.GetLocalizedItemName());
		this.StatusText = "";
	}

	// Token: 0x06004745 RID: 18245 RVA: 0x001C23DE File Offset: 0x001C05DE
	public override void AddHooks()
	{
		QuestEventManager.Current.AssembleItem += this.Current_AssembleItem;
	}

	// Token: 0x06004746 RID: 18246 RVA: 0x001C23F6 File Offset: 0x001C05F6
	public override void RemoveHooks()
	{
		QuestEventManager.Current.AssembleItem -= this.Current_AssembleItem;
	}

	// Token: 0x06004747 RID: 18247 RVA: 0x001C240E File Offset: 0x001C060E
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_AssembleItem(ItemStack stack)
	{
		if (stack.itemValue.type == this.expectedItem.type && base.OwnerQuest.CheckRequirements())
		{
			base.CurrentValue = 1;
			this.Refresh();
		}
	}

	// Token: 0x06004748 RID: 18248 RVA: 0x001C2444 File Offset: 0x001C0644
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		bool flag = base.CurrentValue == 1;
		base.Complete = flag;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x06004749 RID: 18249 RVA: 0x001C2484 File Offset: 0x001C0684
	public override BaseObjective Clone()
	{
		ObjectiveAssemble objectiveAssemble = new ObjectiveAssemble();
		this.CopyValues(objectiveAssemble);
		return objectiveAssemble;
	}

	// Token: 0x0600474A RID: 18250 RVA: 0x001C249F File Offset: 0x001C069F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("expected_item_id", this.expectedItem.ItemClass.Name);
	}

	// Token: 0x04003983 RID: 14723
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemValue expectedItem = ItemValue.None;

	// Token: 0x04003984 RID: 14724
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass expectedItemClass;

	// Token: 0x04003985 RID: 14725
	[PublicizedFrom(EAccessModifier.Private)]
	public bool assembled;
}
