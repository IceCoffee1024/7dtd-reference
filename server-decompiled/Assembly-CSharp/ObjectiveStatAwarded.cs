using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009C1 RID: 2497
[Preserve]
public class ObjectiveStatAwarded : BaseObjective
{
	// Token: 0x170007E7 RID: 2023
	// (get) Token: 0x06004922 RID: 18722 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Number;
		}
	}

	// Token: 0x06004923 RID: 18723 RVA: 0x001CB450 File Offset: 0x001C9650
	public override void SetupObjective()
	{
		this.keyword = this.statText;
		this.neededCount = Convert.ToInt32(this.Value);
	}

	// Token: 0x06004924 RID: 18724 RVA: 0x001CB46F File Offset: 0x001C966F
	public override void SetupDisplay()
	{
		base.Description = this.statText;
		this.StatusText = string.Format("{0}/{1}", base.CurrentValue, this.neededCount);
	}

	// Token: 0x06004925 RID: 18725 RVA: 0x001CB4A3 File Offset: 0x001C96A3
	public override void AddHooks()
	{
		QuestEventManager.Current.QuestAwardCredit += this.Current_QuestAwardCredit;
	}

	// Token: 0x06004926 RID: 18726 RVA: 0x001CB4BB File Offset: 0x001C96BB
	public override void RemoveHooks()
	{
		QuestEventManager.Current.QuestAwardCredit -= this.Current_QuestAwardCredit;
	}

	// Token: 0x06004927 RID: 18727 RVA: 0x001CB4D3 File Offset: 0x001C96D3
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_QuestAwardCredit(string stat, int awardCount)
	{
		if (base.Complete)
		{
			return;
		}
		if (this.statName.EqualsCaseInsensitive(stat))
		{
			base.CurrentValue += (byte)awardCount;
			if ((int)base.CurrentValue >= this.neededCount)
			{
				this.Refresh();
			}
		}
	}

	// Token: 0x06004928 RID: 18728 RVA: 0x001CB510 File Offset: 0x001C9710
	public override void Refresh()
	{
		if ((int)base.CurrentValue > this.neededCount)
		{
			base.CurrentValue = (byte)this.neededCount;
		}
		base.Complete = (int)base.CurrentValue >= this.neededCount;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x06004929 RID: 18729 RVA: 0x000027FC File Offset: 0x000009FC
	public override void RemoveObjectives()
	{
	}

	// Token: 0x0600492A RID: 18730 RVA: 0x001CB566 File Offset: 0x001C9766
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectiveStatAwarded objectiveStatAwarded = (ObjectiveStatAwarded)objective;
		objectiveStatAwarded.statName = this.statName;
		objectiveStatAwarded.statText = this.statText;
	}

	// Token: 0x0600492B RID: 18731 RVA: 0x001CB58C File Offset: 0x001C978C
	public override BaseObjective Clone()
	{
		ObjectiveStatAwarded objectiveStatAwarded = new ObjectiveStatAwarded();
		this.CopyValues(objectiveStatAwarded);
		return objectiveStatAwarded;
	}

	// Token: 0x0600492C RID: 18732 RVA: 0x001CB5A8 File Offset: 0x001C97A8
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		string text = "";
		properties.ParseString(ObjectiveStatAwarded.PropStatName, ref this.statName);
		properties.ParseString(ObjectiveStatAwarded.PropStatText, ref this.statText);
		if (properties.Contains(ObjectiveStatAwarded.PropNeededCount))
		{
			int num = 0;
			properties.ParseInt(ObjectiveStatAwarded.PropNeededCount, ref num);
			this.Value = num.ToString();
		}
		properties.ParseString(ObjectiveStatAwarded.PropStatTextKey, ref text);
		if (text != "")
		{
			this.statText = Localization.Get(text, false, null);
		}
	}

	// Token: 0x0600492D RID: 18733 RVA: 0x001CB635 File Offset: 0x001C9835
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("stat_name", this.statName);
	}

	// Token: 0x04003A53 RID: 14931
	[PublicizedFrom(EAccessModifier.Private)]
	public string statName = "";

	// Token: 0x04003A54 RID: 14932
	[PublicizedFrom(EAccessModifier.Private)]
	public string statText = "";

	// Token: 0x04003A55 RID: 14933
	[PublicizedFrom(EAccessModifier.Private)]
	public int neededCount;

	// Token: 0x04003A56 RID: 14934
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStatName = "stat_name";

	// Token: 0x04003A57 RID: 14935
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStatText = "stat_text";

	// Token: 0x04003A58 RID: 14936
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropStatTextKey = "stat_text_key";

	// Token: 0x04003A59 RID: 14937
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropNeededCount = "count";
}
