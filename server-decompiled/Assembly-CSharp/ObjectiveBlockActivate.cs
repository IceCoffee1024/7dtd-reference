using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000998 RID: 2456
[Preserve]
public class ObjectiveBlockActivate : BaseObjective
{
	// Token: 0x170007B3 RID: 1971
	// (get) Token: 0x0600475A RID: 18266 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Boolean;
		}
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x001C2830 File Offset: 0x001C0A30
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveBlockActivate_keyword", false, null);
		this.localizedName = ((this.ID != "" && this.ID != null) ? Localization.Get(this.ID, false, null) : "Any Block");
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x001C2883 File Offset: 0x001C0A83
	public override void SetupDisplay()
	{
		base.Description = string.Format(this.keyword, this.localizedName);
	}

	// Token: 0x0600475D RID: 18269 RVA: 0x000027FC File Offset: 0x000009FC
	public override void AddHooks()
	{
	}

	// Token: 0x0600475E RID: 18270 RVA: 0x000027FC File Offset: 0x000009FC
	public override void RemoveHooks()
	{
	}

	// Token: 0x0600475F RID: 18271 RVA: 0x001C289C File Offset: 0x001C0A9C
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_BlockActivate(string blockName)
	{
		if (base.Complete)
		{
			return;
		}
		if ((this.ID == null || this.ID == "" || this.ID.EqualsCaseInsensitive(blockName)) && base.OwnerQuest.CheckRequirements())
		{
			base.CurrentValue = 1;
			this.Refresh();
		}
	}

	// Token: 0x06004760 RID: 18272 RVA: 0x001C28F4 File Offset: 0x001C0AF4
	public override void Refresh()
	{
		bool flag = base.CurrentValue == 1;
		base.Complete = flag;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x06004761 RID: 18273 RVA: 0x001C292C File Offset: 0x001C0B2C
	public override BaseObjective Clone()
	{
		ObjectiveBlockActivate objectiveBlockActivate = new ObjectiveBlockActivate();
		this.CopyValues(objectiveBlockActivate);
		return objectiveBlockActivate;
	}

	// Token: 0x06004762 RID: 18274 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
	}

	// Token: 0x04003991 RID: 14737
	[PublicizedFrom(EAccessModifier.Private)]
	public string localizedName = "";
}
