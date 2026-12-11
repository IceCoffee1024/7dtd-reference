using System;
using System.Collections.Generic;

// Token: 0x020002ED RID: 749
public class Dialog
{
	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06001571 RID: 5489 RVA: 0x00080D20 File Offset: 0x0007EF20
	// (set) Token: 0x06001572 RID: 5490 RVA: 0x00080D3C File Offset: 0x0007EF3C
	public DialogStatement CurrentStatement
	{
		get
		{
			if (this.ChildDialog != null)
			{
				return this.ChildDialog.CurrentStatement;
			}
			return this.currentStatement;
		}
		set
		{
			if (this.ChildDialog != null)
			{
				this.ChildDialog.CurrentStatement = value;
				return;
			}
			this.currentStatement = value;
		}
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x00080D5C File Offset: 0x0007EF5C
	public Dialog(string newID)
	{
		this.ID = newID;
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x00080DD0 File Offset: 0x0007EFD0
	[PublicizedFrom(EAccessModifier.Internal)]
	public DialogStatement GetStatement(string currentStatementID)
	{
		if (this.ChildDialog != null)
		{
			return this.ChildDialog.GetStatement(currentStatementID);
		}
		if (currentStatementID == "")
		{
			currentStatementID = this.StartStatementID;
		}
		for (int i = 0; i < this.Statements.Count; i++)
		{
			if (this.Statements[i].ID == currentStatementID)
			{
				return this.Statements[i];
			}
		}
		return null;
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x00080E44 File Offset: 0x0007F044
	[PublicizedFrom(EAccessModifier.Internal)]
	public DialogResponse GetResponse(string currentResponseID)
	{
		if (this.ChildDialog != null)
		{
			return this.ChildDialog.GetResponse(currentResponseID);
		}
		for (int i = 0; i < this.Responses.Count; i++)
		{
			if (this.Responses[i].ID == currentResponseID)
			{
				return this.Responses[i];
			}
		}
		return null;
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x00080EA4 File Offset: 0x0007F0A4
	[PublicizedFrom(EAccessModifier.Internal)]
	public DialogStatement GetFirstStatment(EntityPlayer player)
	{
		string text = this.StartStatementID;
		for (int i = 0; i < this.Phases.Count; i++)
		{
			bool flag = true;
			for (int j = 0; j < this.Phases[i].RequirementList.Count; j++)
			{
				if (!this.Phases[i].RequirementList[j].CheckRequirement(player, this.CurrentOwner))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				text = this.Phases[i].StartStatementID;
				break;
			}
		}
		for (int k = 0; k < this.Statements.Count; k++)
		{
			if (this.Statements[k].ID == text)
			{
				return this.Statements[k];
			}
		}
		return null;
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x00080F74 File Offset: 0x0007F174
	public void RestartDialog(EntityPlayer player)
	{
		this.CurrentStatement = this.GetFirstStatment(player);
		this.ChildDialog = null;
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x00080F8C File Offset: 0x0007F18C
	public void SelectResponse(DialogResponse response, EntityPlayer player)
	{
		if (this.ChildDialog != null)
		{
			this.ChildDialog.SelectResponse(response, player);
			return;
		}
		if (response.Actions.Count > 0)
		{
			for (int i = 0; i < response.Actions.Count; i++)
			{
				response.Actions[i].PerformAction(player);
			}
		}
		if (response is DialogResponseQuest)
		{
			DialogResponseQuest dialogResponseQuest = response as DialogResponseQuest;
			QuestClass questClass = dialogResponseQuest.Quest.QuestClass;
			this.CurrentStatement = new DialogStatement("");
			this.CurrentStatement.NextStatementID = dialogResponseQuest.NextStatementID;
			this.CurrentStatement.Text = dialogResponseQuest.Quest.GetParsedText(questClass.StatementText);
			return;
		}
		this.CurrentStatement = this.GetStatement(response.NextStatementID);
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x00081050 File Offset: 0x0007F250
	public static void Cleanup()
	{
		Dialog.DialogList.Clear();
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x0008105C File Offset: 0x0007F25C
	public static void ReloadDialogs()
	{
		Dialog.Cleanup();
		WorldStaticData.Reset("dialogs");
	}

	// Token: 0x04000E6A RID: 3690
	public static Dictionary<string, Dialog> DialogList = new Dictionary<string, Dialog>();

	// Token: 0x04000E6B RID: 3691
	public string ID = "";

	// Token: 0x04000E6C RID: 3692
	public string StartStatementID = "";

	// Token: 0x04000E6D RID: 3693
	public string StartResponseID = "";

	// Token: 0x04000E6E RID: 3694
	public List<DialogPhase> Phases = new List<DialogPhase>();

	// Token: 0x04000E6F RID: 3695
	public List<DialogStatement> Statements = new List<DialogStatement>();

	// Token: 0x04000E70 RID: 3696
	public List<DialogResponse> Responses = new List<DialogResponse>();

	// Token: 0x04000E71 RID: 3697
	public EntityNPC CurrentOwner;

	// Token: 0x04000E72 RID: 3698
	public Dialog ChildDialog;

	// Token: 0x04000E73 RID: 3699
	public List<QuestEntry> QuestEntryList = new List<QuestEntry>();

	// Token: 0x04000E74 RID: 3700
	[PublicizedFrom(EAccessModifier.Private)]
	public DialogStatement currentStatement;

	// Token: 0x04000E75 RID: 3701
	public string currentReturnStatement = "";
}
