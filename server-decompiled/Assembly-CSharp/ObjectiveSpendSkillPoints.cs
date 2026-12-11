using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009C0 RID: 2496
[Preserve]
public class ObjectiveSpendSkillPoints : BaseObjective
{
	// Token: 0x170007E6 RID: 2022
	// (get) Token: 0x06004917 RID: 18711 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Number;
		}
	}

	// Token: 0x06004918 RID: 18712 RVA: 0x001CB2C3 File Offset: 0x001C94C3
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveSpendSkillPoints_keyword", false, null);
		this.pointCount = Convert.ToInt32(this.Value);
	}

	// Token: 0x06004919 RID: 18713 RVA: 0x001CB2E8 File Offset: 0x001C94E8
	public override void SetupDisplay()
	{
		base.Description = string.Format(this.keyword, (this.ID != null) ? this.ID : "Any");
		this.StatusText = string.Format("{0}/{1}", base.CurrentValue, this.pointCount);
	}

	// Token: 0x0600491A RID: 18714 RVA: 0x001CB341 File Offset: 0x001C9541
	public override void AddHooks()
	{
		QuestEventManager.Current.SkillPointSpent += this.Current_SkillPointSpent;
	}

	// Token: 0x0600491B RID: 18715 RVA: 0x001CB359 File Offset: 0x001C9559
	public override void RemoveHooks()
	{
		QuestEventManager.Current.SkillPointSpent -= this.Current_SkillPointSpent;
	}

	// Token: 0x0600491C RID: 18716 RVA: 0x001CB374 File Offset: 0x001C9574
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_SkillPointSpent(string skillName)
	{
		if (base.Complete)
		{
			return;
		}
		if ((this.ID == null || skillName.EqualsCaseInsensitive(this.ID)) && base.OwnerQuest.CheckRequirements())
		{
			byte currentValue = base.CurrentValue;
			base.CurrentValue = currentValue + 1;
		}
		this.Refresh();
	}

	// Token: 0x0600491D RID: 18717 RVA: 0x001CB3C4 File Offset: 0x001C95C4
	public override void Refresh()
	{
		if ((int)base.CurrentValue > this.pointCount)
		{
			base.CurrentValue = (byte)this.pointCount;
		}
		base.Complete = (int)base.CurrentValue >= this.pointCount;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x0600491E RID: 18718 RVA: 0x000027FC File Offset: 0x000009FC
	public override void RemoveObjectives()
	{
	}

	// Token: 0x0600491F RID: 18719 RVA: 0x001CB41C File Offset: 0x001C961C
	public override BaseObjective Clone()
	{
		ObjectiveSpendSkillPoints objectiveSpendSkillPoints = new ObjectiveSpendSkillPoints();
		this.CopyValues(objectiveSpendSkillPoints);
		return objectiveSpendSkillPoints;
	}

	// Token: 0x06004920 RID: 18720 RVA: 0x001CB437 File Offset: 0x001C9637
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("count", this.pointCount);
	}

	// Token: 0x04003A52 RID: 14930
	[PublicizedFrom(EAccessModifier.Private)]
	public int pointCount;
}
