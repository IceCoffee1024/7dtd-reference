using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009AD RID: 2477
[Preserve]
public class ObjectiveOpenWindow : BaseObjective
{
	// Token: 0x06004854 RID: 18516 RVA: 0x001C6E21 File Offset: 0x001C5021
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveOpenWindow_keyword", false, null);
	}

	// Token: 0x06004855 RID: 18517 RVA: 0x001C6E35 File Offset: 0x001C5035
	public override void SetupDisplay()
	{
		byte currentValue = base.CurrentValue;
		base.Description = string.Format(this.keyword, this.ID);
		this.StatusText = "";
	}

	// Token: 0x06004856 RID: 18518 RVA: 0x001C6E60 File Offset: 0x001C5060
	public override void AddHooks()
	{
		QuestEventManager.Current.WindowChanged += this.Current_WindowOpened;
	}

	// Token: 0x06004857 RID: 18519 RVA: 0x001C6E78 File Offset: 0x001C5078
	public override void RemoveHooks()
	{
		QuestEventManager.Current.WindowChanged -= this.Current_WindowOpened;
	}

	// Token: 0x06004858 RID: 18520 RVA: 0x001C6E90 File Offset: 0x001C5090
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_WindowOpened(string windowName)
	{
		if (windowName.EqualsCaseInsensitive(this.ID) && base.OwnerQuest.CheckRequirements())
		{
			base.CurrentValue = 1;
			this.Refresh();
		}
	}

	// Token: 0x06004859 RID: 18521 RVA: 0x001C6EBC File Offset: 0x001C50BC
	public override void Refresh()
	{
		bool flag = base.CurrentValue == 1;
		base.Complete = flag;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x0600485A RID: 18522 RVA: 0x000027FC File Offset: 0x000009FC
	public override void RemoveObjectives()
	{
	}

	// Token: 0x0600485B RID: 18523 RVA: 0x001C6EF4 File Offset: 0x001C50F4
	public override BaseObjective Clone()
	{
		ObjectiveOpenWindow objectiveOpenWindow = new ObjectiveOpenWindow();
		this.CopyValues(objectiveOpenWindow);
		return objectiveOpenWindow;
	}

	// Token: 0x0600485C RID: 18524 RVA: 0x001C6F0F File Offset: 0x001C510F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("window_name", this.ID);
	}
}
