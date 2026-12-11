using System;
using System.Collections.Generic;

// Token: 0x020002F1 RID: 753
public class DialogResponse : BaseStatement
{
	// Token: 0x0600158D RID: 5517 RVA: 0x00081138 File Offset: 0x0007F338
	public DialogResponse(string newID)
	{
		this.ID = newID;
		this.HeaderName = string.Format("Response : {0}", newID);
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0008116E File Offset: 0x0007F36E
	[PublicizedFrom(EAccessModifier.Internal)]
	public static DialogResponse NextStatementEntry(string nextStatementID)
	{
		DialogResponse.nextStatementEntry.NextStatementID = nextStatementID;
		DialogResponse.nextStatementEntry.Text = "[" + Localization.Get("xuiNext", false, null) + "]";
		return DialogResponse.nextStatementEntry;
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x000811A5 File Offset: 0x0007F3A5
	[PublicizedFrom(EAccessModifier.Internal)]
	public void AddRequirement(BaseDialogRequirement requirement)
	{
		this.RequirementList.Add(requirement);
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x000811B3 File Offset: 0x0007F3B3
	public string GetRequiredDescription(EntityPlayer player)
	{
		if (this.RequirementList.Count == 0)
		{
			return "";
		}
		return this.RequirementList[0].GetRequiredDescription(player);
	}

	// Token: 0x04000E7F RID: 3711
	public List<BaseDialogRequirement> RequirementList = new List<BaseDialogRequirement>();

	// Token: 0x04000E80 RID: 3712
	public string ReturnStatementID = "";

	// Token: 0x04000E81 RID: 3713
	[PublicizedFrom(EAccessModifier.Private)]
	public static DialogResponse nextStatementEntry = new DialogResponse("__nextStatementEntry");
}
