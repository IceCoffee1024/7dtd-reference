using System;
using UnityEngine.Scripting;

// Token: 0x0200097B RID: 2427
[Preserve]
public class QuestActionShowMessageWindow : BaseQuestAction
{
	// Token: 0x0600467D RID: 18045 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetupAction()
	{
	}

	// Token: 0x0600467E RID: 18046 RVA: 0x001C0285 File Offset: 0x001BE485
	public override void PerformAction(Quest ownerQuest)
	{
		XUiC_MessageBoxWindowGroup.ShowOk(LocalPlayerUI.GetUIForPrimaryPlayer().xui, Localization.Get(this.title, false, null), Localization.Get(this.message, false, null), "ui_game_symbol_pen", null, true, true, false);
	}

	// Token: 0x0600467F RID: 18047 RVA: 0x001C02BC File Offset: 0x001BE4BC
	public override BaseQuestAction Clone()
	{
		QuestActionShowMessageWindow questActionShowMessageWindow = new QuestActionShowMessageWindow();
		base.CopyValues(questActionShowMessageWindow);
		questActionShowMessageWindow.message = this.message;
		questActionShowMessageWindow.title = this.title;
		return questActionShowMessageWindow;
	}

	// Token: 0x06004680 RID: 18048 RVA: 0x001C02EF File Offset: 0x001BE4EF
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(QuestActionShowMessageWindow.PropMessage, ref this.message);
		properties.ParseString(QuestActionShowMessageWindow.PropTitle, ref this.title);
	}

	// Token: 0x040038FE RID: 14590
	[PublicizedFrom(EAccessModifier.Private)]
	public static string PropMessage = "message";

	// Token: 0x040038FF RID: 14591
	[PublicizedFrom(EAccessModifier.Private)]
	public static string PropTitle = "title";

	// Token: 0x04003900 RID: 14592
	[PublicizedFrom(EAccessModifier.Private)]
	public string message = "";

	// Token: 0x04003901 RID: 14593
	[PublicizedFrom(EAccessModifier.Private)]
	public string title = "";
}
