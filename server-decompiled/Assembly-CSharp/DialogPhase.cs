using System;
using System.Collections.Generic;

// Token: 0x020002F0 RID: 752
public class DialogPhase : BaseDialogItem
{
	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06001586 RID: 5510 RVA: 0x000810D5 File Offset: 0x0007F2D5
	// (set) Token: 0x06001587 RID: 5511 RVA: 0x000810DD File Offset: 0x0007F2DD
	public string StartStatementID { get; set; }

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06001588 RID: 5512 RVA: 0x000810E6 File Offset: 0x0007F2E6
	// (set) Token: 0x06001589 RID: 5513 RVA: 0x000810EE File Offset: 0x0007F2EE
	public string StartResponseID { get; set; }

	// Token: 0x0600158A RID: 5514 RVA: 0x000810F7 File Offset: 0x0007F2F7
	public DialogPhase(string newID)
	{
		this.ID = newID;
		this.HeaderName = string.Format("Phase : {0}", newID);
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x00081122 File Offset: 0x0007F322
	[PublicizedFrom(EAccessModifier.Internal)]
	public void AddRequirement(BaseDialogRequirement requirement)
	{
		this.RequirementList.Add(requirement);
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x00081130 File Offset: 0x0007F330
	public override string ToString()
	{
		return this.HeaderName;
	}

	// Token: 0x04000E7C RID: 3708
	public List<BaseDialogRequirement> RequirementList = new List<BaseDialogRequirement>();
}
