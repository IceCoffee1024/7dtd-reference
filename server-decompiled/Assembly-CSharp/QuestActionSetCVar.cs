using System;
using System.Globalization;
using UnityEngine.Scripting;

// Token: 0x0200097A RID: 2426
[Preserve]
public class QuestActionSetCVar : BaseQuestAction
{
	// Token: 0x06004677 RID: 18039 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetupAction()
	{
	}

	// Token: 0x06004678 RID: 18040 RVA: 0x001C0211 File Offset: 0x001BE411
	public override void PerformAction(Quest ownerQuest)
	{
		ownerQuest.OwnerJournal.OwnerPlayer.Buffs.SetCustomVar(this.ID, StringParsers.ParseFloat(this.Value, 0, -1, NumberStyles.Any), true, CVarOperation.set, false);
	}

	// Token: 0x06004679 RID: 18041 RVA: 0x001C0244 File Offset: 0x001BE444
	public override BaseQuestAction Clone()
	{
		QuestActionSetCVar questActionSetCVar = new QuestActionSetCVar();
		base.CopyValues(questActionSetCVar);
		return questActionSetCVar;
	}

	// Token: 0x0600467A RID: 18042 RVA: 0x001C025F File Offset: 0x001BE45F
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(QuestActionSetCVar.PropCVar, ref this.ID);
	}

	// Token: 0x040038FD RID: 14589
	[PublicizedFrom(EAccessModifier.Protected)]
	public static string PropCVar = "cvar";
}
