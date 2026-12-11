using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200099C RID: 2460
[Preserve]
public class ObjectiveBuff : BaseObjective
{
	// Token: 0x06004782 RID: 18306 RVA: 0x001C3091 File Offset: 0x001C1291
	public override void SetupObjective()
	{
		this.keyword = Localization.Get("ObjectiveBuff_keyword", false, null);
		this.name = BuffManager.GetBuff(this.ID).Name;
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x001C30BB File Offset: 0x001C12BB
	public override void SetupDisplay()
	{
		byte currentValue = base.CurrentValue;
		base.Description = string.Format(this.keyword, this.name);
		this.StatusText = "";
	}

	// Token: 0x06004784 RID: 18308 RVA: 0x000027FC File Offset: 0x000009FC
	public override void AddHooks()
	{
	}

	// Token: 0x06004785 RID: 18309 RVA: 0x000027FC File Offset: 0x000009FC
	public override void RemoveHooks()
	{
	}

	// Token: 0x06004786 RID: 18310 RVA: 0x001C30E8 File Offset: 0x001C12E8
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

	// Token: 0x06004787 RID: 18311 RVA: 0x001C3128 File Offset: 0x001C1328
	public override BaseObjective Clone()
	{
		ObjectiveBuff objectiveBuff = new ObjectiveBuff();
		this.CopyValues(objectiveBuff);
		return objectiveBuff;
	}

	// Token: 0x06004788 RID: 18312 RVA: 0x001C3144 File Offset: 0x001C1344
	public override string ParseBinding(string bindingName)
	{
		string id = this.ID;
		string value = this.Value;
		if (bindingName == "name")
		{
			return BuffManager.GetBuff(id).Name;
		}
		return "";
	}

	// Token: 0x06004789 RID: 18313 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
	}

	// Token: 0x04003998 RID: 14744
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";
}
